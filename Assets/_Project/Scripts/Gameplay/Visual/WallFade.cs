using System.Collections.Generic;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    /// <summary>Penanda dinding/atap yang boleh memudar (dither) saat menghalangi pandangan kamera ke pemain.</summary>
    public class WallFadeTarget : MonoBehaviour
    {
        public Renderer[] Renderers; public float Current = 1f, Target = 1f;
        private MaterialPropertyBlock _mpb;
        public void Tick(float dt)
        {
            if (Mathf.Approximately(Current, Target)) return;
            Current = Mathf.MoveTowards(Current, Target, dt * 5f);
            if (_mpb == null) _mpb = new MaterialPropertyBlock();
            foreach (var r in Renderers) { r.GetPropertyBlock(_mpb); _mpb.SetFloat("_Fade", Current); r.SetPropertyBlock(_mpb); }
        }
    }

    /// <summary>Raycast dari kamera ke pemain; dinding yang terkena dibuat transparan (dither).</summary>
    public class WallFader : MonoBehaviour
    {
        public Transform Player; public Camera Cam;
        private readonly List<WallFadeTarget> _all = new List<WallFadeTarget>();
        private readonly RaycastHit[] _hits = new RaycastHit[24];

        public void Register(WallFadeTarget t) { _all.Add(t); }

        private void LateUpdate()
        {
            if (Player == null || Cam == null) return;
            for (int i = 0; i < _all.Count; i++) _all[i].Target = 1f;
            Vector3 from = Cam.transform.position, to = Player.position + Vector3.up * 1.2f;
            Vector3 dir = to - from; float dist = dir.magnitude;
            int n = Physics.SphereCastNonAlloc(from, 0.6f, dir / dist, _hits, dist - 0.6f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) { if (_hits[i].collider.TryGetComponent<WallFadeTarget>(out var w)) w.Target = 0.18f; }
            for (int i = 0; i < _all.Count; i++) _all[i].Tick(Time.unscaledDeltaTime);
        }
    }
}
