using SiagaBencana.Core;
using SiagaBencana.Data;
using SiagaBencana.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiagaBencana.UI
{
    /// <summary>Dialog Keputusan: teks situasi, 2-3 opsi (klik atau angka 1-3), bar timer 8 detik (waktu nyata) selagi game melambat 30%.</summary>
    public class DecisionDialog : MonoBehaviour
    {
        private Canvas _canvas; private LevelManager _lm; private RectTransform _root; private Image _timerFill; private CanvasGroup _cg; private float _total;

        public static void Create(Canvas c, LevelManager lm) { var go = new GameObject("DecisionDialog"); var d = go.AddComponent<DecisionDialog>(); d._canvas = c; d._lm = lm; d._total = lm.Cfg.decision.durationSec; EventBus.Subscribe<DecisionPresented>(d.OnPresented); EventBus.Subscribe<DecisionAnswered>(d.OnAnswered); }
        private void OnDestroy() { EventBus.Unsubscribe<DecisionPresented>(OnPresented); EventBus.Unsubscribe<DecisionAnswered>(OnAnswered); }

        private void OnPresented(DecisionPresented e)
        {
            var dm = DecisionManager.Instance; var b = dm.Current; if (b == null) return;
            if (_root != null) Destroy(_root.gameObject);
            _root = UiKit.Full(_canvas.transform, "Decision"); _cg = _root.gameObject.AddComponent<CanvasGroup>(); _cg.alpha = 0; UiTween.Fade(_cg, 1f, 0.2f);
            var panel = UiKit.Fixed(_root, "Panel", new Vector2(0.5f, 0.5f), new Vector2(0, -12), new Vector2(1248, 648));
            UiKit.GlassPanel(panel, "Face", UiTheme.PanelSolid);
            UiTween.Pop(panel, 0.3f);
            UiKit.IconImg(panel, Icon.Alert, UiTheme.Warn, 64, new Vector2(0, 1), new Vector2(24, -24));
            var h = UiKit.Label(panel, "KEPUTUSAN", 30, UiTheme.Warn, TextAlignmentOptions.TopLeft, true); h.rectTransform.offsetMin = new Vector2(108, 0); h.rectTransform.offsetMax = new Vector2(-30, -48);
            var s = UiKit.Label(panel, b.Point.scenario_text, 38, UiTheme.Text, TextAlignmentOptions.TopLeft, true); s.rectTransform.offsetMin = new Vector2(48, 0); s.rectTransform.offsetMax = new Vector2(-48, -132);
            for (int i = 0; i < b.Options.Count; i++)
            {
                int k = i; var btn = UiKit.MakeButton(panel, (i + 1) + "   " + b.Options[i].option_text, new Vector2(1152, 96), () => dm.Answer(k), UiTheme.Blue, null, 29);
                var rt = (RectTransform)btn.transform; rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1); rt.anchoredPosition = new Vector2(0, -252 - i * 108);
                var t = btn.GetComponentInChildren<TextMeshProUGUI>(); t.alignment = TextAlignmentOptions.MidlineLeft; t.rectTransform.offsetMin = new Vector2(36, 0);
                UiTween.Slide(rt, rt.anchoredPosition + new Vector2(60, 0), rt.anchoredPosition, 0.3f, 0.08f * i);
            }
            var tb = UiKit.Fixed(panel, "TimerBar", new Vector2(0.5f, 0), new Vector2(0, 24), new Vector2(1152, 12)); var tbi = tb.gameObject.AddComponent<Image>(); tbi.sprite = UiTheme.Rounded; tbi.type = Image.Type.Sliced; tbi.color = UiTheme.Tint(0.12f);
            var fr = UiKit.Rect(tb, "Fill", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero); _timerFill = fr.gameObject.AddComponent<Image>(); _timerFill.sprite = UiTheme.Rounded; _timerFill.type = Image.Type.Filled; _timerFill.fillMethod = Image.FillMethod.Horizontal; _timerFill.color = UiTheme.Warn;
            var hint = UiKit.Label(panel, "Klik opsi atau tekan 1-3. Tanpa memilih = tidak bertindak.", 20, UiTheme.Muted, TextAlignmentOptions.BottomLeft); hint.rectTransform.offsetMin = new Vector2(48, 48);
        }

        private void OnAnswered(DecisionAnswered e) { if (_root != null) { var r = _root; UiTween.Fade(_cg, 0f, 0.2f, () => { if (r != null) Destroy(r.gameObject); }); _root = null; } }

        private void Update() { if (_root != null && DecisionManager.Instance.Active) _timerFill.fillAmount = Mathf.Clamp01(DecisionManager.Instance.Remaining / _total); }
    }

    /// <summary>Jeda (Esc) dan tas siaga dalam game (Tab).</summary>
    public class InGameOverlays : MonoBehaviour
    {
        private Canvas _canvas; private LevelManager _lm; private RectTransform _pause, _bag; private float _prevScale = 1f;

        public static void Create(Canvas c, LevelManager lm) { var go = new GameObject("InGameOverlays"); var o = go.AddComponent<InGameOverlays>(); o._canvas = c; o._lm = lm; }

        private void Update()
        {
            if (_lm == null || _lm.Finished) return;
            var st = GameManager.Instance.State.Current; bool play = st == GameState.Disaster || st == GameState.PostDisaster;
            if (InputReader.PauseDown() && (play || _pause != null)) { if (_pause != null) ClosePause(); else OpenPause(); }
            if (InputReader.BagDown() && play && _pause == null && !DecisionManager.Instance.Active) { if (_bag != null) CloseBag(); else OpenBag(); }
        }

        private void OpenPause()
        {
            if (_bag != null) CloseBag();
            _prevScale = Time.timeScale; Time.timeScale = 0f; _lm.Player.Active = false;
            _pause = UiKit.Full(_canvas.transform, "Pause"); UiKit.Img(_pause, "Dim", null, new Color(0.12f, 0.2f, 0.3f, 0.6f)).raycastTarget = true;
            var p = UiKit.Fixed(_pause, "Panel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(612, 624)); UiKit.GlassPanel(p, "Face", UiTheme.PanelSolid); UiTween.Pop(p, 0.25f);
            var t = UiKit.Label(p, "Jeda", 56, UiTheme.Text, TextAlignmentOptions.TopLeft, true); t.rectTransform.offsetMin = new Vector2(66, 0); t.rectTransform.offsetMax = new Vector2(-24, -36);
            string[] n = { "Lanjutkan", "Pengaturan", "Ulangi Level", "Menu Utama" }; Color[] c = { UiTheme.Accent, UiTheme.Blue, UiTheme.Warn, UiTheme.Danger };
            for (int i = 0; i < 4; i++)
            {
                int k = i; var b = UiKit.MakeButton(p, n[i], new Vector2(480, 96), () =>
                {
                    switch (k) { case 0: ClosePause(); break; case 1: SettingsPanel.Open(_canvas); break; case 2: Time.timeScale = 1f; GameManager.Instance.LoadLevel(_lm.Level.level_id); break; default: Time.timeScale = 1f; GameManager.Instance.LoadScene(SceneNames.MainMenu); break; }
                }, c[i], null, 30);
                var rt = (RectTransform)b.transform; rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1); rt.anchoredPosition = new Vector2(0, -156 - i * 108);
            }
        }
        private void ClosePause() { if (_pause != null) Destroy(_pause.gameObject); _pause = null; Time.timeScale = _prevScale; if (!_lm.Finished) _lm.Player.Active = true; }

        private void OpenBag()
        {
            _bag = UiKit.Full(_canvas.transform, "Bag"); var p = UiKit.Fixed(_bag, "Panel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(768, 648)); UiKit.GlassPanel(p, "Face", UiTheme.PanelSolid); UiTween.Pop(p, 0.2f);
            UiKit.IconImg(p, Icon.Bag, UiTheme.Warn, 64, new Vector2(0, 1), new Vector2(12, -12));
            var h = UiKit.Label(p, "Tas Siaga (Tab untuk tutup)", 34, UiTheme.Text, TextAlignmentOptions.TopLeft, true); h.rectTransform.offsetMin = new Vector2(96, 0); h.rectTransform.offsetMax = new Vector2(-20, -36);
            var list = UiKit.Scroll(p, "List", Vector2.zero, Vector2.one, new Vector2(12, 12), new Vector2(-12, -108), 12, 12);
            var bag = _lm.Player.Bag; if (bag.Items.Count == 0) { var e = UiKit.Label(list, "Tas kosong.", 28, UiTheme.Muted); UiKit.Elem(e.gameObject, 60); }
            foreach (var it in bag.Items.ToArray())
            {
                var ef = bag.EffectOf(it.item_id); var row = UiKit.Rect(list, "Row", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero); UiKit.Elem(row.gameObject, 96);
                var rb = row.gameObject.AddComponent<Image>(); rb.sprite = UiTheme.Rounded; rb.type = Image.Type.Sliced; rb.color = UiTheme.Tint(0.07f);
                var n = UiKit.Label(row, it.name, 27, UiTheme.Text, TextAlignmentOptions.MidlineLeft, true); n.rectTransform.offsetMin = new Vector2(24, 0); n.rectTransform.offsetMax = new Vector2(-250, 0);
                bool consumable = ef != null && (ef.type == "heal" || ef.type == "stamina_refill");
                if (consumable)
                {
                    var item = it; var ub = UiKit.MakeButton(row, "Gunakan", new Vector2(192, 72), null, UiTheme.Accent, null, 24); var rt = (RectTransform)ub.transform; rt.anchorMin = rt.anchorMax = new Vector2(1, 0.5f); rt.anchoredPosition = new Vector2(-108, 0);
                    ub.onClick.AddListener(() => { if (ef.type == "heal") _lm.Player.Stats.Heal(ef.value); else _lm.Player.Stats.RefillStamina(ef.value); _lm.Player.Stats.ReducePanic(5f); bag.Remove(item); AudioManager.Instance.Play(Sfx.Pickup); CloseBag(); OpenBag(); });
                }
                else { string note = ef != null && ef.type == "flashlight" ? "Tekan F" : "Pasif"; var nl = UiKit.Label(row, note, 22, UiTheme.Muted, TextAlignmentOptions.MidlineLeft); nl.rectTransform.offsetMin = new Vector2(540, 0); nl.rectTransform.offsetMax = new Vector2(-12, 0); }
            }
        }
        private void CloseBag() { if (_bag != null) Destroy(_bag.gameObject); _bag = null; }
    }
}
