using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SiagaBencana.Core
{
    /// <summary>Singleton 1 dari 3: state game, konfigurasi, level terpilih, perpindahan scene.</summary>
    public class GameManager : MonoBehaviour
    {
        private static GameManager _instance;
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<GameManager>();
                    if (_instance == null) { var go = new GameObject("GameManager"); _instance = go.AddComponent<GameManager>(); }
                }
                return _instance;
            }
        }

        public GameConfig Config { get; private set; }
        public StateMachine<GameState> State { get; private set; }
        public int SelectedLevelId { get; set; } = 1;
        public string SelectedMode { get; set; } = "normal";

        /// <summary>Dipasang oleh ScreenFader (UI) agar transisi scene halus.</summary>
        public static Action<string, Action> TransitionHandler;

        private void Awake()
        {
            if (_instance != null && _instance != this) { Destroy(gameObject); return; }
            _instance = this;
            DontDestroyOnLoad(gameObject);
            Config = GameConfig.Load();
            SettingsService.Load();
            State = new StateMachine<GameState>(GameState.Boot);
            State.Changed += (a, b) => EventBus.Publish(new GameStateChanged { From = a, To = b });
            Application.targetFrameRate = 60;
        }

        public void SetState(GameState s) { State.Change(s); }

        public void LoadScene(string sceneName)
        {
            Time.timeScale = 1f;
            if (TransitionHandler != null) TransitionHandler(sceneName, () => SceneManager.LoadScene(sceneName));
            else SceneManager.LoadScene(sceneName);
        }

        public void LoadLevel(int levelId)
        {
            SelectedLevelId = levelId;
            LoadScene(SceneNames.ForLevel(levelId));
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
