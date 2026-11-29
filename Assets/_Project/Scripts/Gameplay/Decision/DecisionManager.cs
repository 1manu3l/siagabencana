using System.Collections.Generic;
using SiagaBencana.Core;
using SiagaBencana.Data;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    public class DecisionRecord
    {
        public DecisionPointModel Point; public DecisionOptionModel Chosen; public DecisionOptionModel Correct; public bool WasDefault; public int AnsweredAtSec;
        public bool IsCorrect => Chosen != null && Chosen.is_correct == 1;
    }

    /// <summary>Decision point: dipicu waktu/lokasi/kejadian, memperlambat waktu (30%) selama 8 detik, opsi default bila tidak memilih (GDD 4.5).</summary>
    public class DecisionManager : MonoBehaviour
    {
        public static DecisionManager Instance { get; private set; }
        public DecisionBundle Current { get; private set; }
        public float Remaining { get; private set; }
        public readonly List<DecisionRecord> Records = new List<DecisionRecord>();
        private readonly Queue<DecisionBundle> _queue = new Queue<DecisionBundle>();
        private readonly HashSet<int> _fired = new HashSet<int>();
        private List<DecisionBundle> _all; private GameConfig _cfg; private DifficultyCfg _diff; private LevelManager _lm; private PlayerController _player;
        public bool Active => Current != null;

        public void Init(LevelManager lm, List<DecisionBundle> bundles, GameConfig cfg, DifficultyCfg diff, PlayerController player)
        { Instance = this; _lm = lm; _all = bundles; _cfg = cfg; _diff = diff; _player = player; EventBus.Subscribe<DisasterEventRaised>(OnEvent); EventBus.Subscribe<ZoneEntered>(OnZone); }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<DisasterEventRaised>(OnEvent); EventBus.Unsubscribe<ZoneEntered>(OnZone);
            if (Current != null) Time.timeScale = 1f;
            if (Instance == this) Instance = null;
        }

        private void Enqueue(string type, string value)
        {
            foreach (var b in _all) if (b.Point.trigger_type == type && b.Point.trigger_value == value && _fired.Add(b.Point.decision_id)) _queue.Enqueue(b);
        }
        private void OnEvent(DisasterEventRaised e) { Enqueue("kejadian", e.Name); }
        private void OnZone(ZoneEntered e) { Enqueue("lokasi", e.Name); }

        private void Update()
        {
            if (_lm == null || _lm.Finished) return;
            if (!_lm.InPlay) return;
            foreach (var b in _all) if (b.Point.trigger_type == "waktu" && float.TryParse(b.Point.trigger_value, out var sec) && _lm.Elapsed >= sec && _fired.Add(b.Point.decision_id)) _queue.Enqueue(b);

            if (Current == null)
            {
                if (_queue.Count > 0) Present(_queue.Dequeue());
                return;
            }
            Remaining -= Time.unscaledDeltaTime;
            int c = InputReader.ChoiceDown();
            if (c > 0 && c <= Current.Options.Count) { Answer(c - 1); return; }
            if (Remaining <= 0f) AnswerDefault();
        }

        private void Present(DecisionBundle b)
        {
            Current = b; Remaining = _cfg.decision.durationSec;
            Time.timeScale = _cfg.decision.slowScale; Time.fixedDeltaTime = 0.02f * _cfg.decision.slowScale;
            if (CameraRig.Instance != null) CameraRig.Instance.SetDecisionZoom(true);
            if (PostFxController.Instance != null) PostFxController.Instance.SetDecision(true);
            AudioManager.Instance.Play(Sfx.Decision);
            EventBus.Publish(new DecisionPresented { DecisionId = b.Point.decision_id });
        }

        public void AnswerDefault() { Resolve(Current.Default, true); }
        public void Answer(int index) { if (Current == null || index < 0 || index >= Current.Options.Count) return; Resolve(Current.Options[index], false); }

        private void Resolve(DecisionOptionModel opt, bool isDefault)
        {
            var b = Current; if (b == null || opt == null) return;
            Current = null;
            Time.timeScale = 1f; Time.fixedDeltaTime = 0.02f;
            if (CameraRig.Instance != null) CameraRig.Instance.SetDecisionZoom(false);
            if (PostFxController.Instance != null) PostFxController.Instance.SetDecision(false);

            if (opt.hp_effect < 0) _player.Stats.Damage(-opt.hp_effect * _diff.damageMult, "keputusan"); else if (opt.hp_effect > 0) _player.Stats.Heal(opt.hp_effect);
            if (opt.time_effect < 0) _lm.AddTimePenalty(-opt.time_effect); else if (opt.time_effect > 0) _lm.AddTimePenalty(-opt.time_effect);
            if (opt.is_correct == 1) _player.Stats.ReducePanic(_cfg.panic.correctDecisionRelief); else _player.Stats.AddPanic(_cfg.panic.wrongDecisionBurst);

            var rec = new DecisionRecord { Point = b.Point, Chosen = opt, WasDefault = isDefault, AnsweredAtSec = Mathf.RoundToInt(_lm.Elapsed) };
            foreach (var o in b.Options) if (o.is_correct == 1) rec.Correct = o;
            Records.Add(rec);

            if (opt.is_correct == 1)
                foreach (var a in _cfg.assistedRescues)
                    if (a.decisionId == b.Point.decision_id) foreach (var n in NpcController.All) if (n != null && n.Model.npc_id == a.npcTypeId) n.ForceSafe();

            AudioManager.Instance.Play(opt.is_correct == 1 ? Sfx.Success : Sfx.Fail, 0.5f);
            EventBus.Publish(new DecisionAnswered { DecisionId = b.Point.decision_id, OptionId = opt.option_id, Correct = opt.is_correct == 1 });
            EventBus.Publish(new TipRequested { Text = opt.feedback_text, Duration = 6f });
        }
    }
}
