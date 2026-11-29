using SiagaBencana.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace SiagaBencana.Gameplay
{
    /// <summary>Kamera top-down mengikuti pemain (smoothing), dengan impulse shake, getaran kontinu (gempa/panik), dan zoom sinematik saat keputusan.</summary>
    public class CameraRig : MonoBehaviour
    {
        public static CameraRig Instance { get; private set; }
        public Camera Cam { get; private set; }
        public Transform Target;
        private CameraCfg _cfg; private float _impulse, _impulseDur, _impulseT, _continuous, _zoom;
        private Vector3 _smooth;

        public static CameraRig Create(CameraCfg cfg, Transform target, Color clear)
        {
            var existing = Camera.main;
            GameObject go = existing != null ? existing.gameObject : new GameObject("Main Camera");
            go.tag = "MainCamera";
            var cam = go.GetComponent<Camera>() ?? go.AddComponent<Camera>();
            if (go.GetComponent<AudioListener>() == null) go.AddComponent<AudioListener>();
            var rig = go.GetComponent<CameraRig>() ?? go.AddComponent<CameraRig>();
            rig._cfg = cfg; rig.Cam = cam; rig.Target = target;
            cam.fieldOfView = cfg.fov; cam.nearClipPlane = 0.3f; cam.farClipPlane = 140f;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = clear; cam.allowHDR = true;
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true; data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.renderShadows = true;
            Instance = rig; return rig;
        }

        public void Shake(float amplitude, float duration) { if (amplitude > _impulse) { _impulse = amplitude; _impulseDur = Mathf.Max(0.05f, duration); _impulseT = 0f; } }
        public void SetContinuousShake(float amp) { _continuous = amp; }
        public void SetDecisionZoom(bool on) { _zoom = on ? 1f : 0f; }

        private float _zoomCur;
        private void LateUpdate()
        {
            if (Target == null || _cfg == null) return;
            float dt = Time.unscaledDeltaTime;
            Quaternion rot = Quaternion.Euler(_cfg.pitch, 0f, 0f);
            Vector3 focus = Target.position + Vector3.up * 0.8f;
            _smooth = Vector3.Lerp(_smooth == Vector3.zero ? focus : _smooth, focus, 1f - Mathf.Exp(-_cfg.follow * dt));
            Vector3 pos = _smooth - rot * Vector3.forward * _cfg.distance;
            bool shakeOn = SettingsService.Data.cameraShake;
            if (shakeOn)
            {
                float amp = _continuous;
                if (_impulse > 0f) { _impulseT += dt; float k = 1f - Mathf.Clamp01(_impulseT / _impulseDur); amp += _impulse * k; if (_impulseT >= _impulseDur) _impulse = 0f; }
                amp *= _cfg.shakeScale;
                if (amp > 0.0001f)
                {
                    float t = Time.unscaledTime * 38f;
                    pos += new Vector3(Mathf.PerlinNoise(t, 0.3f) - 0.5f, Mathf.PerlinNoise(0.7f, t) - 0.5f, Mathf.PerlinNoise(t, t) - 0.5f) * amp * 2f;
                }
            }
            transform.SetPositionAndRotation(pos, rot);
            _zoomCur = Mathf.MoveTowards(_zoomCur, _zoom, dt * 2.5f);
            Cam.fieldOfView = Mathf.Lerp(_cfg.fov, _cfg.decisionFov, Ease.InOutSine(_zoomCur));
        }
    }
}
