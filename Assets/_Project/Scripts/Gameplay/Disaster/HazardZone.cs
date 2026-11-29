using System.Collections.Generic;
using SiagaBencana.Core;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    public enum HazardKind { Current, Electric }

    /// <summary>Zona bahaya banjir (bounds): arus kuat mendorong dan melukai; listrik melukai bila air menyentuh dan MCB belum dimatikan.</summary>
    public class HazardZone : MonoBehaviour
    {
        public HazardKind Kind; public Bounds Area; public Vector3 FlowDir = Vector3.right; public bool Disabled;
        public static readonly List<HazardZone> All = new List<HazardZone>();
        private void OnEnable() { All.Add(this); }
        private void OnDisable() { All.Remove(this); }
        public bool Contains(Vector3 p) => !Disabled && Area.Contains(new Vector3(p.x, Area.center.y, p.z)) && p.y > Area.min.y - 1f && p.y < Area.max.y + 1f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Init() { All.Clear(); }

        public static void Evaluate(Vector3 pos, FloodCfg cfg, out Vector3 push, out float dps, out bool electric)
        {
            push = Vector3.zero; dps = 0f; electric = false;
            if (!DisasterState.FloodActive) return;
            float depth = WaterMath.Depth(pos);
            for (int i = 0; i < All.Count; i++)
            {
                var z = All[i]; if (!z.Contains(pos)) continue;
                if (z.Kind == HazardKind.Current && depth >= cfg.kneeDepth)
                { push += z.FlowDir.normalized * cfg.currentPush * Mathf.Clamp01(depth / cfg.waistDepth + 0.3f); dps += cfg.currentDamagePerSec; }
                else if (z.Kind == HazardKind.Electric && depth >= cfg.ankleDepth) { dps += cfg.electricDamagePerSec; electric = true; }
            }
            if (depth >= cfg.waistDepth) dps += cfg.deepDamagePerSec;
        }
    }

    /// <summary>Zona bernama (trigger keputusan lokasi, titik aman).</summary>
    public class ZoneTrigger : MonoBehaviour
    {
        public string ZoneName; public Bounds Area; public bool IsSafe; public bool Fired;
        public static readonly List<ZoneTrigger> All = new List<ZoneTrigger>();
        private void OnEnable() { All.Add(this); }
        private void OnDisable() { All.Remove(this); }
        public bool Contains(Vector3 p) => Area.Contains(new Vector3(p.x, Area.center.y, p.z)) && Mathf.Abs(p.y - Area.min.y) < 3.2f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Init() { All.Clear(); }
    }
}
