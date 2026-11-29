Shader "SiagaBencana/ToonLit"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1,1,1,1)
        _ShadowColor("Shadow Tint", Color) = (0.38,0.32,0.45,1)
        _RimColor("Rim Color", Color) = (1,0.88,0.65,1)
        _RimPower("Rim Power", Range(0.5,8)) = 3
        _RimStrength("Rim Strength", Range(0,1)) = 0.3
        _RampThreshold("Ramp Threshold", Range(0,1)) = 0.5
        _RampSmooth("Ramp Smoothness", Range(0.01,0.5)) = 0.14
        _AOStrength("Vertex AO", Range(0,1)) = 0.8
        _Emission("Emission", Color) = (0,0,0,1)
        _Fade("Fade (dither)", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor; half4 _ShadowColor; half4 _RimColor; half4 _Emission;
            half _RimPower; half _RimStrength; half _RampThreshold; half _RampSmooth; half _AOStrength; half _Fade;
        CBUFFER_END
        // Senter pemain (global, diisi skrip): xyz = posisi, w = aktif; dir.xyz = arah, dir.w = cos(setengah sudut)
        float4 _SiagaFlashPos; float4 _SiagaFlashDir;
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; half4 color : COLOR; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; half3 normalWS : TEXCOORD1;
                half4 color : COLOR; float4 screenPos : TEXCOORD2; half fogFactor : TEXCOORD3;
            };

            Varyings vert(Attributes i)
            {
                Varyings o;
                VertexPositionInputs p = GetVertexPositionInputs(i.positionOS.xyz);
                o.positionCS = p.positionCS; o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(i.normalOS);
                o.color = i.color; o.screenPos = ComputeScreenPos(p.positionCS);
                o.fogFactor = ComputeFogFactor(p.positionCS.z);
                return o;
            }

            static const float bayer[16] = { 0,8,2,10, 12,4,14,6, 3,11,1,9, 15,7,13,5 };

            half4 frag(Varyings i) : SV_Target
            {
                if (_Fade < 0.999)
                {
                    float2 sp = i.screenPos.xy / i.screenPos.w * _ScreenParams.xy;
                    int idx = (int)fmod(sp.x, 4.0) + (int)fmod(sp.y, 4.0) * 4;
                    clip(_Fade - (bayer[idx] + 0.5) / 16.0);
                }
                half3 n = normalize(i.normalWS);
                float4 shadowCoord = TransformWorldToShadowCoord(i.positionWS);
                Light l = GetMainLight(shadowCoord);
                half ndl = dot(n, l.direction) * 0.5h + 0.5h;
                half ramp = smoothstep(_RampThreshold - _RampSmooth, _RampThreshold + _RampSmooth, ndl) * l.shadowAttenuation;
                half ao = lerp(1.0h, i.color.r, _AOStrength);
                half3 albedo = _BaseColor.rgb * ao;
                half3 ambient = SampleSH(n);
                half3 lit = lerp(albedo * _ShadowColor.rgb, albedo, ramp) * (l.color * 0.9h + ambient * 0.35h) + albedo * ambient * 0.35h;
                half3 v = normalize(GetWorldSpaceViewDir(i.positionWS));
                half rim = pow(1.0h - saturate(dot(n, v)), _RimPower) * _RimStrength;
                lit += _RimColor.rgb * rim * (0.4h + 0.6h * ramp);
                // senter analitik (kerucut)
                if (_SiagaFlashPos.w > 0.5)
                {
                    float3 toP = i.positionWS - _SiagaFlashPos.xyz;
                    float d = length(toP);
                    float cone = smoothstep(_SiagaFlashDir.w, _SiagaFlashDir.w + 0.08, dot(toP / max(d, 0.001), _SiagaFlashDir.xyz));
                    float atten = saturate(1.0 - d / 14.0);
                    lit += albedo * half3(1.0h, 0.95h, 0.8h) * cone * atten * atten * 1.6h;
                }
                lit += _Emission.rgb;
                half4 col = half4(lit, 1);
                col.rgb = MixFog(col.rgb, i.fogFactor);
                return col;
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection; float3 _LightPosition;
            struct A { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct V { float4 positionCS : SV_POSITION; };
            V vert(A i)
            {
                V o;
                float3 pWS = TransformObjectToWorld(i.positionOS.xyz);
                float3 nWS = TransformObjectToWorldNormal(i.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 ld = normalize(_LightPosition - pWS);
                #else
                    float3 ld = _LightDirection;
                #endif
                float4 cs = TransformWorldToHClip(ApplyShadowBias(pWS, nWS, ld));
                #if UNITY_REVERSED_Z
                    cs.z = min(cs.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    cs.z = max(cs.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                o.positionCS = cs; return o;
            }
            half4 frag(V i) : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct A { float4 positionOS : POSITION; };
            struct V { float4 positionCS : SV_POSITION; };
            V vert(A i) { V o; o.positionCS = TransformObjectToHClip(i.positionOS.xyz); return o; }
            half frag(V i) : SV_Target { return i.positionCS.z; }
            ENDHLSL
        }
    }
    Fallback Off
}
