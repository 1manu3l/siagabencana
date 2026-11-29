using SiagaBencana.Core;
using SiagaBencana.Gameplay;
using UnityEngine;

namespace SiagaBencana.UI
{
    /// <summary>Bootstrap scene level: membangun level, lalu seluruh UI level (Persiapan, HUD, Keputusan, Jeda/Tas, Debrief).</summary>
    public class LevelSceneBootstrap : MonoBehaviour
    {
        public int levelId = 1;
        private void Start()
        {
            ServiceBootstrap.Ensure();
            var gm = GameManager.Instance; gm.SelectedLevelId = levelId;
            var lm = LevelSetup.Run(levelId, gm.SelectedMode);
            var canvas = UiKit.CreateCanvas("LevelCanvas", 10);
            HudScreen.Create(canvas, lm);
            DecisionDialog.Create(canvas, lm);
            InGameOverlays.Create(canvas, lm);
            DebriefScreen.Create(canvas, lm);
            PreparationScreen.Show(canvas, lm);
        }
    }
}
