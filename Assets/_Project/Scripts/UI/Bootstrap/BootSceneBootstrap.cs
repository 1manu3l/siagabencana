using SiagaBencana.Core;
using UnityEngine;

namespace SiagaBencana.UI
{
    public class BootSceneBootstrap : MonoBehaviour
    {
        private void Start()
        {
            ServiceBootstrap.Ensure();
            var c = UiKit.CreateCanvas("BootCanvas", 10);
            UiKit.Img(c.transform, "Bg", null, UiTheme.Bg);
            var t = UiKit.Label(c.transform, "SIAGA BENCANA", 110, UiTheme.Text, TMPro.TextAlignmentOptions.Center, true, "Text", true); t.characterSpacing = 10;   // wordmark/branding: dikecualikan dari ukuran seragam
            var s = UiKit.Label(c.transform, "Simulasi keputusan saat gempa dan banjir", 32, UiTheme.Muted, TMPro.TextAlignmentOptions.Center, false, "Text", true); s.rectTransform.offsetMax = new Vector2(0, -200);
            var cg = c.gameObject.AddComponent<CanvasGroup>(); cg.alpha = 0f; UiTween.Fade(cg, 1f, 0.8f);
            GameManager.Instance.SetState(GameState.Boot);
            UiTween.Delay(2.2f, () => { GameManager.Instance.SetState(GameState.MainMenu); GameManager.Instance.LoadScene(SceneNames.MainMenu); });
        }
    }
}
