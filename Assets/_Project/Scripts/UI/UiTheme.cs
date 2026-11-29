using System;
using TMPro;
using UnityEngine;

namespace SiagaBencana.UI
{
    public enum Icon { Heart, Bolt, Alert, Bag, Clock, Star, Check, Cross, Lock, Warning, Flag, Gear, Book, Medal, Person, Play, Shield }

    /// <summary>
    /// Tema UI (redesain): grid 12 px, ikon seragam 64x64, font Roboto 18 rata kiri, palet pastel (biru muda + abu lembut),
    /// sprite prosedural (rounded 9-slice, lingkaran, gradient) dan ikon custom.
    /// Semua ukuran mengacu resolusi referensi CanvasScaler 1920x1080.
    /// </summary>
    public static class UiTheme
    {
        // ---------- token tata letak ----------
        /// <summary>Satuan grid dan margin standar antar elemen (px pada 1920x1080).</summary>
        public const float Grid = 12f, Margin = 12f;
        /// <summary>Ukuran seragam semua ikon (px). Jika UniformIcons = true, parameter ukuran di UiKit.IconImg diabaikan.</summary>
        public const float IconPx = 64f;
        /// <summary>Ukuran tombol/baris yang memuat ikon: ikon + margin 12 di atas dan bawah.</summary>
        public const float IconRowH = IconPx + Margin * 2f;          // 88
        /// <summary>Tinggi baris bar atas (logo, timer, dsb.).</summary>
        public const float TopBarH = 112f;
        /// <summary>Ukuran font seragam (pt) untuk SELURUH teks UI. Ubah UniformFont ke false untuk kembali ke ukuran per-elemen.</summary>
        public const float FontPt = 18f;
        public static bool UniformFont = true, UniformIcons = true;

        // ---------- palet (krem hangat + tinta navy + oranye siaga; tidak lagi pastel pelangi) ----------
        public static readonly Color Bg = new Color(0.93f, 0.89f, 0.80f), Panel = new Color(0.99f, 0.96f, 0.89f, 0.97f), PanelSolid = new Color(0.99f, 0.96f, 0.89f, 1f);
        public static readonly Color PanelSoft = new Color(0.94f, 0.90f, 0.81f, 0.97f);          // krem lebih gelap
        public static readonly Color Accent = new Color(0.36f, 0.74f, 0.66f), Blue = new Color(0.50f, 0.70f, 0.90f), Warn = new Color(0.98f, 0.74f, 0.52f), Danger = new Color(0.92f, 0.50f, 0.48f);
        public static readonly Color Text = new Color(0.11f, 0.15f, 0.24f), Muted = new Color(0.38f, 0.38f, 0.43f), Gold = new Color(0.98f, 0.83f, 0.47f), Dim = new Color(0.30f, 0.30f, 0.38f, 0.16f);
        public static readonly Color Lavender = new Color(0.78f, 0.74f, 0.94f), Slate = new Color(0.72f, 0.76f, 0.80f);
        /// <summary>Warna khas: Ink = tinta navy untuk garis tepi/bayangan keras, Cream = krem permukaan, Sunset = oranye siaga (aksi utama).</summary>
        public static readonly Color Ink = new Color(0.10f, 0.13f, 0.22f), Cream = new Color(0.99f, 0.96f, 0.89f), Sunset = new Color(0.97f, 0.60f, 0.22f);
        // varian gelap untuk TEKS berwarna di atas panel pastel (kontras WCAG AA)
        public static readonly Color AccentText = new Color(0.09f, 0.44f, 0.35f), BlueText = new Color(0.13f, 0.36f, 0.64f), WarnText = new Color(0.68f, 0.33f, 0.06f), DangerText = new Color(0.68f, 0.17f, 0.21f), GoldText = new Color(0.58f, 0.41f, 0.02f);
        public static readonly Color ShadowColor = new Color(0.10f, 0.13f, 0.22f, 0.08f);

