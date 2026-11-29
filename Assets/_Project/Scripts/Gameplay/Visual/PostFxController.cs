using SiagaBencana.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SiagaBencana.Gameplay
{
    public enum GradeStyle { Menu, Gempa, Banjir, Malam }

    /// <summary>Post-processing URP runtime: bloom halus, color grading per bencana, vignette dinamis (panik/HP), DoF ringan, aberasi saat terluka.</summary>
    public class PostFxController : MonoBehaviour
    {
        public static PostFxController Instance { get; private set; }
        private Volume _vol; private Bloom _bloom; private Vignette _vig; private ColorAdjustments _col; private Tonemapping _tone; private DepthOfField _dof; private ChromaticAberration _ca;
        private float _baseVig = 0.22f, _panic, _hurt, _decision, _hpLow;

        public static PostFxController Create(GradeStyle style)
        {
            var go = new GameObject("PostFX"); var p = go.AddComponent<PostFxController>(); p.Init(style); Instance = p; return p;
        }

        private void Init(GradeStyle style)
        {
            _vol = gameObject.AddComponent<Volume>(); _vol.isGlobal = true; _vol.priority = 10;
            var prof = ScriptableObject.CreateInstance<VolumeProfile>();
            _bloom = prof.Add<Bloom>(true); _vig = prof.Add<Vignette>(true); _col = prof.Add<ColorAdjustments>(true);
            _tone = prof.Add<Tonemapping>(true); _dof = prof.Add<DepthOfField>(true); _ca = prof.Add<ChromaticAberration>(true);
            _bloom.threshold.Override(0.95f); _bloom.intensity.Override(0.35f); _bloom.scatter.Override(0.6f);
            _tone.mode.Override(TonemappingMode.ACES);
            _vig.color.Override(new Color(0.08f, 0.04f, 0.04f)); _vig.smoothness.Override(0.6f); _vig.intensity.Override(_baseVig);
            _dof.mode.Override(DepthOfFieldMode.Gaussian); _dof.gaussianStart.Override(30f); _dof.gaussianEnd.Override(60f); _dof.gaussianMaxRadius.Override(1.2f);
            _ca.intensity.Override(0f);
            switch (style)
            {
                case GradeStyle.Gempa: _col.colorFilter.Override(new Color(1f, 0.93f, 0.84f)); _col.saturation.Override(8f); _col.contrast.Override(12f); _col.postExposure.Override(0.1f); break;
                case GradeStyle.Banjir: _col.colorFilter.Override(new Color(0.84f, 0.95f, 1f)); _col.saturation.Override(-6f); _col.contrast.Override(14f); _col.postExposure.Override(-0.1f); break;
                case GradeStyle.Malam: _col.colorFilter.Override(new Color(0.7f, 0.82f, 1f)); _col.saturation.Override(-14f); _col.contrast.Override(20f); _col.postExposure.Override(-0.35f); _baseVig = 0.32f; break;
                default: _col.colorFilter.Override(new Color(1f, 0.96f, 0.9f)); _col.saturation.Override(10f); _col.contrast.Override(8f); break;
            }
            _vol.sharedProfile = prof;
        }

        public void SetPanic(float panic01) { _panic = panic01; }
        public void SetLowHp(float low01) { _hpLow = low01; }
        public void Hurt(float strength) { _hurt = Mathf.Max(_hurt, strength); }
        public void SetDecision(bool on) { _decision = on ? 1f : 0f; }

        private void Update()
        {
            bool fx = SettingsService.Data.screenFx;
            _hurt = Mathf.MoveTowards(_hurt, 0f, Time.unscaledDeltaTime * 1.5f);
            float v = _baseVig + (fx ? _panic * 0.3f + _hpLow * 0.2f + _decision * 0.12f : 0f);
            _vig.intensity.value = Mathf.Lerp(_vig.intensity.value, v, Time.unscaledDeltaTime * 6f);
            _vig.color.value = Color.Lerp(new Color(0.08f, 0.04f, 0.04f), new Color(0.5f, 0.05f, 0.05f), Mathf.Max(_hurt, _hpLow * 0.6f));
            _ca.intensity.value = fx ? _hurt * 0.6f + _panic * 0.15f : 0f;
        }
    }
}
