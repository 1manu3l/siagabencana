using System.IO;
using SiagaBencana.Core;
using SiagaBencana.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace SiagaBencana.EditorTools
{
    /// <summary>
    /// Otomatisasi proyek: membuat scene (Boot, MainMenu, LevelSelect, 7 level), mengisi Build Settings,
    /// mengatur URP (Depth/Opaque Texture untuk air), shader wajib, color space Linear, dan memeriksa TMP/Input System.
    /// Berjalan otomatis sekali saat proyek dibuka; juga tersedia di menu "Siaga Bencana".
    /// </summary>
    public static class SiagaProjectBuilder
    {
        private const string SceneDir = "Assets/_Project/Scenes";
        private static readonly string[] ShaderPaths = { "Assets/_Project/Resources/Shaders/SiagaToonLit.shader", "Assets/_Project/Resources/Shaders/SiagaWater.shader", "Assets/_Project/Resources/Shaders/SiagaParticle.shader" };

        [InitializeOnLoadMethod]
        private static void Auto()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
                if (!File.Exists(SceneDir + "/Boot.unity")) BuildAll(false);
            };
        }

        [MenuItem("Siaga Bencana/1. Bangun Ulang Semua Scene dan Pengaturan")]
        public static void BuildMenu() { BuildAll(true); }

        [MenuItem("Siaga Bencana/2. Mainkan dari Boot")]
        public static void PlayFromBoot()
        {
            if (!File.Exists(SceneDir + "/Boot.unity")) BuildAll(false);
            EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
            EditorSceneManager.OpenScene(SceneDir + "/Boot.unity");
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Siaga Bencana/3. Hapus Save Pemain")]
        public static void ClearSave()
        {
            foreach (var f in new[] { "siaga_save.json", "settings.json" }) { var p = Path.Combine(Application.persistentDataPath, f); if (File.Exists(p)) File.Delete(p); }
            Debug.Log("[Siaga] Save pemain dihapus.");
        }

        private static void BuildAll(bool interactive)
        {
            Directory.CreateDirectory(SceneDir + "/Levels");
            AssetDatabase.Refresh();
            var paths = new System.Collections.Generic.List<string>();
            paths.Add(MakeScene("Boot", SceneDir, typeof(BootSceneBootstrap), 0));
            paths.Add(MakeScene("MainMenu", SceneDir, typeof(MainMenuBootstrap), 0));
            paths.Add(MakeScene("LevelSelect", SceneDir, typeof(LevelSelectBootstrap), 0));
            for (int i = 0; i < SceneNames.Levels.Length; i++) paths.Add(MakeScene(SceneNames.Levels[i], SceneDir + "/Levels", typeof(LevelSceneBootstrap), i + 1));

            var list = new EditorBuildSettingsScene[paths.Count];
            for (int i = 0; i < paths.Count; i++) list[i] = new EditorBuildSettingsScene(paths[i], true);
            EditorBuildSettings.scenes = list;

            PlayerSettings.productName = "Siaga Bencana"; PlayerSettings.companyName = "Tim Anomali";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.defaultScreenWidth = 1920; PlayerSettings.defaultScreenHeight = 1080; PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            ConfigureUrp(); AddShaders(); CheckInputHandler(interactive); CheckTmp(interactive);
            AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(paths[0]);
            Debug.Log("[Siaga] Proyek siap: " + paths.Count + " scene dibuat. Tekan Play (atau menu Siaga Bencana > Mainkan dari Boot).");
            if (interactive) EditorUtility.DisplayDialog("Siaga Bencana", "Semua scene dan pengaturan siap.\nTekan Play atau pilih menu Siaga Bencana > Mainkan dari Boot.", "OK");
        }

        private static string MakeScene(string name, string dir, System.Type bootstrap, int levelId)
        {
            string path = dir + "/" + name + ".unity";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var go = new GameObject("Bootstrap"); var comp = go.AddComponent(bootstrap);
            if (comp is LevelSceneBootstrap lsb) lsb.levelId = levelId;
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        private static void ConfigureUrp()
        {
            var rp = GraphicsSettings.currentRenderPipeline; if (rp == null) { Debug.LogWarning("[Siaga] URP belum aktif. Gunakan template 3D (URP)."); return; }
            var so = new SerializedObject(rp);
            void Set(string prop, bool v) { var p = so.FindProperty(prop); if (p != null) p.boolValue = v; }
            Set("m_RequireDepthTexture", true); Set("m_RequireOpaqueTexture", true); Set("m_SupportsHDR", true); Set("m_SoftShadowsSupported", true);
            var sd = so.FindProperty("m_ShadowDistance"); if (sd != null) sd.floatValue = 70f;
            so.ApplyModifiedProperties(); EditorUtility.SetDirty(rp);
        }

        private static void AddShaders()
        {
            var gs = AssetDatabase.LoadAssetAtPath<Object>("ProjectSettings/GraphicsSettings.asset"); if (gs == null) return;
            var so = new SerializedObject(gs); var arr = so.FindProperty("m_AlwaysIncludedShaders"); if (arr == null) return;
            foreach (var sp in ShaderPaths)
            {
                var sh = AssetDatabase.LoadAssetAtPath<Shader>(sp); if (sh == null) continue;
                bool has = false; for (int i = 0; i < arr.arraySize; i++) if (arr.GetArrayElementAtIndex(i).objectReferenceValue == sh) has = true;
                if (!has) { arr.InsertArrayElementAtIndex(arr.arraySize); arr.GetArrayElementAtIndex(arr.arraySize - 1).objectReferenceValue = sh; }
            }
            so.ApplyModifiedProperties();
        }

        private static void CheckInputHandler(bool interactive)
        {
            var all = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset"); if (all == null || all.Length == 0) return;
            var so = new SerializedObject(all[0]); var p = so.FindProperty("activeInputHandler"); if (p == null) return;
            if (p.intValue == 0)
            {
                p.intValue = 2; so.ApplyModifiedProperties();
                if (EditorUtility.DisplayDialog("Siaga Bencana", "Input handler diubah ke 'Both'. Unity perlu restart agar input berfungsi. Restart sekarang?", "Restart", "Nanti")) EditorApplication.OpenProject(Directory.GetCurrentDirectory());
            }
        }

        private static void CheckTmp(bool interactive)
        {
            if (File.Exists("Assets/TextMesh Pro/Resources/TMP Settings.asset")) return;
            Debug.LogWarning("[Siaga] TMP Essential Resources belum diimpor: Window > TextMeshPro > Import TMP Essential Resources, lalu Play lagi.");
            EditorApplication.ExecuteMenuItem("Window/TextMeshPro/Import TMP Essential Resources");
        }
    }
}
