using System.Collections.Generic;
using SiagaBencana.Core;
using SiagaBencana.Data;
using SiagaBencana.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiagaBencana.UI
{
    /// <summary>
    /// Layar Persiapan (redesain, grid 12 px pada 1920x1080): briefing, kemas tas siaga (kapasitas berbobot), denah level, tombol mulai (GDD 8.1).
    ///  Baris atas  : logo (kiri) | judul level + tombol MULAI (tengah) | panel status beban tas (kanan)
    ///  Kolom kiri  : briefing + kontrol   Kolom tengah: tas siaga (grid 2 kolom)   Kolom kanan: denah + tips Kak Siaga
    /// </summary>
    public class PreparationScreen : MonoBehaviour
    {
        private const float M = UiTheme.Margin, H = UiTheme.TopBarH, LeftW = 360f, RightW = 456f, Row2Y = M + H + M;   // Row2Y = 136
        private const float ColH = 1080f - Row2Y - M;                                                                  // 932

        private LevelManager _lm; private Canvas _canvas; private RectTransform _root;
        private Image _capFill; private TextMeshProUGUI _capText; private readonly Dictionary<int, Image> _checks = new Dictionary<int, Image>();
        private readonly Dictionary<int, Image> _rowBg = new Dictionary<int, Image>();

        public static PreparationScreen Show(Canvas canvas, LevelManager lm)
        { var go = new GameObject("PreparationScreen"); var p = go.AddComponent<PreparationScreen>(); p._lm = lm; p._canvas = canvas; p.Build(); return p; }

        private void Build()
        {
            _root = UiKit.Full(_canvas.transform, "Preparation");
            var cg = _root.gameObject.AddComponent<CanvasGroup>(); cg.alpha = 0; UiTween.Fade(cg, 1f, 0.5f);
            UiKit.Img(_root, "Dim", null, new Color(0.85f, 0.90f, 0.95f, 0.96f)).raycastTarget = true;
            var ex = _lm.Extra;

            // ================= baris atas =================
            UiKit.Brand(_root);                                                                     // kiri atas: logo asli

            var bar = UiKit.PanelAt(_root, "ActionBar", new Vector2(0.5f, 1), new Vector2(0, -M), new Vector2(648, H));   // tengah atas
            var ti = UiKit.TextIn(bar, ex.title, UiTheme.Text, TextAlignmentOptions.BottomLeft, true, M, H * 0.5f, 240, 0, "Judul"); ti.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.TextIn(bar, "Pilih barang untuk tas siaga, lalu tekan Mulai.", UiTheme.Muted, TextAlignmentOptions.TopLeft, false, M, 0, 240, H * 0.5f + 2, "Subjudul");
            var start = UiKit.MakeButton(bar, "MULAI", new Vector2(216, UiTheme.IconRowH), () => { UiTween.Fade(cg, 0f, 0.3f, () => { Destroy(_root.gameObject); Destroy(gameObject); }); _lm.BeginDisaster(); }, UiTheme.Accent, Icon.Play, 40);
            var sr = (RectTransform)start.transform; sr.anchorMin = sr.anchorMax = new Vector2(1, 0.5f); sr.pivot = new Vector2(1, 0.5f); sr.anchoredPosition = new Vector2(-M, 0);

            var st = UiKit.PanelAt(_root, "StatusPanel", new Vector2(1, 1), new Vector2(-M, -M), new Vector2(RightW, H));  // kanan atas: status
            UiKit.IconImg(st, Icon.Bag, UiTheme.Warn, UiTheme.IconPx, new Vector2(0, 0.5f), new Vector2(M, 0));
            _capText = UiKit.TextIn(st, "", UiTheme.Text, TextAlignmentOptions.BottomLeft, true, 88, H * 0.5f - 6, M, 0, "Beban"); _capText.textWrappingMode = TextWrappingModes.NoWrap;
            var capBg = UiKit.Rect(st, "CapBar", new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(88, -34), new Vector2(-M, -16));
            var cbi = capBg.gameObject.AddComponent<Image>(); cbi.sprite = UiTheme.Rounded; cbi.type = Image.Type.Sliced; cbi.color = UiTheme.Tint(0.2f); cbi.raycastTarget = false;
            var fr = UiKit.Rect(capBg, "Fill", Vector2.zero, Vector2.one, new Vector2(3, 3), new Vector2(-3, -3)); _capFill = fr.gameObject.AddComponent<Image>(); _capFill.sprite = UiTheme.Rounded; _capFill.type = Image.Type.Filled; _capFill.fillMethod = Image.FillMethod.Horizontal; _capFill.raycastTarget = false;

            // ================= kolom kiri: briefing + kontrol =================
            float briefH = 456f;
            var left = UiKit.PanelAt(_root, "Briefing", new Vector2(0, 1), new Vector2(M, -Row2Y), new Vector2(LeftW, briefH));
            var content = UiKit.Rect(left, "Content", Vector2.zero, Vector2.one, new Vector2(M, M), new Vector2(-M, -M));
            var vl = content.gameObject.AddComponent<VerticalLayoutGroup>(); vl.spacing = 4; vl.childControlHeight = true; vl.childControlWidth = true; vl.childForceExpandHeight = false; vl.childForceExpandWidth = true; vl.childAlignment = TextAnchor.UpperLeft;
            string[] heads = { "Situasi", "Lokasi", "Tujuan" }; string[] vals = { ex.situation, ex.location, ex.goal };
            for (int i = 0; i < 3; i++)
            {
                if (i > 0) { var gap = UiKit.Rect(content, "Gap", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero); UiKit.Elem(gap.gameObject, 12); }
                UiKit.Label(content, heads[i].ToUpper(), 20, i == 2 ? UiTheme.Accent : UiTheme.Warn, TextAlignmentOptions.TopLeft, true);
                UiKit.Label(content, vals[i], 26, UiTheme.Text, TextAlignmentOptions.TopLeft);
            }

            float ctrlY = Row2Y + briefH + M;
            var ctrl = UiKit.PanelAt(_root, "Controls", new Vector2(0, 1), new Vector2(M, -ctrlY), new Vector2(LeftW, 1080f - M - ctrlY));
            UiKit.TextIn(ctrl, "Kontrol", UiTheme.Text, TextAlignmentOptions.TopLeft, true, M, 0, M, M, "Judul");
            string[,] keys = { { "WASD", "Gerak" }, { "Shift", "Lari" }, { "C (tahan)", "Merunduk dan berlindung" }, { "E", "Interaksi" }, { "Tab", "Buka tas" }, { "F", "Senter (jika dibawa)" }, { "1 - 3", "Pilih opsi keputusan" }, { "Esc", "Jeda" } };
            for (int i = 0; i < keys.GetLength(0); i++)
            {
                float top = M + 22 + M + i * 48f;
                var row = UiKit.Rect(ctrl, "Key" + i, new Vector2(0, 1), new Vector2(1, 1), new Vector2(M, -(top + 48f)), new Vector2(-M, -top));
                var kb = UiKit.Rect(row, "Bg", Vector2.zero, Vector2.one, new Vector2(0, 3), new Vector2(0, -3)); var kbi = kb.gameObject.AddComponent<Image>(); kbi.sprite = UiTheme.Rounded; kbi.type = Image.Type.Sliced; kbi.color = UiTheme.Tint(i % 2 == 0 ? 0.07f : 0.03f); kbi.raycastTarget = false;
                var k = UiKit.TextIn(row, keys[i, 0], UiTheme.BlueText, TextAlignmentOptions.MidlineLeft, true, M, 0, LeftW - 2 * M - 112, 0, "Tombol"); k.textWrappingMode = TextWrappingModes.NoWrap;
                var d = UiKit.TextIn(row, keys[i, 1], UiTheme.Text, TextAlignmentOptions.MidlineLeft, false, 112, 0, 4, 0, "Fungsi"); d.textWrappingMode = TextWrappingModes.NoWrap;
            }

            // ================= kolom tengah: tas siaga =================
            float midX = M + LeftW + M, midW = 1920f - 2 * M - LeftW - RightW - 2 * M;               // 1056
            var mid = UiKit.PanelAt(_root, "Bag", new Vector2(0, 1), new Vector2(midX, -Row2Y), new Vector2(midW, ColH));
            UiKit.IconImg(mid, Icon.Bag, UiTheme.Warn, UiTheme.IconPx, new Vector2(0, 1), new Vector2(M, -M));
            UiKit.TextIn(mid, "Tas Siaga", UiTheme.Text, TextAlignmentOptions.BottomLeft, true, 88, ColH - M - 32, M, M, "Judul");
            UiKit.TextIn(mid, "Pilih barang yang penting untuk bertahan. Kapasitas terbatas!", UiTheme.Muted, TextAlignmentOptions.TopLeft, false, 88, ColH - M - UiTheme.IconPx, M, M + 34, "Subjudul");
            float cellW = (midW - 2 * M - M) * 0.5f;
            var list = UiKit.GridScroll(mid, "Items", Vector2.zero, Vector2.one, new Vector2(M, M), new Vector2(-M, -(M + UiTheme.IconPx + M)), new Vector2(cellW, UiTheme.IconRowH), 2, M);
            foreach (var v in _lm.Pool) AddItemRow(list, v.Item);
            RefreshBag();

            // ================= kolom kanan: denah + tips =================
            float mapH = 572f;
            var right = UiKit.PanelAt(_root, "Map", new Vector2(1, 1), new Vector2(-M, -Row2Y), new Vector2(RightW, mapH));
            UiKit.TextIn(right, "Denah Level", UiTheme.Text, TextAlignmentOptions.TopLeft, true, M, 0, M, M, "Judul");
            var mapRt = UiKit.Rect(right, "MapImg", Vector2.zero, Vector2.one, new Vector2(M, 88), new Vector2(-M, -48)); var raw = mapRt.gameObject.AddComponent<RawImage>(); raw.texture = _lm.Minimap != null ? _lm.Minimap.Texture : null; raw.raycastTarget = false;
            mapRt.gameObject.AddComponent<AspectRatioFitter>().aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            mapRt.GetComponent<AspectRatioFitter>().aspectRatio = 1f;
            UiKit.IconImg(right, Icon.Flag, UiTheme.Accent, UiTheme.IconPx, new Vector2(0, 0), new Vector2(M, M));
            UiKit.TextIn(right, "Titik aman / titik kumpul (hijau)", UiTheme.Text, TextAlignmentOptions.MidlineLeft, false, 88, M, M, mapH - M - UiTheme.IconPx, "Legenda");

            float tipY = Row2Y + mapH + M, tipH = 1080f - M - tipY;
            var tips = UiKit.PanelAt(_root, "KakTips", new Vector2(1, 1), new Vector2(-M, -tipY), new Vector2(RightW, tipH));
            KakSiagaView.Create(tips, 96, new Vector2(0, 1), new Vector2(M, -M));
            UiKit.TextIn(tips, "Tips Kak Siaga", UiTheme.Text, TextAlignmentOptions.MidlineLeft, true, M + 96 + M, tipH - M - 96, M, M, "Judul");
            UiKit.TextIn(tips, "Isi tas hanya dengan barang yang penting. Kapasitas terbatas, jadi pilih dengan bijak.\n\nSaat gempa: merunduk, berlindung, dan bertahan.\n\nBantu keluarga dan tetangga yang membutuhkan. Selamat bersama!", UiTheme.Text, TextAlignmentOptions.TopLeft, false, M, M, M, M + 96 + M, "Isi");
        }

        private void AddItemRow(RectTransform list, ItemModel it)
        {
            var row = UiKit.Rect(list, "Item", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var bg = row.gameObject.AddComponent<Image>(); bg.sprite = UiTheme.Rounded; bg.type = Image.Type.Sliced; bg.color = UiTheme.Tint(0.1f); _rowBg[it.item_id] = bg;
            var btn = row.gameObject.AddComponent<Button>(); btn.targetGraphic = bg; row.gameObject.AddComponent<ButtonFx>();
            var chk = UiKit.Fixed(row, "Chk", new Vector2(0, 0.5f), new Vector2(M, 0), new Vector2(UiTheme.IconPx, UiTheme.IconPx)); var ci = chk.gameObject.AddComponent<Image>(); ci.sprite = UiTheme.Circle; ci.color = UiTheme.Tint(0.15f); ci.raycastTarget = false; _checks[it.item_id] = ci;
            UiKit.IconImg(chk, Icon.Check, UiTheme.Text, UiTheme.IconPx);
            chk.GetChild(0).gameObject.SetActive(false);
            UiKit.TextIn(row, it.name, UiTheme.Text, TextAlignmentOptions.TopLeft, true, 88, 0, M, 16, "Nama").textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.TextIn(row, "Bobot " + it.weight, UiTheme.Muted, TextAlignmentOptions.BottomLeft, false, 88, 16, M, 0, "Bobot");
            btn.onClick.AddListener(() => Toggle(it, row));
        }

        private void Toggle(ItemModel it, RectTransform row)
        {
            var bag = _lm.Player.Bag;
            if (bag.Has(it.item_id)) { bag.Remove(it); AudioManager.Instance.Play(Sfx.Click); }
            else if (bag.Add(it)) AudioManager.Instance.Play(Sfx.Pickup, 0.7f);
            else { AudioManager.Instance.Play(Sfx.Fail, 0.5f); UiTween.Pop(_capText.transform, 0.25f); _capText.text = "Tas penuh! Lepas barang lain dulu."; return; }
            RefreshBag();
        }

        private void RefreshBag()
        {
            var bag = _lm.Player.Bag; float k = (float)bag.Weight / bag.Capacity;
            _capFill.fillAmount = k; _capFill.color = k > 0.85f ? UiTheme.Warn : UiTheme.Accent;
            _capText.text = "Beban " + bag.Weight + " / " + bag.Capacity;
            foreach (var kv in _checks) { bool on = bag.Has(kv.Key); kv.Value.color = on ? UiTheme.Accent : UiTheme.Tint(0.15f); kv.Value.transform.GetChild(0).gameObject.SetActive(on); _rowBg[kv.Key].color = on ? new Color(0.52f, 0.82f, 0.72f, 0.42f) : UiTheme.Tint(0.1f); }
        }
    }
}
