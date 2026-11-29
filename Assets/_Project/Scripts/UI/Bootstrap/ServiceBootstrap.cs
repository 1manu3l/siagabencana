using SiagaBencana.Core;
using SiagaBencana.Data;
using UnityEngine;

namespace SiagaBencana.UI
{
    /// <summary>Memastikan singleton (GameManager, DatabaseManager, AudioManager) dan ScreenFader ada, di scene mana pun game dimulai.</summary>
    public static class ServiceBootstrap
    {
        public static void Ensure()
        {
            var gm = GameManager.Instance; var db = DatabaseManager.Instance; var au = AudioManager.Instance;
            ScreenFader.Ensure();
            if (Camera.main == null && Object.FindFirstObjectByType<Camera>() == null)
            {
                var go = new GameObject("MenuCamera"); go.tag = "MainCamera"; var c = go.AddComponent<Camera>(); c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = UiTheme.Bg; go.AddComponent<AudioListener>();
            }
        }
    }
}