        public static float TextScale => Core.SettingsService.Data.textScale;
        /// <summary>Ukuran font akhir (px canvas) = 18 x skala aksesibilitas pemain.</summary>
        public static float FontPx(float requested) { return (UniformFont ? FontPt : requested) * TextScale; }
        /// <summary>Warna tint gelap translusen untuk latar baris/sel/ring di atas panel terang (pengganti putih translusen tema lama).</summary>
        public static Color Tint(float a) { return new Color(0.30f, 0.28f, 0.34f, Mathf.Clamp01(a * 1.6f)); }
        /// <summary>Versi lebih gelap dari warna pastel (untuk ikon di atas tombol pastel).</summary>
        public static Color Deep(Color c, float k = 0.42f) { return new Color(c.r * k, c.g * k, c.b * k + 0.04f, 1f); }
        private static bool Near(Color a, Color b) { return Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) < 0.02f; }
        /// <summary>Memetakan warna cerah/putih tema lama ke varian gelap agar teks terbaca di atas panel pastel.</summary>
        public static Color ForText(Color c)
        {
            if (Near(c, Accent)) return AccentText; if (Near(c, Blue)) return BlueText; if (Near(c, Warn)) return WarnText;
            if (Near(c, Danger)) return DangerText; if (Near(c, Gold)) return GoldText;
            if (c.r > 0.93f && c.g > 0.93f && c.b > 0.93f) return Text;   // putih -> teks gelap
            return c;
        }

        // ---------- font Roboto (Resources/Fonts) ----------
        private static TMP_FontAsset _fReg, _fBold; private static bool _fontTried;
        public static TMP_FontAsset FontRegular { get { LoadFonts(); return _fReg; } }
        public static TMP_FontAsset FontBold { get { LoadFonts(); return _fBold; } }
        private static void LoadFonts()
        {
            if (_fontTried) return; _fontTried = true;
            var r = Resources.Load<Font>("Fonts/Roboto-Regular"); var b = Resources.Load<Font>("Fonts/Roboto-Bold");
            if (r != null) { _fReg = TMP_FontAsset.CreateFontAsset(r); if (_fReg != null) _fReg.isMultiAtlasTexturesEnabled = true; }
            if (b != null) { _fBold = TMP_FontAsset.CreateFontAsset(b); if (_fBold != null) _fBold.isMultiAtlasTexturesEnabled = true; }
            if (_fReg == null) { Debug.LogWarning("[Siaga] Roboto tidak ditemukan di Resources/Fonts, memakai font TMP bawaan."); _fReg = TMP_Settings.defaultFontAsset; }
            if (_fBold == null) _fBold = _fReg;
        }

        private static Sprite _rounded, _ring, _circle, _gradient, _gradientH; private static readonly Sprite[] _icons = new Sprite[24];

        public static Sprite Rounded { get { if (_rounded == null) _rounded = MakeRounded(false); return _rounded; } }
        public static Sprite Ring { get { if (_ring == null) _ring = MakeRounded(true); return _ring; } }
        public static Sprite Circle { get { if (_circle == null) _circle = MakeCircle(); return _circle; } }
        public static Sprite Gradient { get { if (_gradient == null) _gradient = MakeGradient(); return _gradient; } }
        public static Sprite GradientH { get { if (_gradientH == null) _gradientH = MakeGradientH(); return _gradientH; } }
        public static Sprite IconSprite(Icon i) { int k = (int)i; if (_icons[k] == null) _icons[k] = MakeIcon(i); return _icons[k]; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() { _rounded = _ring = _circle = _gradient = _gradientH = null; Array.Clear(_icons, 0, _icons.Length); _fReg = _fBold = null; _fontTried = false; }

        private static Texture2D Tex(int w, int h) { var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; return t; }

        private static Sprite MakeRounded(bool ring)
        {
            const int N = 96; const float R = 30f; var t = Tex(N, N);
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float px = Mathf.Abs(x + 0.5f - N * 0.5f) - (N * 0.5f - R - 1f), py = Mathf.Abs(y + 0.5f - N * 0.5f) - (N * 0.5f - R - 1f);
                float d = Mathf.Sqrt(Mathf.Max(px, 0) * Mathf.Max(px, 0) + Mathf.Max(py, 0) * Mathf.Max(py, 0)) + Mathf.Min(Mathf.Max(px, py), 0) - R;
                float a = Mathf.Clamp01(0.5f - d);
                if (ring) a = Mathf.Clamp01(0.5f - Mathf.Abs(d + 1.5f) + 0.5f) * (d < 0.5f ? 1f : 0f);
                t.SetPixel(x, y, new Color(1, 1, 1, a));
            }
            t.Apply(); return Sprite.Create(t, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(R + 2, R + 2, R + 2, R + 2));
        }

