using System;
using System.IO;
using UnityEngine;

namespace SiagaBencana.Data
{
    /// <summary>
    /// Singleton 3 dari 3. Alur: JSON seed -> Seeder -> store -> Repository.
    /// CATATAN: penyimpanan fisik memakai siaga_save.json (bukan SQLite) karena sqlite-net/native sqlite3
    /// tidak dapat dibundel dari lingkungan pembuatan. Skema 17 tabel dan antarmuka Repository dipertahankan,
    /// sehingga penggantian ke SQLite hanya menyentuh kelas ini (lihat Docs/GDD_CELAH.md #18).
    /// </summary>
    public class DatabaseManager : MonoBehaviour
    {
        private static DatabaseManager _instance;
        public static DatabaseManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<DatabaseManager>();
                    if (_instance == null) { var go = new GameObject("DatabaseManager"); _instance = go.AddComponent<DatabaseManager>(); }
                }
                return _instance;
            }
        }

        public ContentStore Content { get; private set; }
        public SaveFile Save { get; private set; }
        public ContentRepository Contents { get; private set; }
        public PlayerRepository Players { get; private set; }
        public ProgressRepository Progress { get; private set; }
        public SessionRepository Sessions { get; private set; }
        public BadgeRepository Badges { get; private set; }
        public EncyclopediaRepository Encyclopedia { get; private set; }

        private string SavePath => Path.Combine(Application.persistentDataPath, "siaga_save.json");

        private void Awake()
        {
            if (_instance != null && _instance != this) { Destroy(gameObject); return; }
            _instance = this; DontDestroyOnLoad(gameObject);
            Content = Seeder.Seed();
            LoadSave();
            Contents = new ContentRepository(this);
            Players = new PlayerRepository(this);
            Progress = new ProgressRepository(this);
            Sessions = new SessionRepository(this);
            Badges = new BadgeRepository(this);
            Encyclopedia = new EncyclopediaRepository(this);
            Players.GetOrCreateLocalPlayer();
        }

        private void LoadSave()
        {
            Save = new SaveFile();
            try { if (File.Exists(SavePath)) JsonUtility.FromJsonOverwrite(File.ReadAllText(SavePath), Save); }
            catch (Exception e) { Debug.LogWarning("[Siaga] Save rusak, memulai baru: " + e.Message); Save = new SaveFile(); }
        }

        public void Flush()
        {
            try
            {
                var tmp = SavePath + ".tmp";
                File.WriteAllText(tmp, JsonUtility.ToJson(Save));
                if (File.Exists(SavePath)) File.Delete(SavePath);
                File.Move(tmp, SavePath);
            }
            catch (Exception e) { Debug.LogError("[Siaga] Gagal menyimpan: " + e.Message); }
        }

        public void ResetProgress() { Save = new SaveFile(); Flush(); Players.GetOrCreateLocalPlayer(); }
    }
}
