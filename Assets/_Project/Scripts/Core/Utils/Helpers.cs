using System.Collections.Generic;
using UnityEngine;

namespace SiagaBencana.Core
{
    public static class Ease
    {
        public static float OutCubic(float t) { t = 1f - Mathf.Clamp01(t); return 1f - t * t * t; }
        public static float OutBack(float t) { t = Mathf.Clamp01(t); const float c1 = 1.70158f, c3 = c1 + 1f; return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f); }
        public static float InOutSine(float t) { return -(Mathf.Cos(Mathf.PI * Mathf.Clamp01(t)) - 1f) * 0.5f; }
    }

    public static class VecExt
    {
        public static Vector3 WithY(this Vector3 v, float y) { v.y = y; return v; }
        public static Vector3 Flat(this Vector3 v) { v.y = 0f; return v; }
        public static float FlatDistance(this Vector3 a, Vector3 b) { float dx = a.x - b.x, dz = a.z - b.z; return Mathf.Sqrt(dx * dx + dz * dz); }
    }

    /// <summary>Object pool sederhana untuk GameObject (partikel, penanda, serpihan).</summary>
    public class GameObjectPool
    {
        private readonly Stack<GameObject> _free = new Stack<GameObject>();
        private readonly System.Func<GameObject> _factory;
        private readonly Transform _parent;
        public GameObjectPool(System.Func<GameObject> factory, Transform parent, int prewarm = 0)
        {
            _factory = factory; _parent = parent;
            for (int i = 0; i < prewarm; i++) Release(_factory());
        }
        public GameObject Get() { var go = _free.Count > 0 ? _free.Pop() : _factory(); go.SetActive(true); return go; }
        public void Release(GameObject go) { go.SetActive(false); go.transform.SetParent(_parent, false); _free.Push(go); }
    }
}
