using SiagaBencana.Core;
using UnityEngine;

namespace SiagaBencana.UI
{
    public class LevelSelectBootstrap : MonoBehaviour
    {
        private void Start() { ServiceBootstrap.Ensure(); GameManager.Instance.SetState(GameState.LevelSelect); MenuScreens.BuildLevelSelect(UiKit.CreateCanvas("LevelSelectCanvas", 10)); }
    }
}
