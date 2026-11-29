using System.Collections.Generic;
using UnityEngine;

namespace SiagaBencana.Core
{
    public enum MusicPhase { None, Preparation, Disaster, Debrief }

    /// <summary>Singleton 2 dari 3: SFX 2D/3D, loop ambience, musik adaptif per fase (crossfade lapisan).</summary>
    public class AudioManager : MonoBehaviour
    {
        private static AudioManager _instance;
        public static AudioManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<AudioManager>();
                    if (_instance == null) { var go = new GameObject("AudioManager"); _instance = go.AddComponent<AudioManager>(); }
                }
                return _instance;
            }
        }

        private readonly Dictionary<Sfx, AudioClip> _sfx = new Dictionary<Sfx, AudioClip>();
        private readonly Dictionary<LoopSfx, AudioSource> _loops = new Dictionary<LoopSfx, AudioSource>();
        private readonly Dictionary<LoopSfx, float> _loopTarget = new Dictionary<LoopSfx, float>();
        private AudioSource[] _music;
        private float[] _musicTarget = new float[3];
        private AudioSource _oneShot;
        private readonly List<AudioSource> _spatialPool = new List<AudioSource>();

        private void Awake()
        {
            if (_instance != null && _instance != this) { Destroy(gameObject); return; }
            _instance = this; DontDestroyOnLoad(gameObject);
            _oneShot = gameObject.AddComponent<AudioSource>(); _oneShot.playOnAwake = false;
            foreach (Sfx s in System.Enum.GetValues(typeof(Sfx))) _sfx[s] = ProcAudio.BuildSfx(s);
            foreach (LoopSfx l in System.Enum.GetValues(typeof(LoopSfx)))
            {
                var src = gameObject.AddComponent<AudioSource>();
                src.clip = ProcAudio.BuildLoop(l); src.loop = true; src.volume = 0f; src.playOnAwake = false; src.Play();
                _loops[l] = src; _loopTarget[l] = 0f;
            }
            _music = new AudioSource[3];
            for (int i = 0; i < 3; i++)
            {
                var m = gameObject.AddComponent<AudioSource>();
                m.clip = ProcAudio.BuildMusic(i); m.loop = true; m.volume = 0f; m.playOnAwake = false; m.Play();
                _music[i] = m;
            }
        }

        public float SfxVolume => SettingsService.Data.sfx;
        public float MusicVolume => SettingsService.Data.music;

        public void Play(Sfx s, float vol = 1f, float pitch = 1f)
        {
            if (!_sfx.TryGetValue(s, out var c)) return;
            _oneShot.pitch = pitch;
            _oneShot.PlayOneShot(c, vol * SfxVolume);
        }

        /// <summary>SFX spasial 3D (langkah NPC, kaca pecah, percikan).</summary>
        public void PlayAt(Sfx s, Vector3 pos, float vol = 1f, float pitch = 1f)
        {
            if (!_sfx.TryGetValue(s, out var c)) return;
            AudioSource src = null;
            for (int i = 0; i < _spatialPool.Count; i++) if (!_spatialPool[i].isPlaying) { src = _spatialPool[i]; break; }
            if (src == null && _spatialPool.Count < 12)
            {
                var go = new GameObject("SpatialSfx"); go.transform.SetParent(transform);
                src = go.AddComponent<AudioSource>(); src.spatialBlend = 1f; src.minDistance = 2f; src.maxDistance = 30f; src.rolloffMode = AudioRolloffMode.Linear;
                _spatialPool.Add(src);
            }
            if (src == null) return;
            src.transform.position = pos; src.clip = c; src.pitch = pitch; src.volume = vol * SfxVolume; src.Play();
        }

        public void SetLoop(LoopSfx l, float volume01) { _loopTarget[l] = Mathf.Clamp01(volume01); }

        public void SetMusicPhase(MusicPhase p)
        {
            _musicTarget[0] = p == MusicPhase.Preparation ? 1f : 0f;
            _musicTarget[1] = p == MusicPhase.Disaster ? 1f : 0f;
            _musicTarget[2] = p == MusicPhase.Debrief ? 1f : 0f;
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            foreach (var kv in _loops) kv.Value.volume = Mathf.MoveTowards(kv.Value.volume, _loopTarget[kv.Key] * SfxVolume * 0.6f, dt * 1.2f);
            for (int i = 0; i < 3; i++) _music[i].volume = Mathf.MoveTowards(_music[i].volume, _musicTarget[i] * MusicVolume * 0.5f, dt * 0.6f);
        }
    }
}
