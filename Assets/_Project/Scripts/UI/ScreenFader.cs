using System;
using SiagaBencana.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SiagaBencana.UI
{
    /// <summary>Transisi antar layar: fade hitam persisten.</summary>
    public class ScreenFader : MonoBehaviour
    {
        private static ScreenFader _i; private CanvasGroup _g; private bool _busy;
        public static void Ensure()
        {
            if (_i != null) return;
            var c = UiKit.CreateCanvas("ScreenFader", 5000); c.gameObject.AddComponent<ScreenFader>();
        }
        private void Awake()
        {
            _i = this; DontDestroyOnLoad(gameObject);
            var im = UiKit.Img(transform, "Black", null, Color.black); im.raycastTarget = true;
            _g = im.gameObject.AddComponent<CanvasGroup>(); _g.alpha = 1f; _g.blocksRaycasts = false;
            GameManager.TransitionHandler = Go;
            UiTween.Fade(_g, 0f, 0.5f);
        }
        private void OnDestroy() { if (_i == this) _i = null; }
        private void Go(string scene, Action load)
        {
            if (_busy) return; _busy = true; _g.blocksRaycasts = true;
            UiTween.Fade(_g, 1f, 0.3f, () => { load(); _busy = false; UiTween.Delay(0.15f, () => { _g.blocksRaycasts = false; UiTween.Fade(_g, 0f, 0.45f); }); });
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Init() { _i = null; }
    }
}
