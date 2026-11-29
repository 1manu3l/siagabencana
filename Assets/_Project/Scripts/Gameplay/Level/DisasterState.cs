using UnityEngine;

namespace SiagaBencana.Gameplay
{
    /// <summary>Status global bencana yang dibaca komponen lain tanpa referensi langsung.</summary>
    public static class DisasterState
    {
        public static float ShakeIntensity;          // 0..1 (sudah dikali kesulitan)
        public static float WaterY = -100f;          // tinggi permukaan air (dunia)
        public static bool FloodActive;
        public static void Reset() { ShakeIntensity = 0f; WaterY = -100f; FloodActive = false; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Init() { Reset(); }
    }
}
