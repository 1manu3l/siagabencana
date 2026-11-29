Shader "SiagaBencana/Water"
{
    Properties
    {
        _ShallowColor("Shallow", Color) = (0.32,0.62,0.62,0.55)
        _DeepColor("Deep", Color) = (0.12,0.28,0.38,0.92)
        _FoamColor("Foam", Color) = (0.95,0.98,1,1)
        _DepthMax("Depth Gradient", Float) = 1.6
        _FoamWidth("Foam Width", Float) = 0.35
        _WaveHeight("Wave Height", Float) = 0.05
        _RippleScale("Ripple Scale", Float) = 1.6
        _Distort("Refraction", Float) = 0.04
        _Flow("Flow Speed", Float) = 0.6
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _ShallowColor; half4 _DeepColor; half4 _FoamColor;
                float _DepthMax; float _FoamWidth; float _WaveHeight; float _RippleScale; float _Distort; float _Flow;
            CBUFFER_END
            struct A { float4 positionOS : POSITION; };
            struct V { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float4 screenPos : TEXCOORD1; half fog : TEXCOORD2; };

            V vert(A i)
            {
                V o;
                float3 pWS = TransformObjectToWorld(i.positionOS.xyz);
                pWS.y += (sin(pWS.x * 0.9 + _Time.y * 1.3) + cos(pWS.z * 1.1 + _Time.y * 1.7)) * _WaveHeight;
                o.positionWS = pWS; o.positionCS = TransformWorldToHClip(pWS);
                o.screenPos = ComputeScreenPos(o.positionCS); o.fog = ComputeFogFactor(o.positionCS.z);
                return o;
            }

            float2 ripple(float3 p)
            {
                float t = _Time.y * _Flow;
                float a = sin(p.x * _RippleScale * 1.7 + t * 2.0) * cos(p.z * _RippleScale * 1.3 - t * 1.4);
                float b = sin((p.x + p.z) * _RippleScale * 2.3 - t * 2.7);
                return float2(a, b) * 0.5;
            }

            half4 frag(V i) : SV_Target
            {
                float2 uv = i.screenPos.xy / i.screenPos.w;
                float2 rp = ripple(i.positionWS);
                float2 uvR = uv + rp * _Distort;
                float sceneEye = LinearEyeDepth(SampleSceneDepth(uvR), _ZBufferParams);
                float surfEye = i.screenPos.w;
                float diff = max(0.0, sceneEye - surfEye);
                float depth01 = saturate(diff / _DepthMax);
                half4 water = lerp(_ShallowColor, _DeepColor, depth01);
                half3 refr = SampleSceneColor(uvR);
                half3 col = lerp(refr, water.rgb, saturate(water.a));
                float foam = saturate(1.0 - diff / _FoamWidth);
                foam *= 0.6 + 0.4 * sin(i.positionWS.x * 6.0 + i.positionWS.z * 5.0 + _Time.y * 3.0);
                float streak = smoothstep(0.55, 0.95, rp.x + rp.y + 0.5) * 0.18;
                col = lerp(col, _FoamColor.rgb, saturate(foam + streak));
                Light l = GetMainLight();
                half3 n = normalize(half3(rp.x * 0.35, 1.0, rp.y * 0.35));
                half3 v = normalize(GetWorldSpaceViewDir(i.positionWS));
                half spec = pow(saturate(dot(n, normalize(l.direction + v))), 90.0) * 0.8;
                col += l.color * spec;
                half alpha = saturate(water.a + foam * 0.5);
                half4 outc = half4(col, alpha);
                outc.rgb = MixFog(outc.rgb, i.fog);
                return outc;
            }
            ENDHLSL
        }
    }
    Fallback Off
}
