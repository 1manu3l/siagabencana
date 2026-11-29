using System.Collections.Generic;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    public class RubbleSpawn { public Vector3 Pos; public Vector3 Size; }

    /// <summary>Hasil pembangunan level: titik penting, bahaya, dan data untuk bencana/NPC.</summary>
    public class LevelContext
    {
        public Transform Root, DynamicRoot;
        public Bounds Bounds;
        public Vector3 PlayerStart, SafePos; public Bounds SafeArea;
        public readonly Dictionary<string, Vector3> Anchors = new Dictionary<string, Vector3>();
        public readonly List<FallingHazard> Hazards = new List<FallingHazard>();
        public readonly List<GlassPane> Glass = new List<GlassPane>();
        public readonly List<RubbleSpawn> Rubble = new List<RubbleSpawn>();
        public bool HasCrowd; public Vector3 CrowdTarget;
        public bool Night, Rain;
        public Vector3 WaterCenter, WaterSize;
        public int UtilityCount;
        public Color SkyColor = new Color(0.62f, 0.78f, 0.92f);
        public Color SunColor = new Color(1f, 0.93f, 0.8f);
    }
}
