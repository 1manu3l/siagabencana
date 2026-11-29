using System.Collections.Generic;
using SiagaBencana.Core;
using SiagaBencana.Data;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    public struct ScoreInput
    {
        public float Hp; public int NpcPoints, Correct, Wrong, BagScore, UtilityOff, OptionScoreSum; public float TimeLeftFraction;
    }
    public struct ScoreBreakdown { public int Hp, Npc, Correct, Wrong, TimeBonus, Bag, Utility, Option, Total; }

    /// <summary>Rumus skor GDD 4.9: (HP x 2) + (NPC x poin) + (benar x 50) - (salah x 30) + bonus waktu + skor tas (+ bonus utilitas dan score_effect opsi).</summary>
    public static class ScoreCalculator
    {
        public static ScoreBreakdown Calculate(ScoreInput i, ScoringCfg c)
        {
            var b = new ScoreBreakdown();
            b.Hp = Mathf.RoundToInt(i.Hp * c.hpMultiplier); b.Npc = i.NpcPoints;
            b.Correct = Mathf.RoundToInt(i.Correct * c.correctPoints); b.Wrong = -Mathf.RoundToInt(i.Wrong * c.wrongPenalty);
            b.TimeBonus = Mathf.RoundToInt(c.timeBonusMax * Mathf.Clamp01(i.TimeLeftFraction / Mathf.Max(0.01f, c.timeBonusFullFraction)));
            b.Bag = i.BagScore; b.Utility = Mathf.RoundToInt(i.UtilityOff * c.utilityBonus); b.Option = i.OptionScoreSum;
            b.Total = b.Hp + b.Npc + b.Correct + b.Wrong + b.TimeBonus + b.Bag + b.Utility + b.Option;
            return b;
        }

        public static int MaxScore(GameConfig cfg, List<LevelNpcView> npcs, int decisionCount, List<LevelItemView> pool, int utilityCount)
        {
            int npcPts = 0; foreach (var n in npcs) npcPts += n.Npc.rescue_points;
            float m = cfg.player.hpMax * cfg.scoring.hpMultiplier + npcPts + decisionCount * cfg.scoring.correctPoints + cfg.scoring.timeBonusMax
                + BagInventory.MaxBagScore(pool, cfg.player.bagCapacity) + utilityCount * cfg.scoring.utilityBonus;
            return Mathf.RoundToInt(m);
        }
    }

    public static class StarRating
    {
        public static int Stars(string result, int score, int max, ScoringCfg c)
        {
            if (result != "selamat" || max <= 0) return 0;
            float r = (float)score / max;
            if (r >= c.star3) return 3; if (r >= c.star2) return 2; if (r >= c.star1) return 1; return 0;
        }
    }
}
