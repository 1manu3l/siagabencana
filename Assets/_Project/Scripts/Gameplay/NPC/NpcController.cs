using System.Collections.Generic;
using SiagaBencana.Core;
using SiagaBencana.Data;
using UnityEngine;
using UnityEngine.AI;

namespace SiagaBencana.Gameplay
{
    public enum NpcState { Idle, Panik, Mengikuti, Evakuasi, Cedera, Aman }

    /// <summary>NPC dengan NavMeshAgent dan state machine: Idle, Panik, Mengikuti, Evakuasi, Cedera, Aman (GDD 4.7).</summary>
    public class NpcController : MonoBehaviour, IInteractable
    {
        public static readonly List<NpcController> All = new List<NpcController>();
        public NpcModel Model; public NpcState State { get; private set; } = NpcState.Idle;
        public float Panic; public bool ScriptedInjury; public bool Alerted;
        public bool HasCrowdTarget; public Vector3 CrowdTarget; public Vector3 SafePos; public Bounds SafeArea;
        public bool Rescued => State == NpcState.Aman;

        private NavMeshAgent _agent; private ProceduralAnimator _anim; private GameConfig _cfg; private DifficultyCfg _diff;
        private PlayerController _player; private GameObject _mPanic, _mInjured, _mSafe, _mFollow;
        private float _wanderT, _hazardT, _speedMult = 1f; private Vector3 _wanderTarget; private Quaternion _faceRot = Quaternion.identity;

        public string Prompt
        {
            get
            {
                if (State == NpcState.Cedera) return "E  Bantu berdiri";
                if (Panic > _cfg.npc.panicIdleThreshold) return "E  Tenangkan";
                return State == NpcState.Mengikuti ? "E  Suruh menunggu" : "E  Ajak ikut";
            }
        }
        public Vector3 Position => transform.position;
        public bool CanInteract(PlayerController p) => State != NpcState.Aman && Alerted;

        private void OnEnable() { All.Add(this); InteractableRegistry.All.Add(this); }
        private void OnDisable() { All.Remove(this); InteractableRegistry.All.Remove(this); }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Init0() { All.Clear(); }

        public void Init(NpcModel model, GameConfig cfg, DifficultyCfg diff, PlayerController player, Vector3 pos, int variant)
        {
            Model = model; _cfg = cfg; _diff = diff; _player = player;
            CharacterKind kind = model.type == "anak" ? CharacterKind.Anak : model.type == "lansia" ? CharacterKind.Lansia : model.type == "ibu_hamil" ? CharacterKind.IbuHamil : model.type == "kursi_roda" ? CharacterKind.KursiRoda : CharacterKind.Dewasa;
            Color[] shirts = { Palette.Terracotta, Palette.Teal, Palette.Mustard, new Color(0.62f, 0.36f, 0.62f), new Color(0.84f, 0.45f, 0.5f), new Color(0.4f, 0.6f, 0.38f) };
            Color[] hairs = { Palette.DarkBrown, new Color(0.12f, 0.1f, 0.1f), new Color(0.35f, 0.2f, 0.12f) };
            var rig = CharacterFactory.Build(kind, shirts[variant % shirts.Length], variant % 2 == 0 ? Palette.Navy : Palette.Brown, hairs[variant % hairs.Length], variant % 3 == 0 ? Palette.SkinDark : (Color?)null);
            rig.Root.transform.SetParent(transform, false);
            _anim = gameObject.AddComponent<ProceduralAnimator>(); _anim.Rig = rig;
            transform.position = pos;
            var cap = gameObject.AddComponent<CapsuleCollider>(); cap.radius = 0.3f; cap.height = 1.7f; cap.center = new Vector3(0, 0.85f, 0);
            var rb = gameObject.AddComponent<Rigidbody>(); rb.isKinematic = true;
            _agent = gameObject.AddComponent<NavMeshAgent>();
            _agent.radius = 0.28f; _agent.height = 1.7f; _agent.acceleration = 14f; _agent.angularSpeed = 420f; _agent.stoppingDistance = 0.4f; _agent.avoidancePriority = 30 + variant;
            if (NavMesh.SamplePosition(pos, out var hit, 3f, NavMesh.AllAreas)) _agent.Warp(hit.position);
            float h = kind == CharacterKind.Anak ? 1.5f : 2.2f;
            _mPanic = MarkerFactory.Create(MarkerType.Panic, transform, h); _mInjured = MarkerFactory.Create(MarkerType.Injured, transform, h);
            _mSafe = MarkerFactory.Create(MarkerType.Safe, transform, h); _mFollow = MarkerFactory.Create(MarkerType.Follow, transform, h);
            SetState(NpcState.Idle);
        }

        /// <summary>Dipanggil saat bencana dimulai: NPC panik.</summary>
        public void Alert()
        {
            Alerted = true;
            if (State == NpcState.Aman) return;
            Panic = Random.Range(_cfg.npc.panicInitialMin, _cfg.npc.panicInitialMax) * Mathf.Clamp(_diff.panicMult, 0.8f, 1.3f);
            if (ScriptedInjury) Injure(false); else SetState(NpcState.Panik);
        }

