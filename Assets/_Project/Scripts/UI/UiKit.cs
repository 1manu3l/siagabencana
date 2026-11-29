using System;
using SiagaBencana.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace SiagaBencana.UI
{
    /// <summary>Efek hover/klik tombol: skala halus + SFX.</summary>
    public class ButtonFx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        private Vector3 _base = Vector3.one; private float _target = 1f; private Button _b;
        private void Awake() { _b = GetComponent<Button>(); }
        private void Update() { float s = Mathf.Lerp(transform.localScale.x / Mathf.Max(0.001f, _base.x), _target, Time.unscaledDeltaTime * 16f); transform.localScale = _base * s; }
        public void OnPointerEnter(PointerEventData e) { if (_b != null && !_b.interactable) return; _target = 1.05f; AudioManager.Instance.Play(Sfx.Hover, 0.6f); }
        public void OnPointerExit(PointerEventData e) { _target = 1f; }
        public void OnPointerDown(PointerEventData e) { if (_b != null && !_b.interactable) return; _target = 0.96f; AudioManager.Instance.Play(Sfx.Click); }
        public void OnPointerUp(PointerEventData e) { _target = 1.05f; }
    }

    public class HoverReact : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public Action OnEnter, OnExit;
        public void OnPointerEnter(PointerEventData e) { OnEnter?.Invoke(); }
        public void OnPointerExit(PointerEventData e) { OnExit?.Invoke(); }
    }

    public class PulseGlow : MonoBehaviour
    {
        private Image _im; private float _a;
        private void Awake() { _im = GetComponent<Image>(); _a = _im.color.a; }
        private void Update() { var c = _im.color; c.a = _a * (0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 2.4f)); _im.color = c; }
    }

    /// <summary>Pembangun UI uGUI + TextMeshPro lewat kode (konsisten: tipografi, spacing, glass panel, ikon).</summary>
    public static class UiKit
    {
        public static Canvas CreateCanvas(string name, int order)
        {
            var go = new GameObject(name); var c = go.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = order;
            var s = go.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>(); EnsureEventSystem(); return c;
        }

        public static void EnsureEventSystem()
        {
            if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem"); go.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            var m = go.AddComponent<InputSystemUIInputModule>(); m.AssignDefaultActions();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }

        public static RectTransform Rect(Transform parent, string name, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
        {
            var go = new GameObject(name, typeof(RectTransform)); var rt = go.GetComponent<RectTransform>(); rt.SetParent(parent, false);
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = oMin; rt.offsetMax = oMax; return rt;
        }
        public static RectTransform Full(Transform parent, string name) { return Rect(parent, name, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero); }
        public static RectTransform Fixed(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size)
        { var rt = Rect(parent, name, anchor, anchor, Vector2.zero, Vector2.zero); rt.pivot = anchor; rt.anchoredPosition = pos; rt.sizeDelta = size; return rt; }

        public static Image Img(Transform parent, string name, Sprite sprite, Color color, bool sliced = false)
        {
            var rt = Full(parent, name); var im = rt.gameObject.AddComponent<Image>(); im.sprite = sprite; im.color = color; if (sliced) im.type = Image.Type.Sliced; im.raycastTarget = false; return im;
        }

        /// <summary>Bayangan kartu: satu lapis lembut tipis + satu bayangan keras bergeser ke bawah (gaya kartu cetak, bukan glassmorphism). Dibuat SEBELUM wajah panel agar berada di belakangnya.</summary>
        public static void SoftShadow(Transform parent, float spread = 12f)
        {
            var holder = Full(parent, "Shadow");
            float e = spread * 0.5f; var soft = Rect(holder, "S0", Vector2.zero, Vector2.one, new Vector2(-e, -e - 6f), new Vector2(e, e - 6f));
            var si = soft.gameObject.AddComponent<Image>(); si.sprite = UiTheme.Rounded; si.type = Image.Type.Sliced; si.color = UiTheme.ShadowColor; si.raycastTarget = false;
            var hard = Rect(holder, "S1", Vector2.zero, Vector2.one, new Vector2(0, -7f), new Vector2(0, -7f));
            var hi = hard.gameObject.AddComponent<Image>(); hi.sprite = UiTheme.Rounded; hi.type = Image.Type.Sliced; hi.color = new Color(UiTheme.Ink.r, UiTheme.Ink.g, UiTheme.Ink.b, 0.30f); hi.raycastTarget = false;
        }

        /// <summary>Panel krem: bayangan keras + wajah rounded + garis tepi tinta tipis. Konten ditambahkan sebagai anak dari parent SETELAH pemanggilan ini.</summary>
        public static RectTransform GlassPanel(Transform parent, string name, Color? tint = null)
        {
            SoftShadow(parent);
            var rt = Full(parent, name); var im = rt.gameObject.AddComponent<Image>(); im.sprite = UiTheme.Rounded; im.type = Image.Type.Sliced; im.color = tint ?? UiTheme.Panel; im.raycastTarget = false;
            var ring = Img(rt, "Edge", UiTheme.Ring, new Color(UiTheme.Ink.r, UiTheme.Ink.g, UiTheme.Ink.b, 0.6f), true); ring.raycastTarget = false; return rt;
        }

        /// <summary>Panel pastel berukuran tetap, dijangkarkan pada sudut/tepi (anchor = pivot). Mengembalikan wadah untuk konten.</summary>
        public static RectTransform PanelAt(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size, Color? tint = null)
        { var rt = Fixed(parent, name, anchor, pos, size); GlassPanel(rt, "Panel", tint); return rt; }

        /// <summary>Menambah teks dengan rect penuh lalu menggeser tepinya (offset kiri/bawah/kanan/atas), praktis untuk teks rata kiri dalam panel.</summary>
        public static TextMeshProUGUI TextIn(Transform parent, string text, Color? color, TextAlignmentOptions align, bool bold, float left, float bottom, float right, float top, string name = "Text")
        { var t = Label(parent, text, UiTheme.FontPt, color, align, bold, name); t.rectTransform.offsetMin = new Vector2(left, bottom); t.rectTransform.offsetMax = new Vector2(-right, -top); return t; }

        /// <summary>Logo/brand asli (ikon perisai + wordmark SIAGA BENCANA) di sudut kiri atas.</summary>
        public static RectTransform Brand(Transform parent, float height = 0f)
        {
            float h = height > 0 ? height : UiTheme.TopBarH;
            var rt = PanelAt(parent, "Brand", new Vector2(0, 1), new Vector2(UiTheme.Margin, -UiTheme.Margin), new Vector2(360, h));
            IconImg(rt, Icon.Shield, UiTheme.Accent, UiTheme.IconPx, new Vector2(0, 0.5f), new Vector2(UiTheme.Margin, 0));
            var t1 = TextIn(rt, "SIAGA BENCANA", UiTheme.Text, TextAlignmentOptions.BottomLeft, true, 88, h * 0.5f, 12, 0); t1.characterSpacing = 4; t1.textWrappingMode = TextWrappingModes.NoWrap;
            TextIn(rt, "Game edukasi mitigasi bencana", UiTheme.Muted, TextAlignmentOptions.TopLeft, false, 88, 0, 12, h * 0.5f + 2).textWrappingMode = TextWrappingModes.NoWrap;
            return rt;
        }

        /// <summary>
        /// Teks UI. Seluruh teks memakai Roboto, ukuran seragam UiTheme.FontPt (18) x skala aksesibilitas, dan RATA KIRI.
        /// Parameter size/align tetap diterima agar kode lama kompatibel; keduanya hanya dipakai bila UiTheme.UniformFont = false.
        /// logo = true untuk wordmark/branding (dikecualikan dari ukuran seragam).
        /// </summary>
        public static TextMeshProUGUI Label(Transform parent, string text, float size, Color? color = null, TextAlignmentOptions align = TextAlignmentOptions.Left, bool bold = false, string name = "Text", bool logo = false)
        {
            var rt = Full(parent, name); var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = bold ? UiTheme.FontBold : UiTheme.FontRegular; t.fontStyle = FontStyles.Normal;
            t.text = text; t.fontSize = logo ? size * UiTheme.TextScale : UiTheme.FontPx(size); t.color = UiTheme.ForText(color ?? UiTheme.Text); t.alignment = align;
            if (UiTheme.UniformFont && !logo) t.horizontalAlignment = HorizontalAlignmentOptions.Left;
            t.textWrappingMode = TextWrappingModes.Normal; t.overflowMode = TextOverflowModes.Overflow; t.raycastTarget = false; return t;
        }

        public static Image IconImg(Transform parent, Icon icon, Color color, float size, Vector2? anchor = null, Vector2? pos = null)
        {
            if (UiTheme.UniformIcons) size = UiTheme.IconPx;      // semua ikon seragam 64 x 64
            var rt = Fixed(parent, "Icon_" + icon, anchor ?? new Vector2(0.5f, 0.5f), pos ?? Vector2.zero, new Vector2(size, size));
            var im = rt.gameObject.AddComponent<Image>(); im.sprite = UiTheme.IconSprite(icon); im.color = color; im.raycastTarget = false; return im;
        }

        private static void SoftDrop(Image face) { var sh = face.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0.10f, 0.20f, 0.35f, 0.22f); sh.effectDistance = new Vector2(0, -4); }

        /// <summary>Tombol pastel: label gelap rata kiri (Roboto 18 bold), ikon 64 px di kiri (tinggi minimal 88 = 64 + 2 x 12), bayangan halus.</summary>
        public static Button MakeButton(Transform parent, string label, Vector2 size, Action onClick, Color? color = null, Icon? icon = null, float fontSize = 30f)
        {
            if (icon.HasValue) size.y = Mathf.Max(size.y, UiTheme.IconRowH);
            var col = color ?? UiTheme.Accent;
            var rt = Rect(parent, "Btn_" + label, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero); rt.sizeDelta = size;
            var im = rt.gameObject.AddComponent<Image>(); im.sprite = UiTheme.Rounded; im.type = Image.Type.Sliced; im.color = col; SoftDrop(im);
            var b = rt.gameObject.AddComponent<Button>(); b.targetGraphic = im; var cb = b.colors; cb.highlightedColor = new Color(1.06f, 1.06f, 1.06f); cb.pressedColor = new Color(0.88f, 0.88f, 0.9f); cb.disabledColor = new Color(0.7f, 0.72f, 0.76f, 0.7f); b.colors = cb;
            rt.gameObject.AddComponent<ButtonFx>();
            if (onClick != null) b.onClick.AddListener(() => onClick());
            float pad = UiTheme.Margin * 1.5f;
            if (icon.HasValue) { IconImg(rt, icon.Value, UiTheme.Deep(col), UiTheme.IconPx, new Vector2(0, 0.5f), new Vector2(UiTheme.Margin, 0)); pad = UiTheme.Margin * 2f + UiTheme.IconPx; }
            var txt = Label(rt, label, fontSize, UiTheme.Text, TextAlignmentOptions.MidlineLeft, true);
            txt.rectTransform.offsetMin = new Vector2(pad, 0); txt.rectTransform.offsetMax = new Vector2(-UiTheme.Margin, 0);
            return b;
        }

        /// <summary>
        /// Ubin menu utama: ikon 64 px di kiri atas, label di bawahnya (rata kiri), bayangan halus, hover/klik animasi.
        /// topLeft = sudut kiri-atas relatif terhadap sudut kiri-atas parent.
        /// </summary>
        public static Button MenuButton(Transform parent, string label, Vector2 topLeft, Vector2 size, Color color, Icon icon, Action onClick, bool primary = false, float fontSize = 18f)
        {
            var root = Rect(parent, "Btn_" + label, new Vector2(0, 1), new Vector2(0, 1), Vector2.zero, Vector2.zero);
            root.pivot = new Vector2(0.5f, 0.5f); root.sizeDelta = size; root.anchoredPosition = new Vector2(topLeft.x + size.x * 0.5f, topLeft.y - size.y * 0.5f);
            if (primary) { var glow = Rect(root, "Glow", Vector2.zero, Vector2.one, new Vector2(-6, -6), new Vector2(6, 6)); var gi = glow.gameObject.AddComponent<Image>(); gi.sprite = UiTheme.Rounded; gi.type = Image.Type.Sliced; gi.color = new Color(color.r, color.g, color.b, 0.45f); gi.raycastTarget = false; glow.gameObject.AddComponent<PulseGlow>(); }
            var face = root.gameObject.AddComponent<Image>(); face.sprite = UiTheme.Rounded; face.type = Image.Type.Sliced; face.color = color; SoftDrop(face);
            IconImg(root, icon, UiTheme.Deep(color), UiTheme.IconPx, new Vector2(0, 1), new Vector2(UiTheme.Margin, -UiTheme.Margin));
            var txt = Label(root, label, fontSize, UiTheme.Text, TextAlignmentOptions.BottomLeft, true); txt.rectTransform.offsetMin = new Vector2(UiTheme.Margin, 10); txt.rectTransform.offsetMax = new Vector2(-4, 0); txt.textWrappingMode = TextWrappingModes.NoWrap;
            var b = root.gameObject.AddComponent<Button>(); b.targetGraphic = face; var cb = b.colors; cb.highlightedColor = new Color(1.06f, 1.06f, 1.06f); cb.pressedColor = new Color(0.86f, 0.86f, 0.9f); cb.fadeDuration = 0.08f; b.colors = cb;
            root.gameObject.AddComponent<ButtonFx>(); if (onClick != null) b.onClick.AddListener(() => onClick());
            return b;
        }

        /// <summary>
        /// Baris status HUD: ikon 64 px + teks (nama dan nilai) + bar isi. pos = sudut kiri-atas relatif ke sudut kiri-atas parent.
        /// Mengembalikan Image isi (fillAmount) dan label teks yang dapat diperbarui.
        /// </summary>
        public static Image StatBar(Transform parent, string name, Icon icon, Color fill, Vector2 pos, float width, out TextMeshProUGUI label)
        {
            var root = Fixed(parent, name, new Vector2(0, 1), pos, new Vector2(width, UiTheme.IconPx)); root.pivot = new Vector2(0, 1);
            IconImg(root, icon, UiTheme.Deep(fill, 0.62f), UiTheme.IconPx, new Vector2(0, 0.5f), Vector2.zero);
            float x = UiTheme.IconPx + UiTheme.Margin;
            label = TextIn(root, "", UiTheme.Text, TextAlignmentOptions.TopLeft, true, x, 0, 0, 3); label.textWrappingMode = TextWrappingModes.NoWrap;
            var track = Rect(root, "Track", new Vector2(0, 0), new Vector2(1, 0), new Vector2(x, 6), new Vector2(0, 6 + 18));
            var bg = track.gameObject.AddComponent<Image>(); bg.sprite = UiTheme.Rounded; bg.type = Image.Type.Sliced; bg.color = UiTheme.Tint(0.2f); bg.raycastTarget = false;
            var fr = Rect(track, "Fill", Vector2.zero, Vector2.one, new Vector2(3, 3), new Vector2(-3, -3));
            var f = fr.gameObject.AddComponent<Image>(); f.sprite = UiTheme.Rounded; f.type = Image.Type.Filled; f.fillMethod = Image.FillMethod.Horizontal; f.fillAmount = 1f; f.color = fill; f.raycastTarget = false;
            return f;
        }

        /// <summary>ScrollView vertikal dengan VerticalLayoutGroup; mengembalikan content.</summary>
        public static RectTransform Scroll(Transform parent, string name, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax, float spacing = 12f, int pad = 12)
        {
            var root = Rect(parent, name, aMin, aMax, oMin, oMax);
            var sr = root.gameObject.AddComponent<ScrollRect>(); sr.horizontal = false; sr.scrollSensitivity = 30f; sr.movementType = ScrollRect.MovementType.Clamped;
            var vp = Full(root, "Viewport"); vp.gameObject.AddComponent<RectMask2D>();
            var content = Rect(vp, "Content", new Vector2(0, 1), new Vector2(1, 1), Vector2.zero, Vector2.zero); content.pivot = new Vector2(0.5f, 1);
            var v = content.gameObject.AddComponent<VerticalLayoutGroup>(); v.spacing = spacing; v.padding = new RectOffset(pad, pad, pad, pad); v.childControlHeight = true; v.childControlWidth = true; v.childForceExpandHeight = false; v.childForceExpandWidth = true;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.viewport = vp; sr.content = content; return content;
        }

        /// <summary>ScrollView vertikal berisi sel grid berukuran tetap (mis. 2 kolom kartu 88 px) dengan jarak 12 px.</summary>
        public static RectTransform GridScroll(Transform parent, string name, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax, Vector2 cell, int columns, float spacing = 12f, int pad = 0)
        {
            var root = Rect(parent, name, aMin, aMax, oMin, oMax);
            var sr = root.gameObject.AddComponent<ScrollRect>(); sr.horizontal = false; sr.scrollSensitivity = 30f; sr.movementType = ScrollRect.MovementType.Clamped;
            var vp = Full(root, "Viewport"); vp.gameObject.AddComponent<RectMask2D>();
            var content = Rect(vp, "Content", new Vector2(0, 1), new Vector2(1, 1), Vector2.zero, Vector2.zero); content.pivot = new Vector2(0.5f, 1);
            var g = content.gameObject.AddComponent<GridLayoutGroup>(); g.cellSize = cell; g.spacing = new Vector2(spacing, spacing); g.constraint = GridLayoutGroup.Constraint.FixedColumnCount; g.constraintCount = columns; g.padding = new RectOffset(pad, pad, pad, pad); g.childAlignment = TextAnchor.UpperLeft;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.viewport = vp; sr.content = content; return content;
        }

        public static LayoutElement Elem(GameObject go, float prefH, float prefW = -1f) { var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>(); le.preferredHeight = prefH; if (prefW > 0) le.preferredWidth = prefW; return le; }

        public static string Mmss(float sec) { int s = Mathf.Max(0, Mathf.CeilToInt(sec)); return (s / 60).ToString("00") + ":" + (s % 60).ToString("00"); }
    }
}
