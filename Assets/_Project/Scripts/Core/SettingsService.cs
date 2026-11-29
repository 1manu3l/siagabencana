using System;
using System.IO;
using UnityEngine;

namespace SiagaBencana.Core
{
    [Serializable]
    public class SettingsData
    {
        public float master = 1f, music = 0.6f, sfx = 1f, textScale = 1f;
        public bool cameraShake = true, screenFx = true;
        public int quality = 2;
        public string language = "id";
    }

    /// <summary>Pengaturan pemain disimpan di settings.json (di luar 17 tabel DB, lihat Docs/GDD_CELAH.md #4).</summary>
    public static class SettingsService
    {
        private static SettingsData _data;
        public static SettingsData Data { get { if (_data == null) Load(); return _data; } }
        public static event Action Changed;
        private static string FilePath => Path.Combine(Application.persistentDataPath, "settings.json");

        public static void Load()
        {
            _data = new SettingsData();
            try { if (File.Exists(FilePath)) JsonUtility.FromJsonOverwrite(File.ReadAllText(FilePath), _data); }
            catch (Exception e) { Debug.LogWarning("[Siaga] settings.json rusak: " + e.Message); }
            Apply();
        }

        public static void Save() { try { File.WriteAllText(FilePath, JsonUtility.ToJson(_data, true)); } catch (Exception e) { Debug.LogWarning(e.Message); } Apply(); }

        public static void Apply()
        {
            if (_data == null) return;
            AudioListener.volume = Mathf.Clamp01(_data.master);
            int q = Mathf.Clamp(_data.quality, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
            if (QualitySettings.GetQualityLevel() != q) QualitySettings.SetQualityLevel(q, true);
            Changed?.Invoke();
        }
    }
}
