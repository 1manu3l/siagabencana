using SiagaBencana.Core;
using SiagaBencana.Data;
using SiagaBencana.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiagaBencana.UI
{
    /// <summary>Layar hasil level: bintang, skor, rincian poin, kartu pembelajaran keputusan, evaluasi tas, badge, dan Kak Siaga. Gaya sama dengan menu utama (krem, tinta navy, oranye).</summary>
    public class DebriefScreen : MonoBehaviour
    {
        private static readonly Color Ink = UiTheme.Ink, Cream = UiTheme.Cream, Sunset = UiTheme.Sunset;
        private static readonly Color StarGold = new Color(0.98f, 0.78f, 0.22f), StarEmpty = new Color(0.88f, 0.84f, 0.76f);
        private Canvas _canvas; private LevelManager _lm; private RectTransform _root;
        public static void Create(Canvas c, LevelManager lm) { var go = new GameObject("Debrief"); var d = go.AddComponent<DebriefScreen>(); d._canvas = c; d._lm = lm; EventBus.Subscribe<LevelFinished>(d.OnFinished); }
        private void OnDestroy() { EventBus.Unsubscribe<LevelFinished>(OnFinished); }
        private void OnFinished(LevelFinished e) { UiTween.Delay(1.0f, Build); }

        // ---------- komponen kecil ----------
        private static void Row(RectTransform parent, string label, string value, Color vc, float h = 48f)
        {
            var r = UiKit.Rect(parent, "Baris", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero); UiKit.Elem(r.gameObject, h);
            var l = MainMenuView.Txt(r, label, 25, Ink, TextAlignmentOptions.MidlineLeft, false, "Label"); l.rectTransform.anchorMax = new Vector2(0.7f, 1);
            var v = MainMenuView.Txt(r, value, 28, vc, TextAlignmentOptions.MidlineRight, true, "Nilai"); v.rectTransform.anchorMin = new Vector2(0.7f, 0);
            var ln = UiKit.Rect(r, "Garis", Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 2)); var li = ln.gameObject.AddComponent<Image>(); li.color = new Color(Ink.r, Ink.g, Ink.b, 0.14f); li.raycastTarget = false;
        }

        /// <summary>Kartu berisi teks bertumpuk (tinggi menyesuaikan isi): garis tepi tinta + bibir bawah + permukaan berwarna. Mengembalikan wadah teks.</summary>
        private static RectTransform Card(RectTransform list, Color face, int padLeft = 112, int padRight = 24)
        {
            var root = UiKit.Rect(list, "Kartu", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var bi = root.gameObject.AddComponent<Image>(); bi.sprite = UiTheme.Rounded; bi.type = Image.Type.Sliced; bi.color = Ink; bi.raycastTarget = false;
            var rv = root.gameObject.AddComponent<VerticalLayoutGroup>(); rv.padding = new RectOffset(4, 4, 4, 10); rv.childControlWidth = true; rv.childControlHeight = true; rv.childForceExpandWidth = true; rv.childForceExpandHeight = false;
            var f = UiKit.Rect(root, "Isi", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var fi = f.gameObject.AddComponent<Image>(); fi.sprite = UiTheme.Rounded; fi.type = Image.Type.Sliced; fi.color = face; fi.raycastTarget = false;
            var fv = f.gameObject.AddComponent<VerticalLayoutGroup>(); fv.padding = new RectOffset(padLeft, padRight, 16, 16); fv.spacing = 6; fv.childControlWidth = true; fv.childControlHeight = true; fv.childForceExpandWidth = true; fv.childForceExpandHeight = false;
            return f;
        }

        private static TextMeshProUGUI Line(RectTransform card, string text, float size, Color color, bool bold)
        {
            var t = MainMenuView.Txt(card, text, size, color, TextAlignmentOptions.TopLeft, bold, "Teks"); t.textWrappingMode = TextWrappingModes.Normal; return t;
        }

        private static void Ignore(Image im) { im.gameObject.AddComponent<LayoutElement>().ignoreLayout = true; }

        /// <summary>Lencana bulat bergaris tinta di kiri kartu (ukuran tetap, tidak ikut layout).</summary>
        private static void Medal(RectTransform card, Icon icon, Color fill)
        {
            Ignore(MainMenuView.Pic(card, "LencanaTepi", UiTheme.Circle, Ink, new Vector2(0, 1), new Vector2(18, -18), 76));
            Ignore(MainMenuView.Pic(card, "Lencana", UiTheme.Circle, fill, new Vector2(0, 1), new Vector2(22, -22), 68));
            Ignore(MainMenuView.Pic(card, "Ikon", UiTheme.IconSprite(icon), Ink, new Vector2(0, 1), new Vector2(36, -36), 40));
        }

        private static void ItemCard(RectTransform list, Color face, string name, string note, string value, Color valueColor)
        {
            var f = Card(list, face, 24, 120);
            Line(f, name, 25, Ink, true); if (!string.IsNullOrEmpty(note)) Line(f, note, 22, UiTheme.Muted, false);
            var v = MainMenuView.Txt(f, value, 32, valueColor, TextAlignmentOptions.MidlineRight, true, "Nilai"); v.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var vr = v.rectTransform; vr.anchorMin = vr.anchorMax = new Vector2(1, 0.5f); vr.pivot = new Vector2(1, 0.5f); vr.sizeDelta = new Vector2(100, 44); vr.anchoredPosition = new Vector2(-18, 0);
        }

        private void Build()
        {
            var r = _lm.Result; if (r == null) return;
            _root = UiKit.Full(_canvas.transform, "DebriefRoot"); var cg = _root.gameObject.AddComponent<CanvasGroup>(); cg.alpha = 0; UiTween.Fade(cg, 1f, 0.6f);
            Backdrop.Build(_root); UiKit.Img(_root, "Blok", null, new Color(0, 0, 0, 0)).raycastTarget = true;   // menutup HUD level di belakang
            bool ok = r.Result == "selamat";
            string title = ok ? "BERHASIL SELAMAT!" : (r.Result == "waktu_habis" ? "WAKTU HABIS" : "LEVEL GAGAL");

            // ---- judul + keterangan level ----
            var hd = MainMenuView.OutlinedText(_root, title, 84, ok ? Cream : new Color(0.97f, 0.66f, 0.58f), 5f, new Vector2(72, -24), new Vector2(1100, 100), 4f); hd.localRotation = Quaternion.Euler(0, 0, -1.5f);
            string subText = r.Extra.title + "  ·  Mode " + r.Mode;
            RectTransform sf; var sp = MainMenuView.Plate(_root, "Keterangan", new Vector2(0, 1), new Vector2(78, -134), new Vector2(50 + subText.Length * 13.5f, 48), Cream, 5, 3, out sf); sp.localRotation = Quaternion.Euler(0, 0, -0.6f);
            MainMenuView.Txt(sf, subText, 24, Ink, TextAlignmentOptions.Center, true, "Teks");

            // ---- kiri: bintang + skor + rincian ----
            var left = UiKit.Rect(_root, "Kiri", new Vector2(0, 0), new Vector2(0, 1), new Vector2(72, 148), new Vector2(632, -204)); RectTransform lf; MainMenuView.BuildPlate(left, Cream, 8, 4, true, out lf);
            for (int i = 0; i < 3; i++)
            {
                var pos = new Vector2((i - 1) * 108, -24f);
                MainMenuView.Pic(lf, "BintangTepi", UiTheme.IconSprite(Icon.Star), Ink, new Vector2(0.5f, 1), pos + new Vector2(0, 4), 100);
                var fill = MainMenuView.Pic(lf, "Bintang", UiTheme.IconSprite(Icon.Star), StarEmpty, new Vector2(0.5f, 1), pos, 88);
                if (i < r.Stars) UiTween.Delay(0.9f + i * 0.55f, () => { fill.color = StarGold; UiTween.Pop(fill.transform, 0.55f); AudioManager.Instance.Play(Sfx.Star); });
            }
            var sc = MainMenuView.Txt(lf, "0", 92, Ink, TextAlignmentOptions.Top, true, "Skor"); sc.rectTransform.offsetMin = new Vector2(20, 0); sc.rectTransform.offsetMax = new Vector2(-20, -122);
            UiTween.Count(v => sc.text = v.ToString(), 0, r.Score, 1.6f, 0.5f);
            var mx = MainMenuView.Txt(lf, "dari skor maksimum " + r.MaxScore, 24, UiTheme.Muted, TextAlignmentOptions.Top, false, "Maks"); mx.rectTransform.offsetMin = new Vector2(20, 0); mx.rectTransform.offsetMax = new Vector2(-20, -228);
            var rows = UiKit.Rect(lf, "Baris", Vector2.zero, Vector2.one, new Vector2(28, 20), new Vector2(-28, -274)); var vl = rows.gameObject.AddComponent<VerticalLayoutGroup>(); vl.childControlHeight = true; vl.childControlWidth = true; vl.childForceExpandHeight = false;
            var b = r.Breakdown;
            Row(rows, "Sisa HP (x2)", "+" + b.Hp, Ink); Row(rows, "NPC selamat " + r.NpcsSaved + "/" + r.NpcsTotal, "+" + b.Npc, Ink);
            Row(rows, "Keputusan benar", "+" + b.Correct, UiTheme.AccentText); Row(rows, "Keputusan salah", b.Wrong.ToString(), b.Wrong < 0 ? UiTheme.DangerText : Ink);
            Row(rows, "Bonus waktu", "+" + b.TimeBonus, Ink); Row(rows, "Skor tas", (b.Bag >= 0 ? "+" : "") + b.Bag, b.Bag < 0 ? UiTheme.DangerText : Ink);
            if (b.Utility > 0) Row(rows, "Listrik/gas dimatikan", "+" + b.Utility, Ink);
            Row(rows, "Puncak panik", Mathf.RoundToInt(r.PeakPanic) + "%", r.PeakPanic < 30 ? UiTheme.AccentText : Ink);

            // ---- kanan: pembelajaran ----
            var right = UiKit.Rect(_root, "Kanan", new Vector2(0, 0), new Vector2(1, 1), new Vector2(664, 148), new Vector2(-72, -204)); RectTransform rf; MainMenuView.BuildPlate(right, Cream, 8, 4, true, out rf);
            var rh = MainMenuView.Txt(rf, "APA YANG BISA DIPELAJARI", 30, Ink, TextAlignmentOptions.TopLeft, true, "Judul"); rh.characterSpacing = 3; rh.rectTransform.offsetMin = new Vector2(28, 0); rh.rectTransform.offsetMax = new Vector2(-20, -22);
            var list = UiKit.Scroll(rf, "Daftar", Vector2.zero, Vector2.one, new Vector2(14, 14), new Vector2(-14, -76), 14, 6);
            var vpHit = list.parent.gameObject.AddComponent<Image>(); vpHit.color = new Color(0, 0, 0, 0); vpHit.raycastTarget = true;   // area scroll harus bisa terkena kursor
            foreach (var d in r.Decisions)
            {
                var c = Card(list, d.IsCorrect ? new Color(0.87f, 0.95f, 0.86f) : new Color(0.99f, 0.88f, 0.83f));
                Medal(c, d.IsCorrect ? Icon.Check : Icon.Cross, d.IsCorrect ? UiTheme.Accent : UiTheme.Danger);
                Line(c, d.Point.scenario_text, 26, Ink, true);
                Line(c, d.WasDefault ? "Kamu tidak memilih (tidak bertindak)." : "Pilihanmu: " + d.Chosen.option_text, 24, d.IsCorrect ? UiTheme.AccentText : UiTheme.WarnText, true);
                Line(c, d.Chosen.feedback_text, 22, UiTheme.Muted, false);
                if (!d.IsCorrect && d.Correct != null) Line(c, "Yang benar: " + d.Correct.option_text + ". " + d.Correct.feedback_text, 22, Ink, false);
            }
            if (r.Decisions.Count == 0) { var e = MainMenuView.Txt(list, "Tidak ada keputusan yang dicatat.", 24, UiTheme.Muted, TextAlignmentOptions.MidlineLeft, false, "Kosong"); UiKit.Elem(e.gameObject, 50); }

            var th = MainMenuView.Txt(list, "ISI TAS & EVALUASI", 26, Ink, TextAlignmentOptions.MidlineLeft, true, "JudulTas"); th.characterSpacing = 3; UiKit.Elem(th.gameObject, 52);
            foreach (var it in r.Bag) ItemCard(list, it.score_value < 0 ? new Color(0.99f, 0.88f, 0.83f) : new Color(0.87f, 0.95f, 0.86f), it.name, it.educational_note, (it.score_value >= 0 ? "+" : "") + it.score_value, it.score_value < 0 ? UiTheme.DangerText : UiTheme.AccentText);
            foreach (var it in r.MissingEssentials) ItemCard(list, new Color(1f, 0.93f, 0.78f), "Terlewat: " + it.name, it.educational_note, "!", UiTheme.WarnText);
            if (r.PerfectBag) { var pc = Card(list, new Color(0.87f, 0.95f, 0.86f), 24, 24); Line(pc, "Tas Sempurna: semua item esensial dibawa tanpa pengecoh.", 25, UiTheme.AccentText, true); }
            foreach (var bd in r.NewBadges) { var bc = Card(list, new Color(1f, 0.94f, 0.72f)); Medal(bc, Icon.Medal, UiTheme.Gold); Line(bc, "Badge baru: " + bd.name, 26, Ink, true); Line(bc, bd.description, 22, UiTheme.Muted, false); }
            foreach (var en in r.NewEntries) { var ec = Card(list, new Color(0.86f, 0.92f, 0.98f)); Medal(ec, Icon.Book, UiTheme.Blue); Line(ec, "Ensiklopedia terbuka: " + en.title, 26, Ink, true); }

            // ---- Kak Siaga + bubble ----
            KakSiagaView.Create(_root, 120, new Vector2(1, 0), new Vector2(-24, 20));
            string msg = ok ? (r.Stars >= 3 ? "Luar biasa! Kamu siaga bencana sejati." : "Bagus! Coba perbaiki keputusan yang salah untuk bintang lebih banyak.") : "Tidak apa-apa. Belajar dari keputusan tadi, lalu coba lagi!";
            RectTransform bf; var bub = MainMenuView.Plate(_root, "Bubble", new Vector2(1, 0), new Vector2(-160, 36), new Vector2(600, 104), Cream, 6, 3, out bf); bub.localRotation = Quaternion.Euler(0, 0, -0.8f);
            var bt = MainMenuView.Txt(bf, msg, 26, Ink, TextAlignmentOptions.MidlineLeft, true, "Teks"); bt.textWrappingMode = TextWrappingModes.Normal; bt.rectTransform.offsetMin = new Vector2(24, 0); bt.rectTransform.offsetMax = new Vector2(-20, 0);
            UiTween.Pop(bub, 0.4f, 1.2f);

            // ---- tombol (kiri bawah) ----
            var gm = GameManager.Instance; float x = 72f; bool next = ok && r.NextUnlocked;
            void Btn(string t, System.Action a, bool primary, Icon ic)
            {
                var size = primary ? new Vector2(420, 96) : new Vector2(300, 76);
                var bn = MainMenuView.Tombol(_root, t, Vector2.zero, size, primary ? Sunset : Cream, ic, Ink, primary ? 36 : 28, primary, a);
                var rt = (RectTransform)bn.transform; rt.anchorMin = rt.anchorMax = Vector2.zero; rt.pivot = Vector2.zero; rt.anchoredPosition = new Vector2(x, 36); x += size.x + 16f;
            }
            if (next) Btn("Level Berikutnya", () => gm.LoadLevel(r.NextLevelId), true, Icon.Flag);
            Btn("Ulangi", () => gm.LoadLevel(r.Level.level_id), !next, Icon.Play);
            Btn("Pilih Level", () => gm.LoadScene(SceneNames.LevelSelect), false, Icon.Flag);
            if (!next) Btn("Menu Utama", () => gm.LoadScene(SceneNames.MainMenu), false, Icon.Shield);
        }
    }
}