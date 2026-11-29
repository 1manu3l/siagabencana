using SiagaBencana.Core;
using SiagaBencana.Data;
using SiagaBencana.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiagaBencana.UI
{
    /// <summary>Layar Debrief: animasi bintang, hitungan skor, kartu keputusan edukatif, evaluasi tas, badge/entri baru, dan Kak Siaga.</summary>
    public class DebriefScreen : MonoBehaviour
    {
        private Canvas _canvas; private LevelManager _lm; private RectTransform _root;
        public static void Create(Canvas c, LevelManager lm) { var go = new GameObject("Debrief"); var d = go.AddComponent<DebriefScreen>(); d._canvas = c; d._lm = lm; EventBus.Subscribe<LevelFinished>(d.OnFinished); }
        private void OnDestroy() { EventBus.Unsubscribe<LevelFinished>(OnFinished); }
        private void OnFinished(LevelFinished e) { UiTween.Delay(1.0f, Build); }

        private static void Row(RectTransform parent, string label, string value, Color? vc = null, float h = 44f)
        {
            var r = UiKit.Rect(parent, "Row", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero); UiKit.Elem(r.gameObject, h);
            var l = UiKit.Label(r, label, 24, UiTheme.Muted, TextAlignmentOptions.MidlineLeft); var v = UiKit.Label(r, value, 26, vc ?? UiTheme.Text, TextAlignmentOptions.MidlineLeft, true);
            l.rectTransform.anchorMax = new Vector2(0.78f, 1); v.rectTransform.anchorMin = new Vector2(0.78f, 0);
        }

        private void Build()
        {
            var r = _lm.Result; if (r == null) return; var db = DatabaseManager.Instance;
            _root = UiKit.Full(_canvas.transform, "DebriefRoot"); var cg = _root.gameObject.AddComponent<CanvasGroup>(); cg.alpha = 0; UiTween.Fade(cg, 1f, 0.6f);
            UiKit.Img(_root, "Dim", null, new Color(0.85f, 0.90f, 0.95f, 0.97f)).raycastTarget = true; UiKit.Brand(_root);
            bool ok = r.Result == "selamat";
            string title = ok ? "Berhasil Selamat!" : (r.Result == "waktu_habis" ? "Waktu Habis" : "Level Gagal");
            var hd = UiKit.Label(_root, title, 76, ok ? UiTheme.Accent : UiTheme.Warn, TextAlignmentOptions.TopLeft, true); hd.rectTransform.offsetMin = new Vector2(384, 0); hd.rectTransform.offsetMax = new Vector2(-12, -36);
            var sub = UiKit.Label(_root, r.Extra.title + "  |  Mode " + r.Mode, 28, UiTheme.Muted, TextAlignmentOptions.TopLeft); sub.rectTransform.offsetMin = new Vector2(384, 0); sub.rectTransform.offsetMax = new Vector2(-12, -72);

            // kiri: bintang + skor
            var left = UiKit.Rect(_root, "Left", new Vector2(0, 0), new Vector2(0, 1), new Vector2(12, 112), new Vector2(468, -136)); UiKit.GlassPanel(left, "Panel");
            for (int i = 0; i < 3; i++)
            {
                var star = UiKit.IconImg(left, Icon.Star, UiTheme.Tint(0.14f), 64, new Vector2(0.5f, 1), new Vector2((i - 1) * 76, -24)); int k = i;
                if (i < r.Stars) UiTween.Delay(0.9f + i * 0.55f, () => { star.color = UiTheme.Gold; UiTween.Pop(star.transform, 0.55f); AudioManager.Instance.Play(Sfx.Star); });
            }
            var sc = UiKit.Label(left, "Skor 0", 120, UiTheme.Text, TextAlignmentOptions.TopLeft, true); sc.rectTransform.offsetMin = new Vector2(24, 0); sc.rectTransform.offsetMax = new Vector2(-24, -100);
            UiTween.Count(v => sc.text = "Skor " + v, 0, r.Score, 1.6f, 0.5f);
            var mx = UiKit.Label(left, "dari skor maksimum " + r.MaxScore, 24, UiTheme.Muted, TextAlignmentOptions.TopLeft); mx.rectTransform.offsetMin = new Vector2(24, 0); mx.rectTransform.offsetMax = new Vector2(-24, -128);
            var rows = UiKit.Rect(left, "Rows", Vector2.zero, Vector2.one, new Vector2(24, 24), new Vector2(-24, -168)); var vl = rows.gameObject.AddComponent<VerticalLayoutGroup>(); vl.childControlHeight = true; vl.childControlWidth = true; vl.childForceExpandHeight = false; vl.spacing = 2;
            var b = r.Breakdown;
            Row(rows, "Sisa HP (x2)", "+" + b.Hp); Row(rows, "NPC selamat " + r.NpcsSaved + "/" + r.NpcsTotal, "+" + b.Npc);
            Row(rows, "Keputusan benar", "+" + b.Correct, UiTheme.Accent); Row(rows, "Keputusan salah", b.Wrong.ToString(), b.Wrong < 0 ? UiTheme.Danger : UiTheme.Text);
            Row(rows, "Bonus waktu", "+" + b.TimeBonus); Row(rows, "Skor tas", (b.Bag >= 0 ? "+" : "") + b.Bag, b.Bag < 0 ? UiTheme.Danger : UiTheme.Text);
            if (b.Utility > 0) Row(rows, "Listrik/gas dimatikan", "+" + b.Utility);
            Row(rows, "Puncak panik", Mathf.RoundToInt(r.PeakPanic) + "%", r.PeakPanic < 30 ? UiTheme.Accent : UiTheme.Text);

            // kanan: pembelajaran
            var right = UiKit.Rect(_root, "Right", new Vector2(0, 0), new Vector2(1, 1), new Vector2(492, 112), new Vector2(-12, -136)); UiKit.GlassPanel(right, "Panel");
            var rh = UiKit.Label(right, "Apa yang bisa dipelajari", 34, UiTheme.Text, TextAlignmentOptions.TopLeft, true); rh.rectTransform.offsetMin = new Vector2(24, 0); rh.rectTransform.offsetMax = new Vector2(-20, -24);
            var list = UiKit.Scroll(right, "List", Vector2.zero, Vector2.one, new Vector2(12, 12), new Vector2(-12, -60), 12, 12);
            foreach (var d in r.Decisions)
            {
                var card = UiKit.Rect(list, "Decision", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero); var bg = card.gameObject.AddComponent<Image>(); bg.sprite = UiTheme.Rounded; bg.type = Image.Type.Sliced; bg.color = d.IsCorrect ? new Color(0.18f, 0.75f, 0.56f, 0.14f) : new Color(0.9f, 0.4f, 0.3f, 0.14f);
                var v = card.gameObject.AddComponent<VerticalLayoutGroup>(); v.padding = new RectOffset(88, 24, 18, 18); v.spacing = 6; v.childControlHeight = true; v.childControlWidth = true; v.childForceExpandHeight = false;
                UiKit.IconImg(card, d.IsCorrect ? Icon.Check : Icon.Cross, d.IsCorrect ? UiTheme.Accent : UiTheme.Danger, 64, new Vector2(0, 1), new Vector2(12, -18));
                var s1 = UiKit.Label(card, d.Point.scenario_text, 25, UiTheme.Text, TextAlignmentOptions.TopLeft, true); s1.gameObject.AddComponent<LayoutElement>().minHeight = 34;
                var s2 = UiKit.Label(card, (d.WasDefault ? "Kamu tidak memilih (tidak bertindak)." : "Pilihanmu: " + d.Chosen.option_text), 23, d.IsCorrect ? UiTheme.Accent : UiTheme.Warn, TextAlignmentOptions.TopLeft, true); s2.gameObject.AddComponent<LayoutElement>().minHeight = 30;
                var s3 = UiKit.Label(card, d.Chosen.feedback_text, 22, UiTheme.Muted, TextAlignmentOptions.TopLeft); s3.gameObject.AddComponent<LayoutElement>().minHeight = 30;
                if (!d.IsCorrect && d.Correct != null) { var s4 = UiKit.Label(card, "Yang benar: " + d.Correct.option_text + ". " + d.Correct.feedback_text, 22, UiTheme.Text, TextAlignmentOptions.TopLeft); s4.gameObject.AddComponent<LayoutElement>().minHeight = 30; }
            }
            if (r.Decisions.Count == 0) { var e = UiKit.Label(list, "Tidak ada keputusan yang dicatat.", 24, UiTheme.Muted); UiKit.Elem(e.gameObject, 50); }
            var th = UiKit.Label(list, "ISI TAS & EVALUASI", 24, UiTheme.Warn, TextAlignmentOptions.Left, true); UiKit.Elem(th.gameObject, 44);
            foreach (var it in r.Bag) Row(list, it.name + "  -  " + it.educational_note, (it.score_value >= 0 ? "+" : "") + it.score_value, it.score_value < 0 ? UiTheme.Danger : UiTheme.Accent, 56);
            foreach (var it in r.MissingEssentials) Row(list, "Terlewat: " + it.name + "  -  " + it.educational_note, "!", UiTheme.Warn, 56);
            if (r.PerfectBag) { var pb = UiKit.Label(list, "Tas Sempurna: semua item esensial dibawa tanpa pengecoh.", 24, UiTheme.Accent, TextAlignmentOptions.Left, true); UiKit.Elem(pb.gameObject, 50); }
            foreach (var bd in r.NewBadges) { var bl = UiKit.Label(list, "Badge baru: " + bd.name + " - " + bd.description, 25, UiTheme.Gold, TextAlignmentOptions.Left, true); UiKit.Elem(bl.gameObject, 52); }
            foreach (var en in r.NewEntries) { var el = UiKit.Label(list, "Ensiklopedia terbuka: " + en.title, 25, UiTheme.Blue, TextAlignmentOptions.Left, true); UiKit.Elem(el.gameObject, 52); }

            // kak siaga
            var ks = KakSiagaView.Create(_root, 96, new Vector2(1, 0), new Vector2(-12, 12));
            string msg = ok ? (r.Stars >= 3 ? "Luar biasa! Kamu siaga bencana sejati." : "Bagus! Coba perbaiki keputusan yang salah untuk bintang lebih banyak.") : "Tidak apa-apa. Belajar dari keputusan tadi, lalu coba lagi!";
            var bub = UiKit.PanelAt(_root, "Bubble", new Vector2(1, 0), new Vector2(-120, 12), new Vector2(552, 96), UiTheme.PanelSolid);
            var bt = UiKit.Label(bub, msg, 24, UiTheme.Text, TextAlignmentOptions.MidlineLeft, true); bt.rectTransform.offsetMin = new Vector2(12, 0); bt.rectTransform.offsetMax = new Vector2(-12, 0); UiTween.Pop(bub, 0.4f, 1.2f);

            // tombol
            var gm = GameManager.Instance; float x = 12f;
            void Btn(string t, System.Action a, Color c, Icon ic) { var bt2 = UiKit.MakeButton(_root, t, new Vector2(300, UiTheme.IconRowH), a, c, ic, 26); var rt = (RectTransform)bt2.transform; rt.anchorMin = rt.anchorMax = new Vector2(0, 0); rt.pivot = new Vector2(0, 0); rt.anchoredPosition = new Vector2(x, 12); x += 312f; }
            Btn("Ulangi", () => gm.LoadLevel(r.Level.level_id), UiTheme.Warn, Icon.Play);
            if (ok && r.NextUnlocked) Btn("Level Berikutnya", () => gm.LoadLevel(r.NextLevelId), UiTheme.Accent, Icon.Flag);
            Btn("Pilih Level", () => gm.LoadScene(SceneNames.LevelSelect), UiTheme.Blue, Icon.Flag);
            if (!(ok && r.NextUnlocked)) Btn("Menu Utama", () => gm.LoadScene(SceneNames.MainMenu), UiTheme.Slate, Icon.Gear);
        }
    }
}
