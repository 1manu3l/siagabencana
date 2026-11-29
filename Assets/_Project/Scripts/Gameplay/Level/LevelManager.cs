using System;
using System.Collections.Generic;
using SiagaBencana.Core;
using SiagaBencana.Data;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    public class LevelResultData
    {
        public LevelModel Level; public LevelExtraModel Extra; public string Result, Mode;
        public float Hp; public int NpcsSaved, NpcsTotal, TimeSec, Score, MaxScore, Stars; public ScoreBreakdown Breakdown;
        public List<DecisionRecord> Decisions = new List<DecisionRecord>();
        public List<ItemModel> Bag = new List<ItemModel>(); public List<ItemModel> MissingEssentials = new List<ItemModel>();
        public float PeakPanic; public bool PerfectBag;
        public List<BadgeModel> NewBadges = new List<BadgeModel>(); public List<EncyclopediaEntryModel> NewEntries = new List<EncyclopediaEntryModel>();
        public bool NextUnlocked; public int NextLevelId;
    }

    /// <summary>Orkestrator level: fase (Persiapan, Bencana, Pasca), timer, zona, kondisi menang/kalah, skor, dan penyimpanan hasil.</summary>
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }
        public LevelModel Level; public LevelExtraModel Extra; public GameConfig Cfg; public DifficultyCfg Diff; public string Mode;
        public PlayerController Player; public DisasterBase Disaster; public LevelContext Ctx; public DecisionManager Decisions;
        public List<LevelNpcView> NpcViews; public List<LevelItemView> Pool; public int DecisionCount;
        public float Elapsed, TimeLimit, TimePenalty; public bool Finished, PlayerSafe; public LevelResultData Result;
        public float TimeLeft => Mathf.Max(0f, TimeLimit - Elapsed - TimePenalty);
        public float TimeLeftFraction => TimeLimit > 0f ? TimeLeft / TimeLimit : 1f;
        public bool InPlay => !Finished && (GameManager.Instance.State.Current == GameState.Disaster || GameManager.Instance.State.Current == GameState.PostDisaster);
        public int UtilityOff { get; private set; } public MinimapCamera Minimap;
        private float _safeTimer; private DateTime _startedAt;

        private void Awake() { Instance = this; }
        private void OnDestroy() { EventBus.Unsubscribe<UtilityTurnedOff>(OnUtility); if (Instance == this) Instance = null; Time.timeScale = 1f; Time.fixedDeltaTime = 0.02f; }

        public void Setup()
        {
            TimeLimit = Level.time_limit_sec * Diff.timeMult;
            EventBus.Subscribe<UtilityTurnedOff>(OnUtility);
            GameManager.Instance.SetState(GameState.Preparation);
            AudioManager.Instance.SetMusicPhase(MusicPhase.Preparation);
        }
        private void OnUtility(UtilityTurnedOff e) { UtilityOff++; }

        public void AddTimePenalty(float sec) { TimePenalty += sec; }

        public void BeginDisaster()
        {
            _startedAt = DateTime.UtcNow; if (Minimap != null) Minimap.SetActive(false);
            Player.Bag.Snapshot(); Player.ApplyBagEffects();
            Player.Active = true;
            GameManager.Instance.SetState(GameState.Disaster);
            AudioManager.Instance.SetMusicPhase(MusicPhase.Disaster);
            EventBus.Publish(new DisasterEventRaised { Name = "level_start" });
            Disaster.Begin();
        }

        public void EnterPostDisaster() { if (GameManager.Instance.State.Current == GameState.Disaster) GameManager.Instance.SetState(GameState.PostDisaster); }

        private void Update()
        {
            if (!InPlay) return;
            Elapsed += Time.deltaTime;
            var pos = Player.transform.position;
            foreach (var z in ZoneTrigger.All)
            {
                if (z.Fired || !z.Contains(pos)) continue;
                z.Fired = true;
                if (z.IsSafe) PlayerSafe = true; else EventBus.Publish(new ZoneEntered { Name = z.ZoneName });
            }
            if (PlayerSafe)
            {
                _safeTimer += Time.deltaTime;
                bool all = true; foreach (var n in NpcController.All) if (n != null && !n.Rescued) { all = false; break; }
                if (all || _safeTimer >= Cfg.npc.rescueGraceSec) Finish("selamat");
                return;
            }
            if (Player.Stats.IsDead) Finish("gagal");
            else if (TimeLeft <= 0f) Finish("waktu_habis");
        }

        public void Finish(string result)
        {
            if (Finished) return; Finished = true;
            if (Decisions != null && Decisions.Active) { Time.timeScale = 1f; }
            if (Disaster != null) Disaster.enabled = false;
            Player.Active = false;
            var db = DatabaseManager.Instance; var r = new LevelResultData { Level = Level, Extra = Extra, Result = result, Mode = Mode };
            r.Hp = Player.Stats.Hp; r.NpcsTotal = NpcViews.Count; r.PeakPanic = Player.Stats.PeakPanic;
            int npcPts = 0, saved = 0; foreach (var n in NpcController.All) if (n != null && n.Rescued) { saved++; npcPts += n.Model.rescue_points; }
            r.NpcsSaved = saved; r.TimeSec = Mathf.RoundToInt(Elapsed);
            int correct = 0, wrong = 0, optSum = 0;
            foreach (var d in Decisions.Records) { r.Decisions.Add(d); if (d.IsCorrect) correct++; else wrong++; optSum += d.Chosen.score_effect; }
            r.Bag.AddRange(Player.Bag.CarriedAtStart); r.MissingEssentials = Player.Bag.MissingEssentials(Pool); r.PerfectBag = Player.Bag.IsPerfect(Pool);
            var input = new ScoreInput { Hp = r.Hp, NpcPoints = npcPts, Correct = correct, Wrong = wrong, BagScore = Player.Bag.Score(), UtilityOff = UtilityOff, OptionScoreSum = optSum, TimeLeftFraction = result == "selamat" ? TimeLeftFraction : 0f };
            r.Breakdown = ScoreCalculator.Calculate(input, Cfg.scoring); r.Score = Mathf.Max(0, r.Breakdown.Total);
            r.MaxScore = ScoreCalculator.MaxScore(Cfg, NpcViews, DecisionCount, Pool, Ctx.UtilityCount);
            r.Stars = StarRating.Stars(result, r.Score, r.MaxScore, Cfg.scoring);

            // simpan ke database (session, keputusan, tas, progres)
            var session = new PlaySessionModel { level_id = Level.level_id, mode = Mode, started_at = _startedAt.ToString("o"), ended_at = DateTime.UtcNow.ToString("o"), final_hp = Mathf.RoundToInt(r.Hp), npcs_saved = saved, final_score = r.Score, stars_earned = r.Stars, result = result, peak_panic = r.PeakPanic };
            var sd = new List<SessionDecisionModel>(); foreach (var d in r.Decisions) sd.Add(new SessionDecisionModel { option_id = d.Chosen.option_id, answered_at_sec = d.AnsweredAtSec });
            var ids = new List<int>(); foreach (var i in r.Bag) ids.Add(i.item_id);
            db.Sessions.Save(session, sd, ids);
            db.Progress.Record(Level.level_id, r.Stars, r.TimeSec, result == "selamat");
            r.NewEntries = result == "selamat" && r.Stars >= 1 ? db.Encyclopedia.UnlockForProgress(Level.disaster_id) : new List<EncyclopediaEntryModel>();
            r.NewBadges = BadgeService.Evaluate(db, Cfg, r.PerfectBag, r.PeakPanic, result);
            var next = db.Contents.Levels().Find(l => l.level_no == Level.level_no + 1);
            if (next != null) { r.NextLevelId = next.level_id; r.NextUnlocked = db.Progress.IsLevelUnlocked(next); }
            db.Flush();

            Result = r;
            Time.timeScale = 1f;
            GameManager.Instance.SetState(GameState.Debrief);
            AudioManager.Instance.SetMusicPhase(MusicPhase.Debrief);
            AudioManager.Instance.Play(r.Stars > 0 ? Sfx.Success : Sfx.Fail);
            EventBus.Publish(new LevelFinished { Result = result });
        }
    }
}
