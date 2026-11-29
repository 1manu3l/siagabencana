using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace SiagaBencana.Gameplay
{
    /// <summary>Kamera ortografis dari atas yang merender denah level ke RenderTexture (layar Persiapan).</summary>
    public class MinimapCamera : MonoBehaviour
    {
        public RenderTexture Texture { get; private set; }
        public Camera Cam { get; private set; }

        public static MinimapCamera Create(Bounds b)
        {
            var go = new GameObject("MinimapCamera"); var m = go.AddComponent<MinimapCamera>();
            m.Texture = new RenderTexture(768, 768, 16) { name = "Denah" };
            m.Cam = go.AddComponent<Camera>(); m.Cam.orthographic = true; m.Cam.orthographicSize = Mathf.Max(b.extents.x, b.extents.z);
            m.Cam.targetTexture = m.Texture; m.Cam.clearFlags = CameraClearFlags.SolidColor; m.Cam.backgroundColor = new Color(0.80f, 0.87f, 0.93f);
            m.Cam.transform.SetPositionAndRotation(new Vector3(b.center.x, 60f, b.center.z), Quaternion.Euler(90f, 0f, 0f)); m.Cam.farClipPlane = 120f;
            var data = m.Cam.GetUniversalAdditionalCameraData(); data.renderPostProcessing = false; data.renderShadows = false;
            return m;
        }
        public void SetActive(bool on) { Cam.enabled = on; }
        private void OnDestroy() { if (Texture != null) Texture.Release(); }
    }

    /// <summary>Garis petunjuk jalur ke titik aman (mode Mudah) dihitung dari NavMesh.</summary>
    public class GuidePath : MonoBehaviour
    {
        public Transform Player; public Vector3 Target; private LineRenderer _lr; private UnityEngine.AI.NavMeshPath _path; private float _t; private readonly Vector3[] _buf = new Vector3[64];

        public static GuidePath Create(Transform player, Vector3 target)
        {
            var go = new GameObject("GuidePath"); var g = go.AddComponent<GuidePath>(); g.Player = player; g.Target = target;
            g._lr = go.AddComponent<LineRenderer>(); g._lr.widthMultiplier = 0.28f; g._lr.numCapVertices = 4; g._lr.sharedMaterial = MaterialLibrary.Particle(Palette.Safe, true, 1f);
            g._lr.startColor = g._lr.endColor = new Color(0.3f, 1f, 0.7f, 0.9f); g._lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            g._path = new UnityEngine.AI.NavMeshPath(); return g;
        }

        private void Update()
        {
            _t -= Time.deltaTime; if (_t > 0f || Player == null) return; _t = 0.4f;
            if (UnityEngine.AI.NavMesh.SamplePosition(Player.position, out var h0, 2f, UnityEngine.AI.NavMesh.AllAreas) && UnityEngine.AI.NavMesh.SamplePosition(Target, out var h1, 4f, UnityEngine.AI.NavMesh.AllAreas)
                && UnityEngine.AI.NavMesh.CalculatePath(h0.position, h1.position, UnityEngine.AI.NavMesh.AllAreas, _path))
            {
                int n = _path.GetCornersNonAlloc(_buf); _lr.positionCount = n;
                for (int i = 0; i < n; i++) _lr.SetPosition(i, _buf[i] + Vector3.up * 0.35f);
            }
        }
    }
}
