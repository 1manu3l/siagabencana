using System.Collections.Generic;
using SiagaBencana.Core;
using SiagaBencana.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace SiagaBencana.Gameplay
{
    /// <summary>Merakit seluruh level pada runtime: lingkungan, geometri, NavMesh, pemain, NPC, bencana, keputusan, kamera, post-FX.</summary>
    public static class LevelSetup
    {
        public static LevelManager Run(int levelId, string mode)
        {
            var gm = GameManager.Instance; var db = DatabaseManager.Instance; var cfg = gm.Config; var diff = cfg.GetDifficulty(mode);
            AudioManager.Instance.name = "AudioManager";
            DisasterState.Reset(); InteractableRegistry.Clear();
            var level = db.Contents.Level(levelId); var extra = db.Contents.Extra(levelId);

            var root = new GameObject("Level_" + levelId);
            var faderGo = new GameObject("WallFader"); var fader = faderGo.AddComponent<WallFader>();
            var b = new LevelBuilder(root.transform, fader) { ItemLookup = id => db.Contents.Item(id) };
            LevelLayouts.Build(levelId, b); var ctx = b.C; ctx.Night = extra.night == 1; ctx.Rain = extra.rain == 1;

            SetupEnvironment(ctx, level.disaster_id);
            Physics.SyncTransforms();
            LevelBuilder.BakeNavMesh(ctx.Bounds);

            // pemain
            var pgo = new GameObject("Player"); pgo.transform.position = ctx.PlayerStart; pgo.AddComponent<CharacterController>();
            var stats = pgo.AddComponent<PlayerStats>(); stats.Init(cfg, diff);
            var bag = new BagInventory(cfg); var pc = pgo.AddComponent<PlayerController>(); pc.Init(cfg, stats, bag);

            var style = ctx.Night ? GradeStyle.Malam : (level.disaster_id == 1 ? GradeStyle.Gempa : GradeStyle.Banjir);
            var cam = CameraRig.Create(cfg.camera, pgo.transform, ctx.SkyColor);
            fader.Player = pgo.transform; fader.Cam = cam.Cam;
            PostFxController.Create(style);
            new GameObject("VfxHub").AddComponent<VfxHub>();
            var mini = MinimapCamera.Create(ctx.Bounds);

            // NPC
            var views = db.Contents.NpcsForLevel(levelId); int variant = 0;
            foreach (var v in views)
            {
                Vector3 pos = ResolveSpawn(v.Placement.spawn_position, ctx);
                var ngo = new GameObject("NPC_" + v.Npc.type); var npc = ngo.AddComponent<NpcController>();
                npc.Init(v.Npc, cfg, diff, pc, pos, variant++);
                npc.SafePos = ctx.SafePos; npc.SafeArea = ctx.SafeArea;
                npc.ScriptedInjury = v.Placement.spawn_position.Contains("cedera");
                if (ctx.HasCrowd && v.Npc.type == "dewasa") { npc.HasCrowdTarget = true; npc.CrowdTarget = ctx.CrowdTarget; }
            }

            // bencana
            var lmGo = new GameObject("LevelManager"); var lm = lmGo.AddComponent<LevelManager>();
            DisasterBase disaster = level.disaster_id == 1 ? (DisasterBase)lmGo.AddComponent<EarthquakeController>() : lmGo.AddComponent<FloodController>();
            disaster.Init(ctx, cfg, diff, extra, pc);

            // keputusan
            var dm = lmGo.AddComponent<DecisionManager>(); var bundles = db.Contents.DecisionsForLevel(levelId, cfg.decision.defaultOptionText);
            dm.Init(lm, bundles, cfg, diff, pc); lmGo.AddComponent<TipDirector>().Init(levelId, db);

            lm.Level = level; lm.Extra = extra; lm.Cfg = cfg; lm.Diff = diff; lm.Mode = mode; lm.Player = pc; lm.Disaster = disaster; lm.Ctx = ctx; lm.Decisions = dm;
            lm.NpcViews = views; lm.Pool = db.Contents.ItemsForLevel(levelId); lm.DecisionCount = bundles.Count;
            lm.Minimap = mini;
            lm.Setup();
            if (diff.guideArrow) GuidePath.Create(pgo.transform, ctx.SafePos);
            return lm;
        }

        private static Vector3 ResolveSpawn(string s, LevelContext ctx)
        {
            if (string.IsNullOrEmpty(s)) return ctx.PlayerStart;
            if (s[0] == '@') { return ctx.Anchors.TryGetValue(s.Substring(1), out var p) ? p : ctx.PlayerStart + Vector3.right * 2f; }
            var parts = s.Split(',');
            if (parts.Length == 3 && float.TryParse(parts[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var x)
                && float.TryParse(parts[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var y)
                && float.TryParse(parts[2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var z)) return new Vector3(x, y, z);
            return ctx.PlayerStart;
        }

        private static void SetupEnvironment(LevelContext ctx, int disasterId)
        {
            var sunGo = new GameObject("Sun"); var sun = sunGo.AddComponent<Light>(); sun.type = LightType.Directional; sun.shadows = LightShadows.Soft; sun.shadowStrength = 0.85f;
            sunGo.transform.rotation = Quaternion.Euler(ctx.Night ? 62f : 52f, ctx.Night ? 20f : -32f, 0f);
            sun.color = ctx.SunColor; sun.intensity = ctx.Night ? 0.35f : (ctx.Rain ? 0.85f : 1.25f);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            if (ctx.Night) { RenderSettings.ambientSkyColor = new Color(0.1f, 0.13f, 0.24f); RenderSettings.ambientEquatorColor = new Color(0.07f, 0.09f, 0.16f); RenderSettings.ambientGroundColor = new Color(0.03f, 0.04f, 0.07f); }
            else if (ctx.Rain) { RenderSettings.ambientSkyColor = new Color(0.52f, 0.6f, 0.68f); RenderSettings.ambientEquatorColor = new Color(0.42f, 0.47f, 0.52f); RenderSettings.ambientGroundColor = new Color(0.25f, 0.27f, 0.28f); }
            else { RenderSettings.ambientSkyColor = new Color(0.62f, 0.74f, 0.9f); RenderSettings.ambientEquatorColor = new Color(0.62f, 0.58f, 0.52f); RenderSettings.ambientGroundColor = new Color(0.34f, 0.3f, 0.26f); }
            RenderSettings.skybox = null;
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogColor = ctx.SkyColor;
            RenderSettings.fogDensity = ctx.Night ? 0.028f : (ctx.Rain ? 0.012f : 0.0055f);
        }
    }
}
