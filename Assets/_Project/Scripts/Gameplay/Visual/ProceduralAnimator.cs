using UnityEngine;

namespace SiagaBencana.Gameplay
{
    /// <summary>Animasi prosedural: idle (napas), walk, run, crouch, panik (tangan terangkat), cedera. Pengganti blend tree (tanpa aset animasi).</summary>
    public class ProceduralAnimator : MonoBehaviour
    {
        public CharacterRig Rig;
        public float Speed01, Panic01; public bool Crouch, Injured, Wave;
        private float _phase, _crouchLerp, _seed;

        public float CrouchScale = 0.58f, CrouchLean = 18f;   // nilai default = NPC tidak berubah
private float _cs = 0.58f, _cl = 18f;

        private void Awake() { _seed = Random.value * 10f; }

        private void Update()
        {
            if (Rig == null || Rig.Root == null) return;
            float dt = Time.deltaTime;
            _phase += dt * (4f + Speed01 * 7f);
            _crouchLerp = Mathf.MoveTowards(_crouchLerp, Crouch ? 1f : 0f, dt * 8f);
            float swing = Mathf.Sin(_phase) * Speed01 * 55f;
            float breathe = Mathf.Sin(Time.time * 2f + _seed) * 0.015f;
            if (Rig.LLeg != null) { Rig.LLeg.localRotation = Quaternion.Euler(swing, 0, 0); Rig.RLeg.localRotation = Quaternion.Euler(-swing, 0, 0); }
            float armBase = 0f;
            if (Panic01 > 0.5f && !Injured) armBase = -150f + Mathf.Sin(Time.time * 18f + _seed) * 14f;
            else if (Wave) armBase = -140f + Mathf.Sin(Time.time * 8f) * 25f;
            if (_crouchLerp > 0.1f) armBase = Mathf.Lerp(armBase, -110f, _crouchLerp);
            Rig.LArm.localRotation = Quaternion.Euler(armBase != 0f ? armBase : -swing * 0.8f, 0, 0);
            Rig.RArm.localRotation = Quaternion.Euler(armBase != 0f ? armBase : swing * 0.8f, 0, 0);
           _cs = Mathf.MoveTowards(_cs, CrouchScale, dt * 1.5f); _cl = Mathf.MoveTowards(_cl, CrouchLean, dt * 120f);
float yScale = Mathf.Lerp(1f, _cs, _crouchLerp) + breathe;
Rig.Body.localScale = new Vector3(1f + _crouchLerp * 0.1f, yScale, 1f + _crouchLerp * 0.1f);
float lean = Injured ? 22f : (Speed01 > 0.6f ? 8f : 0f) + _crouchLerp * _cl;
            Rig.Body.localRotation = Quaternion.Euler(lean, 0, Injured ? 14f : 0f);
            if (Rig.Head != null) Rig.Head.localRotation = Quaternion.Euler(Panic01 > 0.5f ? Mathf.Sin(Time.time * 14f) * 6f : 0f, 0, 0);
            if (Rig.WheelL != null) { Rig.WheelL.Rotate(Speed01 * 400f * dt, 0, 0); Rig.WheelR.Rotate(Speed01 * 400f * dt, 0, 0); }
        }
    }
}