        public void Injure(bool burst = true)
        {
            if (State == NpcState.Aman || State == NpcState.Cedera) return;
            SetState(NpcState.Cedera);
            if (burst && _player != null) _player.Stats.AddPanic(_cfg.panic.npcInjuredBurst);
            AudioManager.Instance.PlayAt(Sfx.Impact, transform.position, 0.5f);
        }

        public void ForceSafe() { SetState(NpcState.Aman); }

        public void Interact(PlayerController p)
        {
            AudioManager.Instance.Play(Sfx.Click);
            if (State == NpcState.Cedera) { Panic = 40f; _speedMult = _cfg.npc.injuredFollowMult; SetState(NpcState.Mengikuti); p.Stats.ReducePanic(_cfg.panic.calmNpcRelief); return; }
            if (Panic > _cfg.npc.panicIdleThreshold)
            {
                Panic -= _cfg.npc.calmAmount + p.Stats.CalmBonus;
                p.Stats.ReducePanic(_cfg.panic.calmNpcRelief);
                if (Panic <= _cfg.npc.panicIdleThreshold) SetState(NpcState.Idle);
                return;
            }
            if (State == NpcState.Mengikuti) SetState(NpcState.Idle); else SetState(NpcState.Mengikuti);
        }

        private void SetState(NpcState s)
        {
            State = s;
            if (_mPanic != null) { _mPanic.SetActive(s == NpcState.Panik); _mInjured.SetActive(s == NpcState.Cedera); _mSafe.SetActive(s == NpcState.Aman); _mFollow.SetActive(s == NpcState.Mengikuti); }
            if (_agent != null && _agent.isOnNavMesh && (s == NpcState.Idle || s == NpcState.Cedera || s == NpcState.Aman)) _agent.ResetPath();
        }

        private void MoveTo(Vector3 target, float speed)
        {
            if (_agent.isOnNavMesh) { _agent.speed = speed; _agent.isStopped = false; _agent.SetDestination(target); }
            else { var d = target - transform.position; d.y = 0; if (d.sqrMagnitude > 0.05f) { transform.position += d.normalized * speed * Time.deltaTime; transform.rotation = Quaternion.LookRotation(d.normalized); } }
        }

        private void Update()
        {
            if (_cfg == null) return;
            float dt = Time.deltaTime;
            float depth = WaterMath.Depth(transform.position);
            float baseSpd = _cfg.npc.baseSpeed * Model.speed_modifier * WaterMath.SpeedMult(depth, _cfg.flood);

            _hazardT -= dt;
            if (_hazardT <= 0f && State != NpcState.Aman)
            {
                _hazardT = 0.5f;
                HazardZone.Evaluate(transform.position, _cfg.flood, out _, out float dps, out _);
                if (dps > 0f && Random.value < 0.35f) Injure();
            }

            switch (State)
            {
                case NpcState.Panik:
                {
                    _wanderT -= dt;
                    if (HasCrowdTarget) MoveTo(CrowdTarget, baseSpd * _cfg.npc.panicSpeedMult);
                    else if (_wanderT <= 0f || (transform.position - _wanderTarget).sqrMagnitude < 1f) { _wanderT = Random.Range(1.2f, 2.5f); _wanderTarget = transform.position + new Vector3(Random.Range(-4f, 4f), 0, Random.Range(-4f, 4f)); MoveTo(_wanderTarget, baseSpd * _cfg.npc.panicSpeedMult); }
                    float decay = Model.type == "dewasa" ? 1.2f : (Model.type == "anak" ? 0f : 0.4f);
                    if (HasCrowdTarget && (transform.position - CrowdTarget).sqrMagnitude < 9f) decay = 0f; // terjebak di kerumunan
                    Panic -= decay * dt;
                    if (Panic <= _cfg.npc.panicIdleThreshold) SetState(NpcState.Idle);
                    break;
                }
                case NpcState.Idle:
                    if (Alerted && Model.type == "dewasa") { Panic -= 2f * dt; if (Panic <= _cfg.npc.selfEvacPanicThreshold) SetState(NpcState.Evakuasi); }
                    break;
                case NpcState.Mengikuti:
                {
                    Vector3 to = _player.transform.position; float d = (to - transform.position).magnitude;
                    if (d > _cfg.npc.followDistance) MoveTo(to, baseSpd * _speedMult * (d > 4f ? 1.25f : 1f));
                    else if (_agent.isOnNavMesh) _agent.isStopped = true;
                    break;
                }
                case NpcState.Evakuasi: MoveTo(SafePos, baseSpd); break;
            }

            if ((State == NpcState.Mengikuti || State == NpcState.Evakuasi) && SafeArea.size.sqrMagnitude > 0f && SafeArea.Contains(new Vector3(transform.position.x, SafeArea.center.y, transform.position.z))) { SetState(NpcState.Aman); EventBus.Publish(new DisasterEventRaised { Name = "npc_aman" }); }

            float spd = _agent != null && _agent.isOnNavMesh ? _agent.velocity.magnitude : 0f;
            _anim.Speed01 = Mathf.Clamp01(spd / 4f); _anim.Panic01 = State == NpcState.Panik ? 1f : 0f; _anim.Injured = State == NpcState.Cedera;
            _anim.Wave = State == NpcState.Aman;
            _anim.Crouch = State == NpcState.Panik && DisasterState.ShakeIntensity > 0.6f && Model.type == "anak";
        }
    }
}
