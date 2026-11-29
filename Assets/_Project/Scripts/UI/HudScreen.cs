using SiagaBencana.Core;
using SiagaBencana.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiagaBencana.UI
{
    /// <summary>
    /// HUD (redesain, grid 12 px pada 1920x1080, ikon 64 px, Roboto 18 rata kiri, palet pastel):
    ///  - kiri atas   : logo/brand asli
    ///  - tengah atas : timer + fase bencana
    ///  - kanan atas  : panel status (beban tas, NPC selamat)
    ///  - kiri bawah  : HUD gameplay (nyawa, stamina, panik) dan tips Kak Siaga di sebelahnya
    ///  - tengah bawah: prompt interaksi; penanda titik aman mengambang di tepi layar
    /// </summary>
    public class HudScreen : MonoBehaviour
    {
        private const float M = UiTheme.Margin, VitalsW = 360f, VitalsH = M + 3 * UiTheme.IconPx + 2 * M + M;   // 240

        private LevelManager _lm; private PlayerController _p; private Camera _cam;
        private Image _hp, _st, _pn, _vig, _arrow; private TextMeshProUGUI _hpT, _stT, _pnT, _timer, _bag, _npc, _prompt, _tip, _phase; private RectTransform _arrowRt, _tipRt, _promptRt;
        private CanvasGroup _group, _tipGroup; private float _tipT; private Image _timerIcon;
        private int _lastSec = -1, _lastHp = -1, _lastSt = -1, _lastPn = -1; private string _lastBag, _lastNpc;

        public static HudScreen Create(Canvas canvas, LevelManager lm)
        { var go = new GameObject("HUD"); var h = go.AddComponent<HudScreen>(); h._lm = lm; h._p = lm.Player; h.Build(canvas); return h; }

        private void Build(Canvas canvas)
        {
            var root = UiKit.Full(canvas.transform, "Hud"); transform.SetParent(root, false); _group = root.gameObject.AddComponent<CanvasGroup>(); _group.alpha = 0f; _group.blocksRaycasts = false;
            _vig = UiKit.Img(root, "Vignette", UiTheme.Gradient, new Color(0.8f, 0.05f, 0.05f, 0f));

            // ---- kiri atas: logo asli ----
            UiKit.Brand(root);

            // ---- tengah atas: timer + fase ----
            float th = UiTheme.TopBarH;
            var tp = UiKit.PanelAt(root, "TimerPanel", new Vector2(0.5f, 1), new Vector2(0, -M), new Vector2(456, th));
            _timerIcon = UiKit.IconImg(tp, Icon.Clock, UiTheme.Text, UiTheme.IconPx, new Vector2(0, 0.5f), new Vector2(M, 0));
            _timer = UiKit.TextIn(tp, "00:00", UiTheme.Text, TextAlignmentOptions.BottomLeft, true, 88, th * 0.5f, M, 0, "Timer"); _timer.textWrappingMode = TextWrappingModes.NoWrap;
            _phase = UiKit.TextIn(tp, "", UiTheme.Muted, TextAlignmentOptions.TopLeft, false, 88, 0, M, th * 0.5f + 2, "Fase"); _phase.textWrappingMode = TextWrappingModes.NoWrap;

            // ---- kanan: panel status ----
            float rh = M + UiTheme.IconPx + M + UiTheme.IconPx + M;                      // 164
            var rp = UiKit.PanelAt(root, "StatusPanel", new Vector2(1, 1), new Vector2(-M, -M), new Vector2(264, rh));
            UiKit.IconImg(rp, Icon.Bag, UiTheme.Warn, UiTheme.IconPx, new Vector2(0, 1), new Vector2(M, -M));
            _bag = UiKit.TextIn(rp, "", UiTheme.Text, TextAlignmentOptions.MidlineLeft, true, 88, rh - M - UiTheme.IconPx, M, M, "Beban"); _bag.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.IconImg(rp, Icon.Person, UiTheme.Accent, UiTheme.IconPx, new Vector2(0, 1), new Vector2(M, -(2 * M + UiTheme.IconPx)));
            _npc = UiKit.TextIn(rp, "", UiTheme.Text, TextAlignmentOptions.MidlineLeft, true, 88, M, M, 2 * M + UiTheme.IconPx, "Selamat"); _npc.textWrappingMode = TextWrappingModes.NoWrap;

            // ---- kiri bawah: HUD gameplay (vital) ----
            var vp = UiKit.PanelAt(root, "VitalsPanel", new Vector2(0, 0), new Vector2(M, M), new Vector2(VitalsW, VitalsH));
            float w = VitalsW - 2 * M, step = UiTheme.IconPx + M;
            _hp = UiKit.StatBar(vp, "HP", Icon.Heart, new Color(0.94f, 0.58f, 0.62f), new Vector2(M, -M), w, out _hpT);
            _st = UiKit.StatBar(vp, "Stamina", Icon.Bolt, UiTheme.Gold, new Vector2(M, -M - step), w, out _stT);
            _pn = UiKit.StatBar(vp, "Panik", Icon.Alert, UiTheme.Warn, new Vector2(M, -M - 2 * step), w, out _pnT);

            // ---- kiri bawah (di samping vital): tips Kak Siaga ----
            float tipX = M + VitalsW + M;
            _tipRt = UiKit.Fixed(root, "Tip", new Vector2(0, 0), new Vector2(tipX, M), new Vector2(840, 120)); _tipGroup = _tipRt.gameObject.AddComponent<CanvasGroup>(); _tipGroup.alpha = 0f;
            UiKit.GlassPanel(_tipRt, "Panel", UiTheme.PanelSolid);
            KakSiagaView.Create(_tipRt, 96, new Vector2(0, 0.5f), new Vector2(M, 0));
            _tip = UiKit.TextIn(_tipRt, "", UiTheme.Text, TextAlignmentOptions.MidlineLeft, true, M + 96 + M, M, M, M, "TipText");

            // ---- tengah bawah: prompt interaksi ----
            _promptRt = UiKit.PanelAt(root, "Prompt", new Vector2(0.5f, 0), new Vector2(0, M + 120 + M), new Vector2(480, 60));
            _prompt = UiKit.TextIn(_promptRt, "", UiTheme.Text, TextAlignmentOptions.MidlineLeft, true, M, 0, M, 0, "PromptText"); _promptRt.gameObject.SetActive(false);

            // ---- penanda titik aman ----
            _arrowRt = UiKit.Fixed(root, "SafeArrow", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(UiTheme.IconRowH, UiTheme.IconRowH)); _arrow = _arrowRt.gameObject.AddComponent<Image>(); _arrow.sprite = UiTheme.Circle; _arrow.color = new Color(0.52f, 0.82f, 0.72f, 0.95f); _arrow.raycastTarget = false;
            UiKit.IconImg(_arrowRt, Icon.Flag, UiTheme.Deep(UiTheme.Accent), UiTheme.IconPx);

            EventBus.Subscribe<TipRequested>(OnTip); EventBus.Subscribe<GameStateChanged>(OnState);
            _cam = Camera.main;
        }

        private void OnDestroy() { EventBus.Unsubscribe<TipRequested>(OnTip); EventBus.Unsubscribe<GameStateChanged>(OnState); }
        private void OnState(GameStateChanged e)
        {
            bool play = e.To == GameState.Disaster || e.To == GameState.PostDisaster;
            UiTween.Fade(_group, play ? 1f : 0f, 0.4f);
        }
        private void OnTip(TipRequested t)
        {
            float x = M + VitalsW + M; _tip.text = t.Text; _tipT = t.Duration; UiTween.Fade(_tipGroup, 1f, 0.25f);
            UiTween.Slide(_tipRt, new Vector2(x, -30), new Vector2(x, M), 0.35f); AudioManager.Instance.Play(Sfx.Tick, 0.8f);
        }

        private void Update()
        {
            if (_lm == null || _p == null) return;
            var s = _p.Stats;
            _hp.fillAmount = Mathf.Lerp(_hp.fillAmount, s.Hp / s.HpMax, Time.unscaledDeltaTime * 10f);
            _st.fillAmount = s.Stamina / s.StaminaMax; _st.color = s.Exhausted ? UiTheme.Danger : UiTheme.Gold;
            _pn.fillAmount = s.Panic01; _pn.color = Color.Lerp(UiTheme.Warn, UiTheme.Danger, s.Panic01);
            int hp = Mathf.RoundToInt(100f * s.Hp / s.HpMax), st = Mathf.RoundToInt(100f * s.Stamina / s.StaminaMax) + (s.Exhausted ? 1000 : 0), pn = Mathf.RoundToInt(100f * s.Panic01);
            if (hp != _lastHp) { _lastHp = hp; _hpT.text = "Nyawa  " + hp + "%"; }
            if (st != _lastSt) { _lastSt = st; _stT.text = "Stamina  " + (st % 1000) + "%" + (st >= 1000 ? "  (habis)" : ""); }
            if (pn != _lastPn) { _lastPn = pn; _pnT.text = "Panik  " + pn + "%"; }

            float tl = _lm.TimeLeft; int sec = Mathf.CeilToInt(tl); if (sec != _lastSec) { _lastSec = sec; _timer.text = "Sisa waktu  " + UiKit.Mmss(tl); }
            bool low = _lm.TimeLeftFraction < 0.25f;
            _timer.color = low ? Color.Lerp(UiTheme.Text, UiTheme.DangerText, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8f)) : UiTheme.Text; _timerIcon.color = _timer.color;
            string bag = "Beban " + _p.Bag.Weight + "/" + _p.Bag.Capacity; if (bag != _lastBag) { _lastBag = bag; _bag.text = bag; }
            int saved = 0; foreach (var n in NpcController.All) if (n != null && n.Rescued) saved++;
            string npc = "Selamat " + saved + "/" + _lm.NpcViews.Count; if (npc != _lastNpc) { _lastNpc = npc; _npc.text = npc; }
            _phase.text = GameManager.Instance.State.Current == GameState.PostDisaster ? "PASCA-BENCANA: menuju titik kumpul" : "BENCANA: ambil keputusan tepat";
            _vig.color = new Color(0.8f, 0.05f, 0.05f, Mathf.Max(s.Panic01 * 0.45f, (1f - s.Hp / s.HpMax) * 0.4f) * (SettingsService.Data.screenFx ? 1f : 0.3f));
            bool pr = !string.IsNullOrEmpty(_p.CurrentPrompt) && !DecisionManager.Instance.Active; _promptRt.gameObject.SetActive(pr); if (pr) _prompt.text = _p.CurrentPrompt;
            if (_tipT > 0f) { _tipT -= Time.unscaledDeltaTime; if (_tipT <= 0f) UiTween.Fade(_tipGroup, 0f, 0.4f); }
            UpdateArrow();
        }

        private void UpdateArrow()
        {
            if (_cam == null) _cam = Camera.main;
            bool show = _cam != null && _lm.Diff.safeMarker && !_lm.PlayerSafe; _arrowRt.gameObject.SetActive(show); if (!show) return;
            Vector3 sp = _cam.WorldToScreenPoint(_lm.Ctx.SafePos + Vector3.up * 2f); Vector2 c = new Vector2(Screen.width, Screen.height) * 0.5f;
            Vector2 d = (Vector2)sp - c; if (sp.z < 0) d = -d;
            Vector2 half = c - new Vector2(66, 66);
            float k = Mathf.Max(Mathf.Abs(d.x) / half.x, Mathf.Abs(d.y) / half.y);
            Vector2 pos = k > 1f ? d / k : d;
            float scale = ((RectTransform)_arrowRt.parent).rect.width / Screen.width;
            _arrowRt.anchoredPosition = pos * scale; _arrowRt.localScale = Vector3.one * (k > 1f ? 1f : 0.75f + 0.1f * Mathf.Sin(Time.unscaledTime * 4f));
        }
    }
}
