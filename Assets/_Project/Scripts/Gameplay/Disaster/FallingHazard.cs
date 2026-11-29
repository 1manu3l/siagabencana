using SiagaBencana.Core;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    /// <summary>Benda yang jatuh saat gempa (rak, lampu). Tier 1-3 = intensitas minimum; tier 4 = hanya saat aftershock.</summary>
    public class FallingHazard : MonoBehaviour
    {
        public int Tier = 2; public float Delay; public float EligibleTime = -1f; public bool Fallen; public bool IsLamp;
        private Rigidbody _rb; private float _settle;

        public void Fall(PlayerController player, GameConfig cfg, DifficultyCfg diff)
        {
            if (Fallen) return; Fallen = true;
            _rb = gameObject.AddComponent<Rigidbody>(); _rb.mass = 8f;
            _rb.AddTorque(Random.insideUnitSphere * 4f, ForceMode.Impulse); _rb.AddForce(Vector3.down * 2f + Random.insideUnitSphere, ForceMode.Impulse);
            _settle = 2.5f;
            AudioManager.Instance.PlayAt(Sfx.Impact, transform.position, 0.9f);
            if (VfxHub.Instance != null) { VfxHub.Instance.Emit(VfxType.Debris, transform.position, 18); VfxHub.Instance.Emit(VfxType.Dust, transform.position, 10); }
            if (CameraRig.Instance != null) CameraRig.Instance.Shake(0.5f, 0.3f);
            if (player != null && player.transform.position.FlatDistance(transform.position) < cfg.quake.fallRadius && Mathf.Abs(player.transform.position.y - (transform.position.y - 1.2f)) < 3.2f)
            {
                float m = player.IsCovered ? cfg.quake.coverDamageMult : (player.IsCrouching ? cfg.quake.crouchDamageMult : cfg.quake.standDamageMult);
                player.Stats.Damage(cfg.quake.fallDamage * m * diff.damageMult, "benda_jatuh");
            }
            foreach (var n in NpcController.All)
                if (n != null && n.transform.position.FlatDistance(transform.position) < cfg.quake.fallRadius && Random.value < cfg.quake.npcInjuryChance) n.Injure();
        }

        private void Update()
        {
            if (!Fallen || _rb == null) return;
            _settle -= Time.deltaTime;
            if (_settle <= 0f)
            {
                var cols = GetComponentsInChildren<Collider>(); foreach (var c in cols) c.enabled = false;
                Destroy(_rb); _rb = null; enabled = false;
            }
        }
    }

    /// <summary>Goyangan visual benda gantung/furnitur mengikuti intensitas gempa.</summary>
    public class SwayProp : MonoBehaviour
    {
        public float Amount = 6f; private Quaternion _base; private float _seed;
        private void Awake() { _base = transform.localRotation; _seed = Random.value * 10f; }
        private void Update()
        {
            float s = DisasterState.ShakeIntensity; if (s < 0.01f) { transform.localRotation = Quaternion.Slerp(transform.localRotation, _base, Time.deltaTime * 4f); return; }
            float t = Time.time * 9f + _seed;
            transform.localRotation = _base * Quaternion.Euler(Mathf.Sin(t) * Amount * s, 0, Mathf.Cos(t * 0.8f) * Amount * s);
        }
    }

    /// <summary>Kaca yang pecah pada gempa tier >= 2 dan melukai pemain yang berdiri di dekatnya.</summary>
    public class GlassPane : MonoBehaviour
    {
        public int Tier = 2; public bool Broken;
        public void Shatter(PlayerController player, GameConfig cfg, DifficultyCfg diff)
        {
            if (Broken) return; Broken = true;
            foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = false;
            foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
            AudioManager.Instance.PlayAt(Sfx.GlassBreak, transform.position, 1f);
            if (VfxHub.Instance != null) VfxHub.Instance.Emit(VfxType.GlassShards, transform.position, 30);
            if (player != null && player.transform.position.FlatDistance(transform.position) < cfg.quake.glassRadius && Mathf.Abs(player.transform.position.y - transform.position.y) < 3f && !player.IsCrouching)
                player.Stats.Damage(cfg.quake.glassDamage * diff.damageMult, "kaca");
        }
    }
}
