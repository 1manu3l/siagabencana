using System.Collections.Generic;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    public enum VfxType { Dust, Debris, Splash, Sparks, GlassShards, Ash }

    /// <summary>Kumpulan ParticleSystem persisten (pooling): satu sistem per jenis, di-Emit pada posisi tertentu. Tanpa alokasi saat runtime.</summary>
    public class VfxHub : MonoBehaviour
    {
        public static VfxHub Instance { get; private set; }
        private readonly Dictionary<VfxType, ParticleSystem> _sys = new Dictionary<VfxType, ParticleSystem>();
        private ParticleSystem _ambientDust, _rain; private Transform _rainFollow;

        private void Awake()
        {
            Instance = this;
            Create(VfxType.Dust, new Color(0.8f, 0.72f, 0.6f, 0.5f), false, 1.6f, 0.9f, 3f, 0.05f, 1.2f);
            Create(VfxType.Debris, new Color(0.45f, 0.38f, 0.33f, 1f), false, 0.12f, 1.2f, 4f, 1.6f, 6f);
            Create(VfxType.Splash, new Color(0.85f, 0.95f, 1f, 0.7f), false, 0.35f, 0.6f, 3f, 1.4f, 1.2f);
            Create(VfxType.Sparks, new Color(1f, 0.85f, 0.4f, 1f), true, 0.08f, 0.35f, 6f, 1f, 3f);
            Create(VfxType.GlassShards, new Color(0.8f, 0.95f, 1f, 0.9f), true, 0.1f, 0.9f, 5f, 1.5f, 4f);
            Create(VfxType.Ash, new Color(0.35f, 0.35f, 0.38f, 0.6f), false, 1.0f, 3f, 1f, 0f, 1f);
            _ambientDust = MakeAmbient("AmbientDust", new Color(0.85f, 0.78f, 0.65f, 0.35f), 0.4f, 3f, new Vector3(18, 5, 14), 28f, 0.12f, false);
            _rain = MakeAmbient("Rain", new Color(0.75f, 0.85f, 1f, 0.55f), 0.07f, 0.9f, new Vector3(28, 0.5f, 22), 220f, -22f, true);
            _ambientDust.Stop(); _rain.Stop();
        }

        private ParticleSystem Base(string name, Color c, bool additive, float soft)
        {
            var go = new GameObject("VFX_" + name); go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var r = go.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = MaterialLibrary.Particle(c, additive, soft); r.renderMode = ParticleSystemRenderMode.Billboard;
            return ps;
        }

        private void Create(VfxType t, Color c, bool additive, float size, float life, float speed, float gravity, float spread)
        {
            var ps = Base(t.ToString(), c, additive, 1.4f);
            var m = ps.main; m.loop = false; m.playOnAwake = false; m.startColor = c; m.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size * 1.4f);
            m.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.6f, life); m.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.3f, speed);
            m.gravityModifier = gravity; m.maxParticles = 600; m.simulationSpace = ParticleSystemSimulationSpace.World;
            var e = ps.emission; e.enabled = false;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.2f * spread * 0.2f;
            var col = ps.colorOverLifetime; col.enabled = true;
            var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) });
            col.color = g;
            _sys[t] = ps;
        }

        private ParticleSystem MakeAmbient(string name, Color c, float size, float life, Vector3 box, float rate, float gravity, bool stretch)
        {
            var ps = Base(name, c, false, stretch ? 3f : 1.5f);
            var m = ps.main; m.loop = true; m.startColor = c; m.startSize = size; m.startLifetime = life; m.startSpeed = 0f; m.gravityModifier = gravity < 0 ? -gravity / 9.81f : 0f;
            m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 1500;
            var e = ps.emission; e.rateOverTime = rate;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = box;
            var r = ps.GetComponent<ParticleSystemRenderer>();
            if (stretch) { r.renderMode = ParticleSystemRenderMode.Stretch; r.lengthScale = 6f; r.velocityScale = 0.02f; }
            if (!stretch) { var v = ps.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World; v.x = new ParticleSystem.MinMaxCurve(-0.3f, 0.3f); v.y = new ParticleSystem.MinMaxCurve(-0.15f, 0.1f); v.z = new ParticleSystem.MinMaxCurve(-0.3f, 0.3f); }
            return ps;
        }

        public void Emit(VfxType t, Vector3 pos, int count)
        {
            if (!_sys.TryGetValue(t, out var ps)) return;
            ps.transform.position = pos; ps.Emit(count);
        }

        public void SetDustAmbient(bool on, Transform follow) { if (on) { if (!_ambientDust.isPlaying) _ambientDust.Play(); } else _ambientDust.Stop(); _dustFollow = follow; }
        private Transform _dustFollow;
        public void SetRain(bool on, Transform follow) { _rainFollow = follow; if (on) { if (!_rain.isPlaying) _rain.Play(); } else _rain.Stop(); }

        private void LateUpdate()
        {
            if (_rainFollow != null) _rain.transform.position = _rainFollow.position + new Vector3(0, 11f, 2f);
            if (_dustFollow != null) _ambientDust.transform.position = _dustFollow.position + new Vector3(0, 2.5f, 0);
        }
    }
}
