using UnityEngine;

namespace SiagaBencana.Gameplay
{
    public enum MarkerType { Panic, Injured, Safe, Follow }

    /// <summary>Penanda di atas kepala NPC. Bentuk + warna berbeda (ramah buta warna): ! oranye, + merah, centang hijau, cincin biru.</summary>
    public class MarkerBillboard : MonoBehaviour
    {
        private float _seed, _baseY;
        private void Awake() { _seed = Random.value * 6f; _baseY = transform.localPosition.y; }
        private void LateUpdate()
        {
            var cam = Camera.main; if (cam == null) return;
            transform.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, 0);
            var p = transform.localPosition; p.y = _baseY + Mathf.Sin(Time.time * 4f + _seed) * 0.06f; transform.localPosition = new Vector3(p.x, p.y, p.z);
        }
    }

    public static class MarkerFactory
    {
        private static GameObject Bit(Transform parent, PrimitiveType prim, Vector3 pos, Vector3 scale, Color c)
        {
            var go = new GameObject("m"); go.transform.SetParent(parent, false); go.transform.localPosition = pos; go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = MeshFactory.Primitive(prim);
            go.AddComponent<MeshRenderer>().sharedMaterial = MaterialLibrary.Toon(c, 0f, c * 0.8f);
            return go;
        }

        public static GameObject Create(MarkerType t, Transform owner, float height)
        {
            var root = new GameObject("Marker_" + t); root.transform.SetParent(owner, false); root.transform.localPosition = new Vector3(0, height, 0);
            var bb = root.AddComponent<MarkerBillboard>();
            var box = MeshFactory.BevelBox(new Vector3(0.12f, 0.12f, 0.06f), 0.02f);
            switch (t)
            {
                case MarkerType.Panic:
                    Bit(root.transform, PrimitiveType.Cube, new Vector3(0, 0.2f, 0), new Vector3(0.12f, 0.34f, 0.06f), Palette.Danger);
                    Bit(root.transform, PrimitiveType.Sphere, new Vector3(0, -0.06f, 0), Vector3.one * 0.14f, Palette.Danger); break;
                case MarkerType.Injured:
                    Bit(root.transform, PrimitiveType.Cube, Vector3.zero, new Vector3(0.36f, 0.12f, 0.06f), Palette.Red);
                    Bit(root.transform, PrimitiveType.Cube, Vector3.zero, new Vector3(0.12f, 0.36f, 0.06f), Palette.Red); break;
                case MarkerType.Safe:
                    var a = Bit(root.transform, PrimitiveType.Cube, new Vector3(-0.08f, -0.04f, 0), new Vector3(0.1f, 0.2f, 0.06f), Palette.Safe); a.transform.localRotation = Quaternion.Euler(0, 0, 40);
                    var b = Bit(root.transform, PrimitiveType.Cube, new Vector3(0.07f, 0.04f, 0), new Vector3(0.1f, 0.36f, 0.06f), Palette.Safe); b.transform.localRotation = Quaternion.Euler(0, 0, -40); break;
                default:
                    var ring = Bit(root.transform, PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.3f, 0.02f, 0.3f), Palette.SafeBlue); ring.transform.localRotation = Quaternion.Euler(90, 0, 0);
                    break;
            }
            if (box == null) bb.enabled = true;
            return root;
        }
    }
}
