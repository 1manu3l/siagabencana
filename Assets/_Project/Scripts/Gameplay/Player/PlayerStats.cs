using SiagaBencana.Core;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    /// <summary>Status pemain: HP, stamina, panik (0-100) dan modifikatornya.</summary>
    public class PlayerStats : MonoBehaviour
    {
        public float Hp { get; private set; }
        public float Stamina { get; private set; }
        public float Panic { get; private set; }
        public float PeakPanic { get; private set; }
        public float Panic01 => Panic / 100f;
        public bool Exhausted { get; private set; }
        public bool IsDead => Hp <= 0f;
        public float HpMax => _cfg.player.hpMax; public float StaminaMax => _cfg.player.staminaMax;
        public float DamageMult => _diff.damageMult;
        public float PanicGainMult = 1f, StaminaRegenMult = 1f, CalmBonus = 0f;

        private GameConfig _cfg; private DifficultyCfg _diff;

        public void Init(GameConfig cfg, DifficultyCfg diff)
        {
            _cfg = cfg; _diff = diff; Hp = cfg.player.hpMax; Stamina = cfg.player.staminaMax; Panic = 0f; PeakPanic = 0f;
        }

        public void Damage(float amount, string source)
        {
            if (amount <= 0f || IsDead) return;
            Hp = Mathf.Max(0f, Hp - amount);
            EventBus.Publish(new PlayerDamaged { Amount = amount, Source = source });
            if (PostFxController.Instance != null) PostFxController.Instance.Hurt(Mathf.Clamp01(amount / 20f));
            if (CameraRig.Instance != null) CameraRig.Instance.Shake(Mathf.Clamp01(amount / 25f), 0.35f);
            AddPanic(amount * 0.3f);
        }

        public void Heal(float v) { Hp = Mathf.Min(HpMax, Hp + v); }
        public void RefillStamina(float v) { Stamina = Mathf.Min(StaminaMax, Stamina + v); Exhausted = false; }
        public void AddPanic(float v) { Panic = Mathf.Clamp(Panic + v * (v > 0 ? PanicGainMult * _diff.panicMult : 1f), 0f, 100f); if (Panic > PeakPanic) PeakPanic = Panic; }
        public void ReducePanic(float v) { Panic = Mathf.Max(0f, Panic - v); }

        public void TickStamina(float dt, bool running)
        {
            if (running) { Stamina -= _cfg.player.staminaDrain * dt; if (Stamina <= 0f) { Stamina = 0f; Exhausted = true; } }
            else { Stamina = Mathf.Min(StaminaMax, Stamina + _cfg.player.staminaRegen * StaminaRegenMult * dt); if (Exhausted && Stamina > _cfg.player.exhaustThreshold * 2f) Exhausted = false; }
        }

        /// <summary>Dinamika panik tiap frame (GDD 4.4).</summary>
        public void TickPanic(float dt, bool crouching, bool moving, float timeLeftFraction, float waterDepth)
        {
            float gain = DisasterState.ShakeIntensity * _cfg.panic.shakeGain;
            if (timeLeftFraction < _cfg.panic.lowTimeFraction) gain += _cfg.panic.lowTimeGain;
            if (waterDepth >= _cfg.flood.kneeDepth) gain += _cfg.panic.floodKneeGain;
            if (gain > 0f) AddPanic(gain * dt);
            float decay = 0f;
            if (crouching) decay = _cfg.panic.crouchDecay; else if (!moving) decay = _cfg.panic.idleDecay;
            if (DisasterState.ShakeIntensity > 0.01f && !crouching) decay *= 0.3f;
            if (decay > 0f) ReducePanic(decay * dt);
        }
    }
}
