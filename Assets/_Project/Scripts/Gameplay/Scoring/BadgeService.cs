using System.Collections.Generic;
using SiagaBencana.Core;
using SiagaBencana.Data;

namespace SiagaBencana.Gameplay
{
    /// <summary>Evaluasi badge (GDD 5.4) berdasarkan aturan di config.json (badgeRules).</summary>
    public static class BadgeService
    {
        public static List<BadgeModel> Evaluate(DatabaseManager db, GameConfig cfg, bool perfectBag, float peakPanic, string result)
        {
            var earned = new List<BadgeModel>();
            foreach (var rule in cfg.badgeRules)
            {
                if (db.Badges.Has(rule.badgeId)) continue;
                bool ok = false;
                switch (rule.type)
                {
                    case "chapter_complete":
                    {
                        var lv = db.Contents.Levels().FindAll(l => l.chapter_no == rule.arg);
                        ok = lv.Count > 0 && lv.TrueForAll(l => db.Progress.BestStars(l.level_id) >= 1); break;
                    }
                    case "perfect_bag": ok = perfectBag && result == "selamat"; break;
                    case "calm_under_pressure": ok = result == "selamat" && peakPanic < rule.arg; break;
                    case "all_three_stars":
                    {
                        var lv = db.Contents.Levels().FindAll(l => l.chapter_no <= 2);
                        ok = lv.Count > 0 && lv.TrueForAll(l => db.Progress.BestStars(l.level_id) >= 3); break;
                    }
                    case "rescue_all_levels":
                    {
                        var done = new HashSet<int>();
                        foreach (var s in db.Sessions.ForPlayer())
                            if (s.result == "selamat" && s.npcs_saved >= db.Contents.NpcsForLevel(s.level_id).Count && db.Contents.NpcsForLevel(s.level_id).Count > 0) done.Add(s.level_id);
                        ok = done.Count >= rule.arg; break;
                    }
                }
                if (ok && db.Badges.Award(rule.badgeId)) earned.Add(db.Contents.Badges().Find(b => b.badge_id == rule.badgeId));
            }
            return earned;
        }
    }
}
