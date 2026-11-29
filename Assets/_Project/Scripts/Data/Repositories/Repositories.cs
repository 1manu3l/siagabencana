using System;
using System.Collections.Generic;

namespace SiagaBencana.Data
{
    public class DecisionBundle { public DecisionPointModel Point; public List<DecisionOptionModel> Options = new List<DecisionOptionModel>(); public DecisionOptionModel Default; }
    public class LevelItemView { public ItemModel Item; public bool Recommended; }
    public class LevelNpcView { public LevelNpcModel Placement; public NpcModel Npc; }

    public class ContentRepository
    {
        private readonly DatabaseManager _db;
        public ContentRepository(DatabaseManager db) { _db = db; }
        private ContentStore C => _db.Content;

        public List<LevelModel> Levels() { var l = new List<LevelModel>(C.Levels); l.Sort((a, b) => a.level_no.CompareTo(b.level_no)); return l; }
        public LevelModel Level(int id) => C.Levels.Find(x => x.level_id == id);
        public LevelExtraModel Extra(int levelId) => C.Extras.Find(x => x.level_id == levelId) ?? new LevelExtraModel { level_id = levelId, title = "Level " + levelId, aftershock_at_sec = new float[0] };
        public ItemModel Item(int id) => C.Items.Find(x => x.item_id == id);
        public NpcModel Npc(int id) => C.Npcs.Find(x => x.npc_id == id);
        public DisasterModel Disaster(int id) => C.Disasters.Find(x => x.disaster_id == id);
        public List<BadgeModel> Badges() => C.Badges;
        public List<EncyclopediaEntryModel> Entries() => C.Entries;

        public List<LevelItemView> ItemsForLevel(int levelId)
        {
            var res = new List<LevelItemView>();
            foreach (var li in C.LevelItems) if (li.level_id == levelId) { var it = Item(li.item_id); if (it != null) res.Add(new LevelItemView { Item = it, Recommended = li.is_recommended == 1 }); }
            return res;
        }

        public List<LevelNpcView> NpcsForLevel(int levelId)
        {
            var res = new List<LevelNpcView>();
            foreach (var ln in C.LevelNpcs) if (ln.level_id == levelId) { var n = Npc(ln.npc_id); if (n != null) res.Add(new LevelNpcView { Placement = ln, Npc = n }); }
            return res;
        }

        public List<DecisionBundle> DecisionsForLevel(int levelId, string defaultText)
        {
            var res = new List<DecisionBundle>();
            foreach (var dp in C.DecisionPoints)
            {
                if (dp.level_id != levelId) continue;
                var b = new DecisionBundle { Point = dp };
                foreach (var op in C.DecisionOptions) if (op.decision_id == dp.decision_id) { if (op.option_text == defaultText) b.Default = op; else b.Options.Add(op); }
                res.Add(b);
            }
            return res;
        }

        public DecisionOptionModel Option(int id) => C.DecisionOptions.Find(x => x.option_id == id);
        public DecisionPointModel Decision(int id) => C.DecisionPoints.Find(x => x.decision_id == id);
        public List<TipModel> TipsFor(int levelId) => C.Tips.FindAll(t => t.level_id == levelId);
    }

    public class PlayerRepository
    {
        private readonly DatabaseManager _db;
        public PlayerModel Local { get; private set; }
        public PlayerRepository(DatabaseManager db) { _db = db; }

        public PlayerModel GetOrCreateLocalPlayer()
        {
            if (_db.Save.players.Count == 0)
            {
                _db.Save.players.Add(new PlayerModel { player_id = 1, username = "Pemain", password_hash = null, created_at = DateTime.UtcNow.ToString("o"), total_stars = 0 });
                _db.Flush();
            }
            Local = _db.Save.players[0];
            return Local;
        }

        public void RecomputeTotalStars()
        {
            int sum = 0;
            foreach (var p in _db.Save.player_progress) if (p.player_id == Local.player_id) sum += p.best_stars;
            Local.total_stars = sum;
        }
    }

    public class ProgressRepository
    {
        private readonly DatabaseManager _db;
        public ProgressRepository(DatabaseManager db) { _db = db; }

        public ProgressModel Get(int levelId) => _db.Save.player_progress.Find(p => p.player_id == _db.Players.Local.player_id && p.level_id == levelId);
        public int BestStars(int levelId) => Get(levelId)?.best_stars ?? 0;

