using SiagaBencana.Core;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    /// <summary>Kontrol pemain: gerak (WASD), lari (Shift), merunduk (C), interaksi (E), senter (F), efek panik/air/guncangan/beban tas.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public PlayerStats Stats { get; private set; }
        public BagInventory Bag { get; private set; }
        public bool Active { get; set; }
        public bool IsCrouching { get; private set; }
        public bool IsRunning { get; private set; }
        public bool IsCovered { get; private set; }
        public bool IsMoving { get; private set; }
        public float WaterDepth { get; private set; }
        public string CurrentPrompt { get; private set; }
        public bool FlashlightOn { get; private set; }
        public Vector3 StartPos;

        private CharacterController _cc; private GameConfig _cfg; private ProceduralAnimator _anim; private Transform _model;
        private float _vy, _stepDist, _interactTimer = -1f; private Vector3 _push;
        private Light _flash; private IInteractable _pending;

        public void Init(GameConfig cfg, PlayerStats stats, BagInventory bag)
        {
            _cfg = cfg; Stats = stats; Bag = bag; StartPos = transform.position;
            _cc = GetComponent<CharacterController>();
            _cc.height = cfg.player.standHeight; _cc.radius = 0.3f; _cc.center = new Vector3(0, cfg.player.standHeight * 0.5f, 0); _cc.stepOffset = 0.35f; _cc.slopeLimit = 50f; _cc.skinWidth = 0.04f;
            var rig = CharacterFactory.Build(CharacterKind.Player, new Color(0.23f, 0.56f, 0.92f), Palette.Navy, Palette.DarkBrown);
            rig.Root.transform.SetParent(transform, false); _model = rig.Root.transform;
            _anim = gameObject.AddComponent<ProceduralAnimator>(); _anim.Rig = rig;
            var lg = new GameObject("Flashlight"); lg.transform.SetParent(transform, false); lg.transform.localPosition = new Vector3(0, 1.4f, 0.2f);
            _flash = lg.AddComponent<Light>(); _flash.type = LightType.Spot; _flash.range = 14f; _flash.spotAngle = 55f; _flash.intensity = 2.5f; _flash.color = new Color(1f, 0.95f, 0.8f); _flash.enabled = false;
            ApplyBagEffects();
        }

        public void ApplyBagEffects()
        {
            Stats.PanicGainMult = Bag.EffectValue("panic_gain_mult", 1f);
            Stats.CalmBonus = Bag.EffectValue("calm_bonus", 0f);
            Stats.StaminaRegenMult = Bag.Has(1) ? 1f : 0.8f;
        }

        public void Teleport(Vector3 pos) { _cc.enabled = false; transform.position = pos; _cc.enabled = true; _vy = 0f; }

        private void Update()
        {
            if (_cfg == null) return;
            var lm = LevelManager.Instance;
            if (!Active || Stats.IsDead) { _anim.Speed01 = 0f; UpdateFlash(); return; }
            float dt = Time.deltaTime;

            Vector2 mv = InputReader.Move();
            IsCrouching = InputReader.Crouch() || (_cc.height < _cfg.player.standHeight - 0.05f && CeilingBlocked());
            for (int i = 0; i < CoverVolume.All.Count; i++) { var tp = CoverVolume.All[i].Top; if (tp != null) Physics.IgnoreCollision(_cc, tp, IsCrouching); }
            bool want = mv.sqrMagnitude > 0.01f;
            IsRunning = want && InputReader.Run() && !IsCrouching && !Stats.Exhausted && Stats.Stamina > 0f;
            IsMoving = want;
            WaterDepth = WaterMath.Depth(transform.position);
            IsCovered = IsCrouching && CoverVolume.IsCovered(transform.position);

            float speed = IsCrouching ? _cfg.player.crouchSpeed : (IsRunning ? _cfg.player.runSpeed : _cfg.player.walkSpeed);
            if (Stats.Exhausted) speed *= _cfg.player.exhaustSpeedMult;
            speed *= Mathf.Max(0.35f, Bag.Slowdown(_cfg.player.bagSlowPerWeight));
            speed *= WaterMath.SpeedMult(WaterDepth, _cfg.flood);
            if (DisasterState.ShakeIntensity > 0.55f && !IsCrouching) speed *= _cfg.quake.standStumbleMult;

            Vector3 dir = new Vector3(mv.x, 0f, mv.y);
            if (dir.sqrMagnitude > 0.001f)
            {
                float jitter = (Mathf.PerlinNoise(Time.time * 3f, 0.5f) - 0.5f) * 2f * _cfg.player.panicJitterDeg * Stats.Panic01;
                dir = Quaternion.Euler(0, jitter, 0) * dir.normalized;
                _model.rotation = Quaternion.Slerp(_model.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-_cfg.player.turnSpeed * dt));
            }

            HazardZone.Evaluate(transform.position, _cfg.flood, out var push, out float dps, out bool electric);
            _push = Vector3.Lerp(_push, push, 1f - Mathf.Exp(-6f * dt));
            if (dps > 0f)
            {
                Stats.Damage(dps * Stats.DamageMult * dt, electric ? "listrik" : "arus");
                if (electric && Random.value < 4f * dt) { if (VfxHub.Instance != null) VfxHub.Instance.Emit(VfxType.Sparks, transform.position + Vector3.up, 8); AudioManager.Instance.PlayAt(Sfx.Zap, transform.position, 0.6f); }
            }

            _vy = _cc.isGrounded ? -1f : _vy - 20f * dt;
            Vector3 vel = dir * speed + _push; vel.y = _vy;
            _cc.Move(vel * dt);

            float h = IsCrouching ? _cfg.player.crouchHeight : _cfg.player.standHeight;
            _cc.height = Mathf.MoveTowards(_cc.height, h, dt * 6f); _cc.center = new Vector3(0, _cc.height * 0.5f, 0);
            _cc.radius = Mathf.MoveTowards(_cc.radius, IsCrouching ? 0.22f : 0.3f, dt * 2f);

            Stats.TickStamina(dt, IsRunning);
            float left = lm != null ? lm.TimeLeftFraction : 1f;
            Stats.TickPanic(dt, IsCrouching, IsMoving, left, WaterDepth);

            _anim.Speed01 = want ? (IsRunning ? 1f : 0.55f) : 0f;
            _anim.Crouch = IsCrouching; _anim.Panic01 = Stats.Panic01 > 0.7f ? 1f : 0f;
            _anim.CrouchScale = IsCovered ? 0.36f : 0.58f; _anim.CrouchLean = IsCovered ? 40f : 18f;
            if (want && _cc.isGrounded)
            {
                _stepDist += speed * dt;
                if (_stepDist > (IsRunning ? 1.6f : 1.1f))
                {
                    _stepDist = 0f; bool wet = WaterDepth > 0.1f;
                    AudioManager.Instance.Play(wet ? Sfx.Splash : Sfx.Footstep, wet ? 0.25f : 0.35f, Random.Range(0.9f, 1.1f));
                    if (wet && VfxHub.Instance != null) VfxHub.Instance.Emit(VfxType.Splash, transform.position + Vector3.up * (WaterDepth * 0.5f), 4);
                }
            }

            _pending = InteractableRegistry.Nearest(transform.position, _cfg.player.interactRange, this);
            CurrentPrompt = _pending != null ? _pending.Prompt : null;
            if (_interactTimer >= 0f)
            {
                _interactTimer -= dt;
                if (_interactTimer <= 0f) { if (_pending != null) _pending.Interact(this); _interactTimer = -1f; }
            }
            else if (InputReader.InteractDown() && _pending != null)
            {
                float delay = _cfg.player.interactDelayMax * Stats.Panic01;
                if (delay < 0.05f) _pending.Interact(this); else _interactTimer = delay;
            }

            if (InputReader.FlashDown() && Bag.HasEffect("flashlight")) FlashlightOn = !FlashlightOn;
            UpdateFlash();
            if (transform.position.y < -15f) Teleport(StartPos);
        }

        private void UpdateFlash()
        {
            if (_flash == null) return;
            _flash.enabled = FlashlightOn;
            if (FlashlightOn)
            {
                Vector3 f = _model != null ? _model.forward : transform.forward; Vector3 fl = new Vector3(f.x, -0.18f, f.z).normalized;
                Shader.SetGlobalVector("_SiagaFlashPos", new Vector4(transform.position.x, transform.position.y + 1.4f, transform.position.z, 1f));
                Shader.SetGlobalVector("_SiagaFlashDir", new Vector4(fl.x, fl.y, fl.z, Mathf.Cos(0.62f)));
                _flash.transform.rotation = Quaternion.LookRotation(new Vector3(f.x, -0.18f, f.z));
            }
            else Shader.SetGlobalVector("_SiagaFlashPos", Vector4.zero);
        }

        private bool CeilingBlocked()
{
    Vector3 o = transform.position + Vector3.up * (_cc.height * 0.5f);
    return Physics.Raycast(o, Vector3.up, _cfg.player.standHeight - _cc.height * 0.5f, ~0, QueryTriggerInteraction.Ignore);
}

        public void SetFlashlight(bool on) { FlashlightOn = on; }
        private void OnDisable() { Shader.SetGlobalVector("_SiagaFlashPos", Vector4.zero); }
    }
}
