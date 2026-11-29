using SiagaBencana.Core;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    /// <summary>Kedalaman air dan pengali kecepatan (mata kaki, lutut, pinggang) dari config.</summary>
    public static class WaterMath
    {
        public static float Depth(Vector3 feet) => DisasterState.FloodActive ? Mathf.Max(0f, DisasterState.WaterY - feet.y) : 0f;

        public static float SpeedMult(float depth, FloodCfg f)
        {
            if (depth >= f.waistDepth) return f.waistMult;
            if (depth >= f.kneeDepth) return f.kneeMult;
            if (depth >= f.ankleDepth) return f.ankleMult;
            return 1f;
        }
    }
}