        public void Record(int levelId, int stars, int timeSec, bool completed)
        {
            var p = Get(levelId);
            if (p == null)
            {
                p = new ProgressModel { progress_id = _db.Save.next_progress_id++, player_id = _db.Players.Local.player_id, level_id = levelId, best_stars = 0, best_time_sec = 0, attempts = 0, is_completed = 0 };
                _db.Save.player_progress.Add(p);
            }
            p.attempts++;
            if (stars > p.best_stars) p.best_stars = stars;
            if (completed && (p.best_time_sec == 0 || timeSec < p.best_time_sec)) p.best_time_sec = timeSec;
            if (completed) p.is_completed = 1;
            _db.Players.RecomputeTotalStars();
        }

        public int TotalStars() { _db.Players.RecomputeTotalStars(); return _db.Players.Local.total_stars; }

        /// <summary>Aturan unlock GDD 5.2: level sebelumnya >= 1 bintang dan total bintang memenuhi syarat chapter.</summary>
        public bool IsLevelUnlocked(LevelModel level)
        {
            if (TotalStars() < level.unlock_requirement) return false;
            if (level.level_no <= 1) return true;
            var prev = _db.Contents.Levels().Find(l => l.level_no == level.level_no - 1);
            return prev == null || BestStars(prev.level_id) >= 1;
        }

        public bool RealisticUnlocked()
        {
            foreach (var l in _db.Contents.Levels()) if (BestStars(l.level_id) < 1) return false;
            return true;
        }
    }

    public class SessionRepository
    {
        private readonly DatabaseManager _db;
        public SessionRepository(DatabaseManager db) { _db = db; }

        public int Save(PlaySessionModel s, List<SessionDecisionModel> decisions, List<int> itemIds)
        {
            s.session_id = _db.Save.next_session_id++;
            s.player_id = _db.Players.Local.player_id;
            _db.Save.play_sessions.Add(s);
            foreach (var d in decisions) { d.session_decision_id = _db.Save.next_session_decision_id++; d.session_id = s.session_id; _db.Save.session_decisions.Add(d); }
            foreach (var id in itemIds) _db.Save.session_items.Add(new SessionItemModel { session_id = s.session_id, item_id = id });
            return s.session_id;
        }

        public List<PlaySessionModel> ForPlayer() => _db.Save.play_sessions.FindAll(x => x.player_id == _db.Players.Local.player_id);
        public List<int> ItemsOf(int sessionId) { var r = new List<int>(); foreach (var i in _db.Save.session_items) if (i.session_id == sessionId) r.Add(i.item_id); return r; }
    }

    public class BadgeRepository
    {
        private readonly DatabaseManager _db;
        public BadgeRepository(DatabaseManager db) { _db = db; }
        public bool Has(int badgeId) => _db.Save.player_badges.Exists(b => b.player_id == _db.Players.Local.player_id && b.badge_id == badgeId);
        public bool Award(int badgeId)
        {
            if (Has(badgeId)) return false;
            _db.Save.player_badges.Add(new PlayerBadgeModel { player_id = _db.Players.Local.player_id, badge_id = badgeId, earned_at = DateTime.UtcNow.ToString("o") });
            return true;
        }
    }

    public class EncyclopediaRepository
    {
        private readonly DatabaseManager _db;
        public EncyclopediaRepository(DatabaseManager db) { _db = db; }
        public bool IsUnlocked(int entryId) => _db.Save.player_entries.Exists(e => e.player_id == _db.Players.Local.player_id && e.entry_id == entryId);
        public bool Unlock(int entryId)
        {
            if (IsUnlocked(entryId)) return false;
            _db.Save.player_entries.Add(new PlayerEntryModel { player_id = _db.Players.Local.player_id, entry_id = entryId, unlocked_at = DateTime.UtcNow.ToString("o") });
            return true;
        }

        /// <summary>Aturan unlock (GDD_CELAH #16): k level selesai pada suatu bencana membuka k entri pertamanya; seluruh chapter selesai membuka semuanya.</summary>
        public List<EncyclopediaEntryModel> UnlockForProgress(int disasterId)
        {
            var opened = new List<EncyclopediaEntryModel>();
            int total = 0, done = 0;
            foreach (var l in _db.Contents.Levels()) if (l.disaster_id == disasterId && IsMvp(l)) { total++; if (_db.Progress.BestStars(l.level_id) >= 1) done++; }
            var entries = _db.Content.Entries.FindAll(e => e.disaster_id == disasterId);
            entries.Sort((a, b) => a.entry_id.CompareTo(b.entry_id));
            int k = (total > 0 && done >= total) ? entries.Count : done;
            for (int i = 0; i < entries.Count && i < k; i++) if (Unlock(entries[i].entry_id)) opened.Add(entries[i]);
            return opened;
        }
        private static bool IsMvp(LevelModel l) => l.chapter_no <= 2;
    }
}
