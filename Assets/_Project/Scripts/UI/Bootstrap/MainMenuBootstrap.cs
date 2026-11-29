using SiagaBencana.Core;
using UnityEngine;

namespace SiagaBencana.UI
{
    public class MainMenuBootstrap : MonoBehaviour
    {
        private void Start()
        {
            var dio = MenuDiorama.Create();            // latar kota 3D + Kak Siaga 3D (membuat kamera)
            ServiceBootstrap.Ensure();
            GameManager.Instance.SetState(GameState.MainMenu);
            MainMenuView.Build(UiKit.CreateCanvas("MenuCanvas", 10), dio);
        }
    }
}
