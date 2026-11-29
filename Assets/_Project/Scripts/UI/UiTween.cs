using System;
using System.Collections;
using UnityEngine;

namespace SiagaBencana.UI
{
    /// <summary>Tween ringan berbasis coroutine (waktu tak berskala) sebagai pengganti DOTween.</summary>
    public class UiTween : MonoBehaviour
    {
        private static UiTween _i;
        private static UiTween I { get { if (_i == null) { var go = new GameObject("UiTween"); DontDestroyOnLoad(go); _i = go.AddComponent<UiTween>(); } return _i; } }

        public static void Run(IEnumerator e) { I.StartCoroutine(e); }

        public static void Fade(CanvasGroup g, float to, float dur, Action done = null) { if (g != null) Run(FadeR(g, to, dur, done)); }
        private static IEnumerator FadeR(CanvasGroup g, float to, float dur, Action done)
        {
            float from = g.alpha, t = 0f;
            while (t < dur && g != null) { t += Time.unscaledDeltaTime; g.alpha = Mathf.Lerp(from, to, Core.Ease.OutCubic(t / dur)); yield return null; }
            if (g != null) g.alpha = to; done?.Invoke();
        }

        public static void Pop(Transform tr, float dur = 0.45f, float delay = 0f) { if (tr != null) Run(PopR(tr, dur, delay)); }
        private static IEnumerator PopR(Transform tr, float dur, float delay)
        {
            tr.localScale = Vector3.zero; float t = -delay;
            while (t < dur && tr != null) { t += Time.unscaledDeltaTime; tr.localScale = Vector3.one * (t < 0 ? 0f : Core.Ease.OutBack(t / dur)); yield return null; }
            if (tr != null) tr.localScale = Vector3.one;
        }

        public static void Slide(RectTransform rt, Vector2 from, Vector2 to, float dur, float delay = 0f) { if (rt != null) Run(SlideR(rt, from, to, dur, delay)); }
        private static IEnumerator SlideR(RectTransform rt, Vector2 from, Vector2 to, float dur, float delay)
        {
            rt.anchoredPosition = from; float t = -delay;
            while (t < dur && rt != null) { t += Time.unscaledDeltaTime; rt.anchoredPosition = Vector2.LerpUnclamped(from, to, t < 0 ? 0f : Core.Ease.OutCubic(t / dur)); yield return null; }
            if (rt != null) rt.anchoredPosition = to;
        }

        public static void Count(Action<int> set, int from, int to, float dur, float delay = 0f, Action done = null) { Run(CountR(set, from, to, dur, delay, done)); }
        private static IEnumerator CountR(Action<int> set, int from, int to, float dur, float delay, Action done)
        {
            float t = -delay; while (t < 0) { t += Time.unscaledDeltaTime; yield return null; }
            t = 0; while (t < dur) { t += Time.unscaledDeltaTime; set(Mathf.RoundToInt(Mathf.Lerp(from, to, Core.Ease.OutCubic(t / dur)))); yield return null; }
            set(to); done?.Invoke();
        }

        public static void Delay(float sec, Action a) { Run(DelayR(sec, a)); }
        private static IEnumerator DelayR(float sec, Action a) { float t = 0; while (t < sec) { t += Time.unscaledDeltaTime; yield return null; } a?.Invoke(); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Init() { _i = null; }
    }
}
