using System.Collections.Generic;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    /// <summary>Cache material stylized (toon ramp, rim, vertex-AO). Material dibagi per warna agar SRP Batcher efektif.</summary>
    public static class MaterialLibrary
    {
        private static readonly Dictionary<int, Material> _toon = new Dictionary<int, Material>();
        private static Shader _toonShader, _waterShader, _particleShader;
        private static Material _water; private static readonly Dictionary<int, Material> _particle = new Dictionary<int, Material>();

        private static Shader Find(string n, string fallback)
        {
            var s = Shader.Find(n);
            if (s == null) { Debug.LogWarning("[Siaga] Shader " + n + " tidak ditemukan, fallback."); s = Shader.Find(fallback); }
            return s;
        }

        public static Material Toon(Color c, float rim = 0.3f, Color? emission = null)
        {
            if (_toonShader == null) _toonShader = Find("SiagaBencana/ToonLit", "Universal Render Pipeline/Lit");
            var c32 = (Color32)c; var e = emission ?? Color.black; var e32 = (Color32)e;
            int key = (c32.r << 24 | c32.g << 16 | c32.b << 8 | c32.a) ^ (Mathf.RoundToInt(rim * 100) * 7919) ^ (e32.r << 16 | e32.g << 8 | e32.b) * 31;
            if (_toon.TryGetValue(key, out var m) && m != null) return m;
            m = new Material(_toonShader) { name = "Toon_" + ColorUtility.ToHtmlStringRGB(c), enableInstancing = true };
            m.SetColor("_BaseColor", c);
            m.SetColor("_ShadowColor", Color.Lerp(new Color(0.46f, 0.4f, 0.62f), c, 0.25f));
            m.SetColor("_RimColor", Color.Lerp(Color.white, new Color(1f, 0.82f, 0.55f), 0.6f));
            m.SetFloat("_RimStrength", rim);
            m.SetColor("_Emission", e);
            _toon[key] = m; return m;
        }

        public static Material Water()
        {
            if (_water != null) return _water;
            if (_waterShader == null) _waterShader = Find("SiagaBencana/Water", "Universal Render Pipeline/Unlit");
            _water = new Material(_waterShader) { name = "SiagaWater", renderQueue = 3000 };
            return _water;
        }

        public static Material Particle(Color c, bool additive, float soft = 1.5f)
        {
            if (_particleShader == null) _particleShader = Find("SiagaBencana/Particle", "Universal Render Pipeline/Particles/Unlit");
            int key = ((Color32)c).GetHashCode() ^ (additive ? 1 : 0) ^ Mathf.RoundToInt(soft * 10);
            if (_particle.TryGetValue(key, out var m) && m != null) return m;
            m = new Material(_particleShader) { name = "Particle" };
            m.SetFloat("_Soft", soft);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)(additive ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha));
            _particle[key] = m; return m;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() { _toon.Clear(); _particle.Clear(); _water = null; _toonShader = _waterShader = _particleShader = null; }
    }

    /// <summary>Palet warna game (GDD 8.3 / 9.1): hangat; hijau/biru = aman, oranye/merah = bahaya.</summary>
    public static class Palette
    {
        public static readonly Color Cream = new Color(0.965f, 0.92f, 0.85f), Sand = new Color(0.91f, 0.79f, 0.63f), Terracotta = new Color(0.77f, 0.44f, 0.29f);
        public static readonly Color Brown = new Color(0.36f, 0.25f, 0.2f), DarkBrown = new Color(0.23f, 0.16f, 0.15f), Wood = new Color(0.62f, 0.42f, 0.27f);
        public static readonly Color Safe = new Color(0.18f, 0.75f, 0.56f), SafeBlue = new Color(0.23f, 0.56f, 0.92f);
        public static readonly Color Danger = new Color(1f, 0.54f, 0.24f), Red = new Color(0.9f, 0.28f, 0.31f);
        public static readonly Color Grass = new Color(0.49f, 0.72f, 0.37f), Asphalt = new Color(0.33f, 0.34f, 0.38f), Concrete = new Color(0.78f, 0.77f, 0.74f);
        public static readonly Color Teal = new Color(0.29f, 0.58f, 0.58f), Mustard = new Color(0.93f, 0.72f, 0.25f), Navy = new Color(0.17f, 0.24f, 0.4f);
        public static Color Gold() { return new Color(1f, 0.8f, 0.25f); }
        public static readonly Color Skin = new Color(0.86f, 0.64f, 0.48f), SkinDark = new Color(0.66f, 0.46f, 0.34f);
    }
}
