namespace SiagaBencana.Core
{
    public static class SceneNames
    {
        public const string Boot = "Boot";
        public const string MainMenu = "MainMenu";
        public const string LevelSelect = "LevelSelect";
        public static readonly string[] Levels =
        {
            "Ch1_L1_Rumah", "Ch1_L2_Kelas", "Ch1_L3_Mall", "Ch1_L4_Gedung",
            "Ch2_L5_Kampung", "Ch2_L6_JalanKota", "Ch2_L7_Malam"
        };
        public static string ForLevel(int levelId) => Levels[UnityEngine.Mathf.Clamp(levelId - 1, 0, Levels.Length - 1)];
    }
}
