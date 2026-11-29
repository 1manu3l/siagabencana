using SiagaBencana.Core;
using SiagaBencana.Gameplay;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SiagaBencana.UI
{
    public enum Mood { Wave, Cheer, Point, Sad }

    public class CloudDrift : MonoBehaviour
    {
        public float Speed = 0.5f; public float Range = 110f;
        private void Update() { var p = transform.position; p.x += Speed * Time.deltaTime; if (p.x > Range) p.x = -Range; transform.position = p; }
    }

    public class CarMover : MonoBehaviour
    {
        public float Speed = 3f; public float Range = 70f;
        private void Update() { var p = transform.position; p.x += Speed * Time.deltaTime; if (p.x > Range) p.x = -Range; if (p.x < -Range) p.x = Range; transform.position = p; }
    }

    /// <summary>Animasi Kak Siaga 3D: napas, kedip, melambai, bersorak, menunjuk, sedih. Memakai waktu tak berskala.</summary>
    public class MascotAnimator : MonoBehaviour
    {
        public CharacterRig Rig; private Mood _mood = Mood.Wave; private float _moodT, _blinkT = 2f, _blink, _rZ = 15f, _lZ = -15f, _tilt, _jump;

        public void Set(Mood m, float duration) { _mood = m; _moodT = duration; }

        private void Update()
        {
            if (Rig == null) return;
            float t = Time.unscaledTime, dt = Time.unscaledDeltaTime;
            if (_moodT > 0f) { _moodT -= dt; if (_moodT <= 0f) _mood = Mood.Wave; }
            float rZ = 150f + Mathf.Sin(t * 7f) * 22f, lZ = -14f, tilt = 6f, jump = 0f, mouthW = 1f;
            switch (_mood)
            {
                case Mood.Cheer: rZ = 160f + Mathf.Sin(t * 10f) * 8f; lZ = -160f - Mathf.Sin(t * 10f) * 8f; tilt = 0f; jump = Mathf.Abs(Mathf.Sin(t * 6f)) * 0.16f; mouthW = 1.25f; break;
                case Mood.Point: rZ = 96f; lZ = -12f; tilt = -9f; break;
                case Mood.Sad: rZ = 140f + Mathf.Sin(t * 3f) * 10f; tilt = -11f; mouthW = 0.6f; break;
            }
            float k = 1f - Mathf.Exp(-10f * dt);
            _rZ = Mathf.Lerp(_rZ, rZ, k); _lZ = Mathf.Lerp(_lZ, lZ, k); _tilt = Mathf.Lerp(_tilt, tilt, k); _jump = Mathf.Lerp(_jump, jump, k);
            Rig.RArm.localRotation = Quaternion.Euler(0, 0, _rZ); Rig.LArm.localRotation = Quaternion.Euler(0, 0, _lZ);
            Rig.Body.localPosition = new Vector3(0, _jump + Mathf.Sin(t * 2f) * 0.012f, 0);
            Rig.Head.localRotation = Quaternion.Euler(Mathf.Sin(t * 1.3f) * 2f, Mathf.Sin(t * 0.7f) * 5f, _tilt);
            if (Rig.Mouth != null) Rig.Mouth.localScale = new Vector3(mouthW, Mathf.Lerp(Rig.Mouth.localScale.y, _mood == Mood.Sad ? 0.5f : 1f, k), 1f);
            _blinkT -= dt; if (_blinkT < 0f) { _blink = 0.12f; _blinkT = Random.Range(2.5f, 5f); }
            float ey = _blink > 0f ? 0.1f : 1f; _blink -= dt;
            if (Rig.EyeL != null) { Rig.EyeL.localScale = new Vector3(1, ey, 1); Rig.EyeR.localScale = new Vector3(1, ey, 1); }
        }
    }

    /// <summary>
    /// Latar Main Menu 3D: kota stylized (rumah, gedung, jalan, mobil, ambulans, titik kumpul, awan, bukit), Kak Siaga 3D, pencahayaan dan post-FX.
    /// Konstanta framing di bagian atas dapat disetel (MascotViewportX, CamDistance).
    /// </summary>
    public class MenuDiorama : MonoBehaviour
    {
        public const float MascotViewportX = 0.73f, CamDistance = 6.0f, CamHeight = 1.25f, Fov = 34f;
        public static MenuDiorama Instance { get; private set; }
        public Camera Cam { get; private set; }
        private MascotAnimator _mascot; private Transform _mascotRoot; private LevelBuilder _b;

        private static Vector3 V(float x, float y, float z) { return new Vector3(x, y, z); }

        public static MenuDiorama Create()
        {
            var go = new GameObject("MenuDiorama"); var d = go.AddComponent<MenuDiorama>(); Instance = d; d.Build(); return d;
        }

        public Vector3 HeadScreenPoint() { return Cam != null ? Cam.WorldToScreenPoint(_mascotRoot.position + Vector3.up * 1.85f) : new Vector3(Screen.width * MascotViewportX, Screen.height * 0.6f, 0); }
        public void React(Mood m, float duration) { if (_mascot != null) _mascot.Set(m, duration); }

        private void Build()
        {
            var cgo = Camera.main != null ? Camera.main.gameObject : new GameObject("Main Camera"); cgo.tag = "MainCamera";
            Cam = cgo.GetComponent<Camera>(); if (Cam == null) Cam = cgo.AddComponent<Camera>();
            if (cgo.GetComponent<AudioListener>() == null) cgo.AddComponent<AudioListener>();
            Cam.fieldOfView = Fov; Cam.nearClipPlane = 0.3f; Cam.farClipPlane = 400f; Cam.clearFlags = CameraClearFlags.SolidColor; Cam.backgroundColor = new Color(0.56f, 0.84f, 0.9f); Cam.allowHDR = true;
            var data = Cam.GetUniversalAdditionalCameraData(); data.renderPostProcessing = true; data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;

            // pencahayaan dan atmosfer
            var sunGo = new GameObject("Sun"); sunGo.transform.SetParent(transform, false); var sun = sunGo.AddComponent<Light>(); sun.type = LightType.Directional; sun.shadows = LightShadows.Soft; sun.shadowStrength = 0.8f;
            sun.color = new Color(1f, 0.94f, 0.82f); sun.intensity = 1.25f; sunGo.transform.rotation = Quaternion.Euler(42f, 28f, 0f);
            RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = new Color(0.62f, 0.82f, 0.92f); RenderSettings.ambientEquatorColor = new Color(0.62f, 0.62f, 0.55f); RenderSettings.ambientGroundColor = new Color(0.32f, 0.38f, 0.3f);
            RenderSettings.skybox = null; RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogColor = new Color(0.62f, 0.88f, 0.9f); RenderSettings.fogDensity = 0.0075f;
            PostFxController.Create(GradeStyle.Menu);
            var vfx = new GameObject("VfxHub").AddComponent<VfxHub>(); vfx.transform.SetParent(transform, false); vfx.SetDustAmbient(true, Cam.transform);

            _b = new LevelBuilder(transform, null);
            BuildEnvironment();
            BuildMascot();
            PlaceCamera(0f);
        }

        // ---------- lingkungan ----------
        private void House(float x, float z, float w, float d, float h, Color wall, Color roof)
        {
            _b.Box(V(x, h * 0.5f, z), V(w, h, d), wall, 0.14f, false, null, "House");
            float a = 26f, run = d * 0.5f, L = run / Mathf.Cos(a * Mathf.Deg2Rad) + 0.25f, rise = run * Mathf.Tan(a * Mathf.Deg2Rad);
            _b.Box(V(x, h + rise * 0.5f, z - run * 0.5f), V(w + 0.5f, 0.18f, L), roof, 0.04f, false, null, "RoofF", false, Quaternion.Euler(-a, 0, 0));
            _b.Box(V(x, h + rise * 0.5f, z + run * 0.5f), V(w + 0.5f, 0.18f, L), roof * 0.9f, 0.04f, false, null, "RoofB", false, Quaternion.Euler(a, 0, 0));
            int n = Mathf.Max(2, Mathf.RoundToInt(w / 2.2f)); Color glass = new Color(1f, 0.92f, 0.6f);
            for (int i = 0; i < n; i++) _b.Box(V(x - w * 0.5f + (i + 0.5f) * w / n, h * 0.58f, z - d * 0.5f - 0.03f), V(0.85f, 0.95f, 0.06f), glass, 0.03f, false, null, "Window", false, null, new Color(0.9f, 0.7f, 0.25f) * 0.55f);
            _b.Box(V(x, 0.9f, z - d * 0.5f - 0.04f), V(0.95f, 1.8f, 0.08f), Palette.Wood, 0.04f, false, null, "Door");
        }

        private void Block(float x, float z, float w, float d, float h, Color c)
        {
            _b.Box(V(x, h * 0.5f, z), V(w, h, d), c, 0.2f, false, null, "Block");
            for (int fl = 0; fl < Mathf.FloorToInt(h / 2.4f); fl++) for (int i = 0; i < Mathf.Max(2, Mathf.FloorToInt(w / 2f)); i++)
                    _b.Box(V(x - w * 0.5f + (i + 0.5f) * (w / Mathf.Max(2, Mathf.FloorToInt(w / 2f))), 1.6f + fl * 2.4f, z - d * 0.5f - 0.03f), V(0.9f, 1.0f, 0.06f), new Color(0.78f, 0.92f, 0.96f), 0.03f, false, null, "Win", false, null, ((fl + i) % 3 == 0) ? new Color(0.9f, 0.7f, 0.25f) * 0.5f : (Color?)null);
        }

        private void BuildEnvironment()
        {
            _b.Floor(-90, -14, 90, 130, 0f, new Color(0.5f, 0.74f, 0.4f));
            _b.Floor(-90, 5.6f, 90, 11.4f, 0.02f, Palette.Asphalt);
            _b.Floor(-90, 4.4f, 90, 5.6f, 0.06f, Palette.Concrete); _b.Floor(-90, 11.4f, 90, 12.6f, 0.06f, Palette.Concrete);
            for (int x = -80; x <= 80; x += 5) _b.Box(V(x, 0.045f, 8.5f), V(2f, 0.03f, 0.18f), new Color(0.98f, 0.95f, 0.8f), 0.01f, false, null, "Lane");
            Color[] walls = { Palette.Cream, new Color(0.98f, 0.86f, 0.7f), new Color(0.78f, 0.9f, 0.88f), new Color(0.95f, 0.8f, 0.78f), new Color(0.86f, 0.9f, 0.97f) };
            Color[] roofs = { Palette.Terracotta, new Color(0.35f, 0.55f, 0.6f), new Color(0.6f, 0.4f, 0.35f) };
            for (int i = 0; i < 12; i++) { float x = -44f + i * 8f; if (Mathf.Abs(x) < 5f) continue; House(x, 18f + (i % 3) * 1.4f, 6.2f, 5f, 3.2f + (i % 2) * 0.8f, walls[i % walls.Length], roofs[i % roofs.Length]); }
            Color[] bl = { new Color(0.74f, 0.86f, 0.9f), new Color(0.9f, 0.84f, 0.74f), new Color(0.78f, 0.82f, 0.9f), new Color(0.84f, 0.9f, 0.8f) };
            for (int i = 0; i < 9; i++) Block(-52f + i * 13f, 38f + (i % 3) * 5f, 9f, 8f, 11f + (i * 7 % 5) * 3f, bl[i % bl.Length]);
            for (int i = 0; i < 8; i++) Block(-56f + i * 16f, 62f, 12f, 10f, 20f + (i * 5 % 4) * 6f, bl[(i + 1) % bl.Length] * 0.95f);
            // bukit dan gunung jauh
            Color hill = new Color(0.36f, 0.62f, 0.5f);
            _b.Prim(PrimitiveType.Sphere, V(-40, -4, 105), V(90, 36, 40), hill, false, null, "Hill1"); _b.Prim(PrimitiveType.Sphere, V(35, -6, 112), V(110, 52, 46), hill * 0.9f, false, null, "Hill2"); _b.Prim(PrimitiveType.Sphere, V(0, -8, 125), V(140, 66, 50), new Color(0.3f, 0.52f, 0.5f), false, null, "Hill3");
            _b.Prim(PrimitiveType.Sphere, V(28, 30, 140), V(26, 22, 20), new Color(1f, 0.95f, 0.7f), false, null, "Sun", new Color(1f, 0.85f, 0.45f) * 1.6f);
            // awan
            for (int c = 0; c < 6; c++)
            {
                var cl = new GameObject("Cloud").transform; cl.SetParent(transform, false); cl.position = V(-80 + c * 32f, 22f + (c % 3) * 4f, 70f + (c % 2) * 25f);
                for (int s = 0; s < 4; s++) _b.Prim(PrimitiveType.Sphere, cl.position + V(s * 3.2f - 5f, (s % 2) * 0.8f, 0), V(6f - (s % 2) * 1.5f, 3.2f, 3.5f), new Color(1f, 1f, 1f), false, cl, "Puff", new Color(0.35f, 0.38f, 0.4f));
                cl.gameObject.AddComponent<CloudDrift>().Speed = 0.35f + (c % 3) * 0.15f;
            }
            // pohon dan lampu jalan
            for (int i = -9; i <= 9; i++) { float x = i * 6.5f + 1.5f; if (Mathf.Abs(x) < 3f) continue; _b.Tree(V(x, 0, 3.4f), 0.85f + (i % 3) * 0.12f); }
            for (int i = -8; i <= 8; i++) { float x = i * 9f; _b.Prim(PrimitiveType.Cylinder, V(x, 2.2f, 12.1f), V(0.1f, 2.2f, 0.1f), Palette.Concrete, false, null, "Lamp"); _b.Prim(PrimitiveType.Sphere, V(x, 4.5f, 12.1f), V(0.45f, 0.3f, 0.45f), Color.white, false, null, "Bulb", new Color(1f, 0.9f, 0.6f) * 0.8f); }
            // mobil bergerak dan ambulans
            Color[] cc = { Palette.Red, Palette.SafeBlue, Palette.Mustard, Palette.Teal, Palette.Concrete };
            for (int i = 0; i < 5; i++) { var car = _b.Car(V(-60 + i * 26f, 0.06f, 9.6f), 90f, cc[i]); car.gameObject.AddComponent<CarMover>().Speed = 2.5f + i * 0.6f; }
            var amb = _b.Car(V(-14f, 0.06f, 7.2f), -90f, Color.white); amb.gameObject.AddComponent<CarMover>().Speed = -3.2f;
            _b.Box(amb.position + V(0, 1.5f, 0), V(0.6f, 0.18f, 1.2f), Palette.Red, 0.04f, false, amb, "Siren", false, amb.rotation, Palette.Red * 0.9f);
            _b.Box(amb.position + V(0.92f, 0.6f, 0), V(0.04f, 0.3f, 0.9f), Palette.Red, 0.01f, false, amb, "Stripe", false, amb.rotation);
            // titik kumpul di dekat maskot
            var m = new GameObject("TitikKumpul").transform; m.SetParent(transform, false); m.position = V(1.9f, 0, 3.4f);
            _b.Prim(PrimitiveType.Cylinder, V(1.9f, 0.03f, 3.4f), V(2.4f, 0.02f, 2.4f), Palette.Safe, false, m, "Disc", Palette.Safe * 0.35f);
            _b.Prim(PrimitiveType.Cylinder, V(1.9f, 1.6f, 3.4f), V(0.07f, 1.6f, 0.07f), Palette.Concrete, false, m, "Pole");
            _b.Box(V(2.55f, 2.8f, 3.4f), V(1.3f, 0.7f, 0.05f), Palette.Safe, 0.03f, false, m, "Flag", false, null, Palette.Safe * 0.6f);
            _b.Box(V(2.55f, 2.8f, 3.37f), V(0.16f, 0.4f, 0.03f), Color.white, 0.01f, false, m, "FlagMark", false, null, Color.white * 0.3f);
            m.gameObject.AddComponent<SafeMarkerPulse>();
        }

        // ---------- maskot ----------
        private void BuildMascot()
        {
            var plat = _b.Prim(PrimitiveType.Cylinder, V(0, 0.05f, 0), V(1.9f, 0.05f, 1.9f), new Color(0.1f, 0.74f, 0.7f), false, transform, "Platform", new Color(0.05f, 0.3f, 0.3f));
            _b.Prim(PrimitiveType.Cylinder, V(0, 0.1f, 0), V(1.55f, 0.02f, 1.55f), new Color(0.96f, 0.93f, 0.85f), false, transform, "PlatformInner");
            var rig = CharacterFactory.BuildKakSiaga(); rig.Root.transform.SetParent(transform, false);
            rig.Root.transform.position = V(0, 0.12f, 0); rig.Root.transform.rotation = Quaternion.Euler(0, 180f, 0); rig.Root.transform.localScale = Vector3.one * 1.06f;
            _mascotRoot = rig.Root.transform; _mascot = rig.Root.AddComponent<MascotAnimator>(); _mascot.Rig = rig;
        }

        // ---------- kamera ----------
        private void PlaceCamera(float time)
        {
            float vh = 2f * CamDistance * Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad), vw = vh * Cam.aspect;
            float shift = (MascotViewportX - 0.5f) * vw;
            Vector3 pos = V(-shift + Mathf.Sin(time * 0.25f) * 0.3f, CamHeight + Mathf.Sin(time * 0.37f) * 0.05f, -CamDistance);
            Cam.transform.SetPositionAndRotation(pos, Quaternion.Euler(3f, Mathf.Sin(time * 0.2f) * 0.8f, 0));
        }

        private void LateUpdate() { if (Cam != null) PlaceCamera(Time.unscaledTime); }
        private void OnDestroy() { if (Instance == this) Instance = null; }
    }
}