        private static Sprite MakeCircle()
        {
            const int N = 128; var t = Tex(N, N);
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float d = Mathf.Sqrt((x + 0.5f - N * 0.5f) * (x + 0.5f - N * 0.5f) + (y + 0.5f - N * 0.5f) * (y + 0.5f - N * 0.5f)) - (N * 0.5f - 1f); t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(0.5f - d))); }
            t.Apply(); return Sprite.Create(t, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite MakeGradientH()
        {
            var t = Tex(128, 4);
            for (int x = 0; x < 128; x++) for (int y = 0; y < 4; y++) t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Pow(1f - x / 127f, 1.4f)));
            t.Apply(); return Sprite.Create(t, new Rect(0, 0, 128, 4), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite MakeGradient()
        {
            var t = Tex(4, 128);
            for (int y = 0; y < 128; y++) for (int x = 0; x < 4; x++) t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Pow(y / 127f, 1.2f)));
            t.Apply(); return Sprite.Create(t, new Rect(0, 0, 4, 128), new Vector2(0.5f, 0.5f), 100f);
        }

        // ---------- ikon ----------
        private static float SegDist(Vector2 p, Vector2 a, Vector2 b) { var ab = b - a; float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude); return (p - (a + ab * t)).magnitude; }
        private static bool InPoly(Vector2 p, Vector2[] v) { bool c = false; for (int i = 0, j = v.Length - 1; i < v.Length; j = i++) if ((v[i].y > p.y) != (v[j].y > p.y) && p.x < (v[j].x - v[i].x) * (p.y - v[i].y) / (v[j].y - v[i].y) + v[i].x) c = !c; return c; }
        private static bool Rect(Vector2 p, float x0, float y0, float x1, float y1) { return p.x >= x0 && p.x <= x1 && p.y >= y0 && p.y <= y1; }

        private static bool Inside(Icon icon, Vector2 p)
        {
            float x = p.x, y = p.y, r = p.magnitude;
            switch (icon)
            {
                case Icon.Heart: { float px = x * 1.25f, py = y * 1.25f + 0.1f; float a = px * px + py * py - 1f; return a * a * a - px * px * py * py * py <= 0f; }
                case Icon.Bolt: return InPoly(p, new[] { new Vector2(0.2f, 1f), new Vector2(-0.55f, 0.05f), new Vector2(-0.05f, 0.05f), new Vector2(-0.25f, -1f), new Vector2(0.55f, -0.1f), new Vector2(0.05f, -0.1f) });
                case Icon.Alert: return r < 0.92f && !(Rect(p, -0.1f, -0.2f, 0.1f, 0.6f) || (p - new Vector2(0, -0.52f)).magnitude < 0.13f);
                case Icon.Bag: return (Rect(p, -0.7f, -0.85f, 0.7f, 0.35f) && !Rect(p, -0.45f, -0.35f, 0.45f, -0.25f)) || (Mathf.Abs((p - new Vector2(0, 0.35f)).magnitude - 0.42f) < 0.09f && y > 0.33f);
                case Icon.Clock: return (Mathf.Abs(r - 0.82f) < 0.12f) || SegDist(p, Vector2.zero, new Vector2(0, 0.55f)) < 0.08f || SegDist(p, Vector2.zero, new Vector2(0.38f, -0.1f)) < 0.08f;
                case Icon.Star: { var v = new Vector2[10]; for (int i = 0; i < 10; i++) { float a = Mathf.PI / 2 + i * Mathf.PI / 5; float rr = i % 2 == 0 ? 0.98f : 0.42f; v[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * rr; } return InPoly(p + new Vector2(0, 0.05f), v); }
                case Icon.Check: return SegDist(p, new Vector2(-0.65f, -0.05f), new Vector2(-0.2f, -0.55f)) < 0.17f || SegDist(p, new Vector2(-0.2f, -0.55f), new Vector2(0.7f, 0.55f)) < 0.17f;
                case Icon.Cross: return SegDist(p, new Vector2(-0.6f, -0.6f), new Vector2(0.6f, 0.6f)) < 0.16f || SegDist(p, new Vector2(-0.6f, 0.6f), new Vector2(0.6f, -0.6f)) < 0.16f;
                case Icon.Lock: return Rect(p, -0.62f, -0.85f, 0.62f, 0.05f) || (Mathf.Abs((p - new Vector2(0, 0.05f)).magnitude - 0.4f) < 0.1f && y > 0.03f);
                case Icon.Warning: return InPoly(p, new[] { new Vector2(0, 0.95f), new Vector2(-0.95f, -0.8f), new Vector2(0.95f, -0.8f) }) && !(Rect(p, -0.09f, -0.35f, 0.09f, 0.4f) || (p - new Vector2(0, -0.6f)).magnitude < 0.11f);
                case Icon.Flag: return Rect(p, -0.6f, -0.95f, -0.45f, 0.95f) || InPoly(p, new[] { new Vector2(-0.45f, 0.95f), new Vector2(0.8f, 0.55f), new Vector2(-0.45f, 0.1f) });
                case Icon.Gear: { float ang = Mathf.Atan2(y, x); bool ring2 = r > 0.36f && r < 0.68f; bool teeth = r >= 0.6f && r <= 0.95f && Mathf.Sin(ang * 8f) > 0f; return ring2 || teeth; }
                case Icon.Book: return (Rect(p, -0.9f, -0.7f, -0.05f, 0.7f) || Rect(p, 0.05f, -0.7f, 0.9f, 0.7f)) && !Rect(p, -0.05f, -0.8f, 0.05f, 0.8f);
                case Icon.Medal: return (r < 0.55f && y < 0.2f && (p - new Vector2(0, -0.2f)).magnitude < 0.6f) || InPoly(p, new[] { new Vector2(-0.45f, 0.95f), new Vector2(-0.1f, 0.95f), new Vector2(0.15f, 0.2f), new Vector2(-0.2f, 0.2f) }) || InPoly(p, new[] { new Vector2(0.45f, 0.95f), new Vector2(0.1f, 0.95f), new Vector2(-0.15f, 0.2f), new Vector2(0.2f, 0.2f) });
                case Icon.Person: return (p - new Vector2(0, 0.45f)).magnitude < 0.38f || (y < 0.0f && y > -0.9f && (new Vector2(x, y + 0.9f)).magnitude < 0.9f);
                case Icon.Shield: return InPoly(p, new[] { new Vector2(0, 0.98f), new Vector2(0.8f, 0.7f), new Vector2(0.8f, -0.05f), new Vector2(0.35f, -0.7f), new Vector2(0, -0.98f), new Vector2(-0.35f, -0.7f), new Vector2(-0.8f, -0.05f), new Vector2(-0.8f, 0.7f) }) && !(SegDist(p, new Vector2(-0.35f, -0.02f), new Vector2(-0.08f, -0.3f)) < 0.09f || SegDist(p, new Vector2(-0.08f, -0.3f), new Vector2(0.38f, 0.3f)) < 0.09f);
                default: return InPoly(p, new[] { new Vector2(-0.55f, 0.8f), new Vector2(0.8f, 0f), new Vector2(-0.55f, -0.8f) });
            }
        }

        private static Sprite MakeIcon(Icon icon)
        {
            const int N = 128; var t = Tex(N, N);
            for (int py = 0; py < N; py++) for (int px = 0; px < N; px++)
            {
                int hit = 0;
                for (int sy = 0; sy < 3; sy++) for (int sx = 0; sx < 3; sx++)
                { var p = new Vector2(((px + (sx + 0.5f) / 3f) / N * 2f - 1f), ((py + (sy + 0.5f) / 3f) / N * 2f - 1f)) * 1.05f; if (Inside(icon, p)) hit++; }
                t.SetPixel(px, py, new Color(1, 1, 1, hit / 9f));
            }
            t.Apply(); return Sprite.Create(t, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
