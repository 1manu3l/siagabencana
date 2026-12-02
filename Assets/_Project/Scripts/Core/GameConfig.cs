using System;
using System.IO;
using UnityEngine;

namespace SiagaBencana.Core
{
    // Seluruh angka gameplay dibaca dari StreamingAssets/Seed/config.json (nilai default di bawah = skema).
    [Serializable] public class PlayerCfg
    {
        public float walkSpeed = 3.4f, runSpeed = 5.6f, crouchSpeed = 1.3f, turnSpeed = 14f, hpMax = 100f;
        public float staminaMax = 100f, staminaDrain = 18f, staminaRegen = 14f, exhaustThreshold = 8f, exhaustSpeedMult = 0.55f;
        public float panicJitterDeg = 22f, interactRange = 2.2f, interactDelayMax = 0.6f;
        public int bagCapacity = 10; public float standHeight = 1.8f, crouchHeight = 0.5f, bagSlowPerWeight = 0.04f, coverRadius = 1.4f;
    }
    [Serializable] public class PanicCfg
    {
        public float shakeGain = 7f, lowTimeGain = 2f, lowTimeFraction = 0.25f, floodKneeGain = 2f, npcInjuredBurst = 8f, wrongDecisionBurst = 15f, correctDecisionRelief = 10f;
        public float crouchDecay = 14f, idleDecay = 3f, calmNpcRelief = 8f, heartbeatThreshold = 60f;
    }
    [Serializable] public class DecisionCfg { public float slowScale = 0.3f, durationSec = 8f; public string defaultOptionText = "(Tidak bertindak)"; }
    [Serializable] public class ScoringCfg
    {
        public float hpMultiplier = 2f, correctPoints = 50f, wrongPenalty = 30f, timeBonusMax = 60f, timeBonusFullFraction = 0.5f, utilityBonus = 15f;
        public float star1 = 0.5f, star2 = 0.75f, star3 = 0.9f;
    }
    [Serializable] public class DifficultyCfg { public string id = "normal"; public float timeMult = 1f, damageMult = 1f, panicMult = 1f, aftershockMult = 1f; public bool guideArrow; public bool safeMarker = true; }
    [Serializable] public class QuakeCfg
    {
        public float[] tierThresholds = { 0.25f, 0.55f, 0.8f };
        public float peakIntensity = 1f, fallDamage = 14f, glassDamage = 10f, fallRadius = 1.6f, glassRadius = 1.5f, aftershockDuration = 4f, aftershockPeak = 0.5f, standStumbleMult = 0.6f;
        public float standDamageMult = 1f, crouchDamageMult = 0.5f, coverDamageMult = 0f, npcInjuryChance = 0.6f;
    }
    [Serializable] public class FloodCfg
    {
        public float ankleDepth = 0.15f, kneeDepth = 0.5f, waistDepth = 1.0f;
        public float ankleMult = 0.9f, kneeMult = 0.6f, waistMult = 0.35f;
        public float currentPush = 2.6f, currentDamagePerSec = 6f, electricDamagePerSec = 14f, deepDamagePerSec = 3f, stages = 5f, baseWaterY = -0.3f;
    }
    [Serializable] public class NpcCfg
    {
        public float baseSpeed = 3.0f, panicSpeedMult = 1.45f, followDistance = 1.3f, rescueGraceSec = 8f, calmAmount = 40f, panicInitialMin = 60f, panicInitialMax = 90f, panicIdleThreshold = 45f, selfEvacPanicThreshold = 30f, injuredFollowMult = 0.7f;
    }
    [Serializable] public class ItemEffectCfg { public int itemId; public string type; public float value; }
    [Serializable] public class BadgeRuleCfg { public int badgeId; public string type; public int arg; }
    [Serializable] public class AssistedRescueCfg { public int decisionId; public int npcTypeId; }
    [Serializable] public class CameraCfg { public float pitch = 58f, distance = 15f, fov = 36f, follow = 6f, decisionFov = 30f, shakeScale = 0.35f; }

    [Serializable]
    public class GameConfig
    {
        public PlayerCfg player = new PlayerCfg();
        public PanicCfg panic = new PanicCfg();
        public DecisionCfg decision = new DecisionCfg();
        public ScoringCfg scoring = new ScoringCfg();
        public DifficultyCfg[] difficulty = { new DifficultyCfg { id = "mudah", timeMult = 1.25f, damageMult = 0.6f, panicMult = 0.7f, aftershockMult = 0.7f, guideArrow = true }, new DifficultyCfg(), new DifficultyCfg { id = "realistis", timeMult = 0.85f, damageMult = 1.5f, panicMult = 1.4f, aftershockMult = 1.4f, safeMarker = false } };
        public QuakeCfg quake = new QuakeCfg();
        public FloodCfg flood = new FloodCfg();
        public NpcCfg npc = new NpcCfg();
        public ItemEffectCfg[] itemEffects = new ItemEffectCfg[0];
        public BadgeRuleCfg[] badgeRules = new BadgeRuleCfg[0];
        public AssistedRescueCfg[] assistedRescues = new AssistedRescueCfg[0];
        public CameraCfg camera = new CameraCfg();
        public int mvpLevelCount = 7, chapter2StarsRequired = 6;

        public DifficultyCfg GetDifficulty(string id)
        {
            for (int i = 0; i < difficulty.Length; i++) if (difficulty[i].id == id) return difficulty[i];
            return difficulty[Mathf.Min(1, difficulty.Length - 1)];
        }

        public static GameConfig Load()
        {
            var cfg = new GameConfig();
            try
            {
                var path = Path.Combine(Application.streamingAssetsPath, "Seed", "config.json");
                if (File.Exists(path)) JsonUtility.FromJsonOverwrite(File.ReadAllText(path), cfg);
                else Debug.LogWarning("[Siaga] config.json tidak ditemukan, memakai nilai default.");
            }
            catch (Exception e) { Debug.LogWarning("[Siaga] Gagal membaca config.json: " + e.Message); }
            return cfg;
        }
    }
}
