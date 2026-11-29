using SiagaBencana.Core;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    /// <summary>Gempa: guncangan 3 tingkat intensitas, benda jatuh, kaca pecah, puing, dan aftershock (GDD 4.8).</summary>
    public class EarthquakeController : DisasterBase
    {
        private float _t, _shakeT, _aftT = -1f; private bool _started, _shaking, _ended; private int _aftIdx;
        private float _duration;

        public override void Begin()
        {
            Running = true; _duration = Mathf.Max(5f, Extra.quake_duration_sec);
            var rnd = new System.Random(Ctx.Hazards.Count * 13 + 7);
            foreach (var h in Ctx.Hazards) h.Delay = (float)rnd.NextDouble() * 1.6f;
            foreach (var g in Ctx.Glass) { }
            if (VfxHub.Instance != null) VfxHub.Instance.SetDustAmbient(false, null);
        }

        private int Tier(float intensity)
        {
            var th = Cfg.quake.tierThresholds; int tier = 0;
            for (int i = 0; i < th.Length; i++) if (intensity >= th[i]) tier = i + 1;
            return tier;
        }

        private void Update()
        {
            if (!Running) return;
            float dt = Time.deltaTime; _t += dt;
            if (!_started && _t >= Extra.intro_delay_sec)
            {
                _started = true; _shaking = true; _shakeT = 0f; Raise("gempa_mulai"); AlertNpcs();
                AudioManager.Instance.Play(Sfx.Impact, 0.6f);
            }
            float intensity = 0f;
            if (_shaking)
            {
                _shakeT += dt; float x = Mathf.Clamp01(_shakeT / _duration);
                float env = Mathf.Min(Mathf.SmoothStep(0f, 1f, x / 0.25f), Mathf.SmoothStep(0f, 1f, (1f - x) / 0.25f));
                intensity = env * Cfg.quake.peakIntensity;
                if (_shakeT >= _duration) EndMain();
            }
            if (_ended && _aftIdx < Extra.aftershock_at_sec.Length && _aftT < 0f && _t >= Extra.aftershock_at_sec[_aftIdx])
            { _aftT = 0f; _aftIdx++; foreach (var h in Ctx.Hazards) h.EligibleTime = -1f; Raise("aftershock"); }
            bool aftActive = false;
            if (_aftT >= 0f)
            {
                _aftT += dt; float x = _aftT / Cfg.quake.aftershockDuration;
                intensity = Mathf.Max(intensity, Mathf.Sin(Mathf.PI * Mathf.Clamp01(x)) * Cfg.quake.aftershockPeak * Diff.aftershockMult);
                aftActive = true; if (x >= 1f) _aftT = -1f;
            }
            DisasterState.ShakeIntensity = intensity;
            int tier = aftActive ? Mathf.Max(1, Tier(intensity)) : Tier(intensity);
            if (tier > 0) TriggerHazards(tier, aftActive);

            if (CameraRig.Instance != null) CameraRig.Instance.SetContinuousShake(intensity);
            AudioManager.Instance.SetLoop(LoopSfx.Rumble, intensity);
            if (VfxHub.Instance != null) VfxHub.Instance.SetDustAmbient(intensity > 0.08f, Player.transform);
        }

        private void TriggerHazards(int tier, bool aftershock)
        {
            foreach (var h in Ctx.Hazards)
            {
                if (h.Fallen) continue;
                bool eligible = h.Tier == 4 ? aftershock : h.Tier <= tier;
                if (!eligible) continue;
                if (h.EligibleTime < 0f) h.EligibleTime = Time.time + h.Delay;
                if (Time.time >= h.EligibleTime) h.Fall(Player, Cfg, Diff);
            }
            if (tier >= 2) foreach (var g in Ctx.Glass) if (!g.Broken && g.Tier <= tier) g.Shatter(Player, Cfg, Diff);
        }

        private void EndMain()
        {
            _shaking = false; _ended = true;
            foreach (var r in Ctx.Rubble) LevelBuilder.MakeRubble(Ctx.DynamicRoot, r.Pos, r.Size);
            Raise("gempa_berhenti");
            if (LevelManager.Instance != null) LevelManager.Instance.EnterPostDisaster();
        }

        private void OnDisable() { DisasterState.ShakeIntensity = 0f; if (AudioManager.Instance != null) AudioManager.Instance.SetLoop(LoopSfx.Rumble, 0f); }
    }
}
