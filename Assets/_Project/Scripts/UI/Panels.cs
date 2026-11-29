using System;
using SiagaBencana.Core;
using SiagaBencana.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiagaBencana.UI
{
    public class FloatAnim : MonoBehaviour
    {
        public Vector2 Amp = new Vector2(10, 14); public float Speed = 0.6f; private Vector2 _base; private float _seed;
        private void Start() { _base = ((RectTransform)transform).anchoredPosition; _seed = UnityEngine.Random.value * 10f; }
        private void Update() { ((RectTransform)transform).anchoredPosition = _base + new Vector2(Mathf.Sin(Time.unscaledTime * Speed + _seed) * Amp.x, Mathf.Cos(Time.unscaledTime * Speed * 0.8f + _seed) * Amp.y); }
    }

    public static class Backdrop
    {
        public static void Build(Transform parent)
        {
            var rnd = new System.Random(11);
            float R(float a, float b) { return a + (float)rnd.NextDouble() * (b - a); }

            UiKit.Img(parent, "Bg", null, new Color(0.99f, 0.92f, 0.78f));
            UiKit.Img(parent, "Langit", UiTheme.Gradient, new Color(0.60f, 0.79f, 0.93f, 1f));

            // matahari bergaris tinta, setengah terpotong di tepi atas
            Disc(parent, "MatahariTepi", new Vector2(0.52f, 1f), new Vector2(0, 14), 286, UiTheme.Ink);
            Disc(parent, "Matahari", new Vector2(0.52f, 1f), new Vector2(0, 6), 262, new Color(0.99f, 0.86f, 0.42f));
            Cloud(parent, new Vector2(0.86f, 0.60f), 1.2f); Cloud(parent, new Vector2(0.64f, 0.80f), 0.8f);

            // kota: deret belakang (gedung tinggi + jendela) dan deret depan (pendek)
            var tones = new[] { new Color(0.74f, 0.80f, 0.90f), new Color(0.82f, 0.78f, 0.90f), new Color(0.72f, 0.86f, 0.84f), new Color(0.90f, 0.80f, 0.74f) };
            const int N = 20;
            for (int i = 0; i < N; i++)
            {
                float h = R(140f, 430f), w = 88f;
                var b = Block(parent, "Gedung" + i, (i + 0.5f) / N, w, h, 40f, tones[i % tones.Length]);
                for (int c = 0; c < 2; c++) for (float y = 34f; y + 20f < h - 18f; y += 44f)
                {
                    var wr = UiKit.Fixed(b, "Jendela", new Vector2(0, 0), new Vector2(20 + c * 34, y), new Vector2(14, 20));
                    var wi = wr.gameObject.AddComponent<Image>(); wi.color = new Color(1f, 0.97f, 0.82f, 0.6f); wi.raycastTarget = false;
                }
            }
            for (int i = 0; i < 12; i++) Block(parent, "Rumah" + i, (i + 0.5f) / 12f + R(-0.015f, 0.015f), R(110f, 150f), R(70f, 150f), 40f, Color.Lerp(tones[(i + 1) % tones.Length], new Color(0.55f, 0.62f, 0.60f), 0.35f));

            // rumput + garis tinta di atasnya
            var gr = UiKit.Rect(parent, "Rumput", new Vector2(0, 0), new Vector2(1, 0), Vector2.zero, new Vector2(0, 64)); var gi = gr.gameObject.AddComponent<Image>(); gi.color = new Color(0.62f, 0.80f, 0.50f); gi.raycastTarget = false;
            var ln = UiKit.Rect(parent, "GarisTanah", new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 62), new Vector2(0, 66)); var li = ln.gameObject.AddComponent<Image>(); li.color = UiTheme.Ink; li.raycastTarget = false;
        }

        private static RectTransform Block(Transform parent, string name, float xFrac, float w, float h, float y, Color c)
        {
            var rt = UiKit.Rect(parent, name, new Vector2(xFrac, 0), new Vector2(xFrac, 0), Vector2.zero, Vector2.zero);
            rt.pivot = new Vector2(0.5f, 0f); rt.sizeDelta = new Vector2(w, h); rt.anchoredPosition = new Vector2(0, y);
            var im = rt.gameObject.AddComponent<Image>(); im.color = c; im.raycastTarget = false; return rt;
        }

        private static void Disc(Transform parent, string name, Vector2 anchor, Vector2 pos, float size, Color c)
        {
            var rt = UiKit.Rect(parent, name, anchor, anchor, Vector2.zero, Vector2.zero); rt.pivot = new Vector2(0.5f, 0.5f); rt.sizeDelta = new Vector2(size, size); rt.anchoredPosition = pos;
            var im = rt.gameObject.AddComponent<Image>(); im.sprite = UiTheme.Circle; im.color = c; im.raycastTarget = false;
        }

        private static void Cloud(Transform parent, Vector2 anchor, float k)
        {
            var c = new Color(1f, 0.99f, 0.95f, 0.95f);
            Disc(parent, "Awan", anchor, new Vector2(-70 * k, 0), 90 * k, c); Disc(parent, "Awan", anchor, new Vector2(0, 18 * k), 124 * k, c); Disc(parent, "Awan", anchor, new Vector2(74 * k, 2 * k), 100 * k, c);
            var rt = UiKit.Rect(parent, "AwanDasar", anchor, anchor, Vector2.zero, Vector2.zero); rt.pivot = new Vector2(0.5f, 0.5f); rt.sizeDelta = new Vector2(190 * k, 46 * k); rt.anchoredPosition = new Vector2(2 * k, -22 * k);
            var im = rt.gameObject.AddComponent<Image>(); im.sprite = UiTheme.Rounded; im.type = Image.Type.Sliced; im.color = c; im.raycastTarget = false;
        }
    }

    /// <summary>Modal kaca dengan tombol tutup dan animasi masuk.</summary>
    public static class Modal
    {
        public static RectTransform Open(Canvas canvas, string title, Vector2 size, Action<RectTransform> fill, Action onClose = null)
        {
            var overlay = UiKit.Full(canvas.transform, "Modal"); var dim = overlay.gameObject.AddComponent<Image>(); dim.color = new Color(0.12f, 0.2f, 0.3f, 0.55f);
            var cg = overlay.gameObject.AddComponent<CanvasGroup>(); cg.alpha = 0f; UiTween.Fade(cg, 1f, 0.2f);
            var panel = UiKit.Fixed(overlay, "Panel", new Vector2(0.5f, 0.5f), Vector2.zero, size);
            UiKit.GlassPanel(panel, "Face", UiTheme.PanelSolid);
            UiTween.Pop(panel, 0.35f);
            var head = UiKit.Label(panel, title, 42, UiTheme.Text, TextAlignmentOptions.TopLeft, true); head.rectTransform.offsetMin = new Vector2(36, 0); head.rectTransform.offsetMax = new Vector2(-120, -36);
            var body = UiKit.Rect(panel, "Body", Vector2.zero, Vector2.one, new Vector2(24, 24), new Vector2(-24, -100));
            fill(body);
            var close = UiKit.MakeButton(panel, "", new Vector2(UiTheme.IconRowH, UiTheme.IconRowH), null, UiTheme.Danger, Icon.Cross);
            var rt = (RectTransform)close.transform; rt.anchorMin = rt.anchorMax = new Vector2(1, 1); rt.pivot = new Vector2(1, 1); rt.anchoredPosition = new Vector2(-12, -12);
            close.onClick.AddListener(() => { onClose?.Invoke(); UnityEngine.Object.Destroy(overlay.gameObject); });
            return overlay;
        }
    }

    public static class EncyclopediaPanel
    {
        public static void Open(Canvas canvas)
        {
            Modal.Open(canvas, "Ensiklopedia Siaga", new Vector2(1272, 864), body =>
            {
                var db = DatabaseManager.Instance; var content = UiKit.Scroll(body, "List", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 16);
                foreach (var d in db.Content.Disasters)
                {
                    var entries = db.Content.Entries.FindAll(e => e.disaster_id == d.disaster_id); if (entries.Count == 0) continue;
                    var h = UiKit.Label(content, d.name.ToUpper(), 30, d.disaster_id == 1 ? UiTheme.Warn : UiTheme.Blue, TextAlignmentOptions.Left, true); UiKit.Elem(h.gameObject, 48);
                    foreach (var e in entries)
                    {
                        bool open = db.Encyclopedia.IsUnlocked(e.entry_id);
                        var card = UiKit.Rect(content, "Entry", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero); var bg = card.gameObject.AddComponent<Image>(); bg.sprite = UiTheme.Rounded; bg.type = Image.Type.Sliced; bg.color = open ? UiTheme.Tint(0.07f) : new Color(0, 0, 0, 0.25f);
                        var v = card.gameObject.AddComponent<VerticalLayoutGroup>(); v.padding = new RectOffset(28, 28, 20, 20); v.spacing = 8; v.childControlHeight = true; v.childControlWidth = true; v.childForceExpandHeight = false;
                        var t = UiKit.Label(card, (open ? e.title : "Terkunci: selesaikan level untuk membuka"), 28, open ? UiTheme.Text : UiTheme.Muted, TextAlignmentOptions.Left, true); UiKit.Elem(t.gameObject, 40);
                        if (open) { var c = UiKit.Label(card, e.content, 24, UiTheme.Text); c.gameObject.AddComponent<LayoutElement>().minHeight = 70; var s = UiKit.Label(card, "Sumber: " + e.source, 19, UiTheme.Muted); UiKit.Elem(s.gameObject, 30); }
                    }
                }
            });
        }
    }

    public static class BadgePanel
    {
        public static void Open(Canvas canvas)
        {
            Modal.Open(canvas, "Badge", new Vector2(1176, 816), body =>
            {
                var db = DatabaseManager.Instance; var content = UiKit.Scroll(body, "List", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 14);
                foreach (var b in db.Content.Badges)
                {
                    bool got = db.Badges.Has(b.badge_id);
                    var row = UiKit.Rect(content, "Badge", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero); UiKit.Elem(row.gameObject, 120);
                    var bg = row.gameObject.AddComponent<Image>(); bg.sprite = UiTheme.Rounded; bg.type = Image.Type.Sliced; bg.color = got ? new Color(1f, 0.8f, 0.25f, 0.14f) : new Color(0, 0, 0, 0.25f);
                    UiKit.IconImg(row, got ? Icon.Medal : Icon.Lock, got ? UiTheme.Gold : UiTheme.Muted, 64, new Vector2(0, 0.5f), new Vector2(24, 0));
                    var n = UiKit.Label(row, b.name, 32, got ? UiTheme.Gold : UiTheme.Text, TextAlignmentOptions.TopLeft, true); n.rectTransform.offsetMin = new Vector2(96, 0); n.rectTransform.offsetMax = new Vector2(-20, -24);
                    var d = UiKit.Label(row, b.requirement + (got ? "" : "  (belum terbuka)"), 23, UiTheme.Muted, TextAlignmentOptions.TopLeft); d.rectTransform.offsetMin = new Vector2(96, 0); d.rectTransform.offsetMax = new Vector2(-20, -60);
                }
            });
        }
    }

    public static class SettingsPanel
    {
        private static Slider MakeSlider(Transform parent, float v, Action<float> set)
        {
            var rt = UiKit.Rect(parent, "Slider", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero); var s = rt.gameObject.AddComponent<Slider>();
            var bg = UiKit.Rect(rt, "Bg", new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -8), new Vector2(0, 8)); var bi = bg.gameObject.AddComponent<Image>(); bi.sprite = UiTheme.Rounded; bi.type = Image.Type.Sliced; bi.color = UiTheme.Tint(0.12f);
            var fa = UiKit.Rect(rt, "FillArea", new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -8), new Vector2(0, 8)); var fill = UiKit.Rect(fa, "Fill", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero); var fi = fill.gameObject.AddComponent<Image>(); fi.sprite = UiTheme.Rounded; fi.type = Image.Type.Sliced; fi.color = UiTheme.Accent;
            var ha = UiKit.Rect(rt, "HandleArea", Vector2.zero, Vector2.one, new Vector2(14, 0), new Vector2(-14, 0)); var hd = UiKit.Fixed(ha, "Handle", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(34, 34)); var hi = hd.gameObject.AddComponent<Image>(); hi.sprite = UiTheme.Circle; hi.color = new Color(0.36f, 0.56f, 0.82f);
            s.fillRect = fill; s.handleRect = hd; s.targetGraphic = hi; s.minValue = 0; s.maxValue = 1; s.value = v; s.onValueChanged.AddListener(x => set(x)); return s;
        }

        private static void Row(RectTransform content, string label, Action<RectTransform> build)
        {
            var row = UiKit.Rect(content, "Row", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero); UiKit.Elem(row.gameObject, 108);
            var bg = row.gameObject.AddComponent<Image>(); bg.sprite = UiTheme.Rounded; bg.type = Image.Type.Sliced; bg.color = UiTheme.Tint(0.05f);
            var t = UiKit.Label(row, label, 28, UiTheme.Text, TextAlignmentOptions.MidlineLeft, true); t.rectTransform.offsetMin = new Vector2(28, 0); t.rectTransform.offsetMax = new Vector2(-640, 0);
            var area = UiKit.Rect(row, "Control", new Vector2(1, 0), new Vector2(1, 1), new Vector2(-620, 12), new Vector2(-12, -12)); build(area);
        }

        private static void Choice(RectTransform area, string[] names, int selected, Action<int> pick)
        {
            var h = area.gameObject.AddComponent<HorizontalLayoutGroup>(); h.spacing = 10; h.childControlWidth = true; h.childControlHeight = true; h.childForceExpandWidth = true;
            var btns = new Button[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                int k = i; btns[i] = UiKit.MakeButton(area, names[i], new Vector2(150, 60), null, i == selected ? UiTheme.Accent : UiTheme.Tint(0.14f), null, 24);
                btns[i].onClick.AddListener(() => { pick(k); for (int j = 0; j < btns.Length; j++) btns[j].GetComponent<Image>().color = j == k ? UiTheme.Accent : UiTheme.Tint(0.14f); });
            }
        }

        public static void Open(Canvas canvas, Action onClose = null)
        {
            var s = SettingsService.Data;
            Modal.Open(canvas, "Pengaturan", new Vector2(1272, 876), body =>
            {
                var content = UiKit.Scroll(body, "List", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 12);
                Row(content, "Volume utama", a => MakeSlider(a, s.master, v => { s.master = v; SettingsService.Apply(); }));
                Row(content, "Musik", a => MakeSlider(a, s.music, v => s.music = v));
                Row(content, "Efek suara", a => MakeSlider(a, s.sfx, v => s.sfx = v));
                Row(content, "Getaran kamera", a => Choice(a, new[] { "Aktif", "Mati" }, s.cameraShake ? 0 : 1, i => s.cameraShake = i == 0));
                Row(content, "Efek layar bergoyang", a => Choice(a, new[] { "Aktif", "Mati" }, s.screenFx ? 0 : 1, i => s.screenFx = i == 0));
                Row(content, "Ukuran teks (berlaku di layar berikutnya)", a => Choice(a, new[] { "Kecil", "Normal", "Besar" }, s.textScale < 0.95f ? 0 : (s.textScale > 1.1f ? 2 : 1), i => s.textScale = i == 0 ? 0.9f : (i == 1 ? 1f : 1.2f)));
                Row(content, "Kualitas grafis", a => Choice(a, new[] { "Rendah", "Sedang", "Tinggi" }, Mathf.Clamp(s.quality, 0, 2), i => { s.quality = i; SettingsService.Apply(); }));
                Row(content, "Bahasa", a => Choice(a, new[] { "Indonesia", "English (segera)" }, 0, i => { }));
                Row(content, "Hapus progres", a => { var b = UiKit.MakeButton(a, "Hapus Semua Progres", new Vector2(420, UiTheme.IconRowH), null, UiTheme.Danger, Icon.Warning, 22); b.onClick.AddListener(() => { DatabaseManager.Instance.ResetProgress(); b.GetComponentInChildren<TextMeshProUGUI>().text = "Progres dihapus"; b.interactable = false; }); });
            }, () => { SettingsService.Save(); onClose?.Invoke(); });
        }
    }
}
