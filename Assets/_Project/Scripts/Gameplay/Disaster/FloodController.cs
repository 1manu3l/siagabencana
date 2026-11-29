using SiagaBencana.Core;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    /// <summary>Banjir: permukaan air naik bertahap (bidang + shader), zona kedalaman, arus kuat, bahaya listrik (GDD 4.8).</summary>
    public class FloodController : DisasterBase
    {
        private float _t; private bool _started, _peak; private Transform _water; private float _baseY, _peakY;

        public override void Begin()
        {
            Running = true; _baseY = Cfg.flood.baseWaterY; _peakY = _baseY + Extra.flood_peak_m;
            var go = new GameObject("WaterSurface");
            go.transform.position = new Vector3(Ctx.WaterCenter.x, _baseY, Ctx.WaterCenter.z);
            go.AddComponent<MeshFilter>().sharedMesh = MeshFactory.Grid(Ctx.WaterSize.x, Ctx.WaterSize.z, 90);
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = MaterialLibrary.Water();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
            _water = go.transform; DisasterState.WaterY = _baseY; DisasterState.FloodActive = true;
            EventBus.Subscribe<UtilityTurnedOff>(OnUtilityOff);
            if (VfxHub.Instance != null && Ctx.Rain) VfxHub.Instance.SetRain(true, Player.transform);
            AudioManager.Instance.SetLoop(LoopSfx.Rain, Ctx.Rain ? 0.6f : 0f);
        }

        private void OnUtilityOff(UtilityTurnedOff e)
        {
            if (e.Kind != "listrik") return;
            foreach (var z in HazardZone.All) if (z.Kind == HazardKind.Electric) z.Disabled = true;
        }

        private float Level01(float p)
        {
            float n = Mathf.Max(1f, Cfg.flood.stages); float s = Mathf.Clamp01(p) * n; int i = Mathf.Min((int)s, (int)n - 1); float f = s - i;
            return (i + Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(f / 0.6f))) / n;
        }

        private void Update()
        {
            if (!Running) return;
            _t += Time.deltaTime;
            if (!_started && _t >= Extra.intro_delay_sec) { _started = true; Raise("air_masuk"); AlertNpcs(); AudioManager.Instance.Play(Sfx.Whistle, 0.4f); }
            if (!_started) return;
            float p = (_t - Extra.intro_delay_sec) / Mathf.Max(1f, Extra.flood_rise_sec);
            float y = Mathf.Lerp(_baseY, _peakY, Level01(p));
            DisasterState.WaterY = y; _water.position = new Vector3(Ctx.WaterCenter.x, y, Ctx.WaterCenter.z);
            AudioManager.Instance.SetLoop(LoopSfx.Water, Mathf.Clamp01(0.2f + Player.WaterDepth));
            if (!_peak && p >= 1f) { _peak = true; Raise("air_puncak"); if (LevelManager.Instance != null) LevelManager.Instance.EnterPostDisaster(); }
            else if (!_peak && p > 0.45f && LevelManager.Instance != null) LevelManager.Instance.EnterPostDisaster();
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<UtilityTurnedOff>(OnUtilityOff);
            DisasterState.FloodActive = false;
            if (AudioManager.Instance != null) { AudioManager.Instance.SetLoop(LoopSfx.Water, 0f); AudioManager.Instance.SetLoop(LoopSfx.Rain, 0f); }
            if (VfxHub.Instance != null) VfxHub.Instance.SetRain(false, null);
        }
    }
}
