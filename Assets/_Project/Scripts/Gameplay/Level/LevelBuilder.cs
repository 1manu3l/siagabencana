using System;
using System.Collections.Generic;
using SiagaBencana.Core;
using SiagaBencana.Data;
using UnityEngine;
using UnityEngine.AI;

namespace SiagaBencana.Gameplay
{
    public struct Op
    {
        public float T, W, Sill, Top; public bool Glass;
        public static Op Door(float t, float w) { return new Op { T = t, W = w, Sill = 0f, Top = 2.1f }; }
        public static Op Win(float t, float w, float sill = 0.9f, float top = 2.3f) { return new Op { T = t, W = w, Sill = sill, Top = top, Glass = true }; }
        public static Op Gap(float t, float w) { return new Op { T = t, W = w, Sill = 0f, Top = 999f }; }
    }

    /// <summary>Pembangun level prosedural: lantai, dinding berlubang (pintu/jendela), furnitur ber-bevel, bahaya, zona, tangga, tanjakan, dan NavMesh runtime.</summary>
    public class LevelBuilder
    {
        public LevelContext C = new LevelContext();
        public Transform S, D; public WallFader Fader; public Func<int, ItemModel> ItemLookup;
        private int _lampCount;

        public LevelBuilder(Transform root, WallFader fader)
        {
            C.Root = root; Fader = fader;
            S = new GameObject("Static").transform; S.SetParent(root, false);
            D = new GameObject("Dynamic").transform; D.SetParent(root, false); C.DynamicRoot = D;
        }

        // ---------- primitif ----------
        public GameObject Box(Vector3 center, Vector3 size, Color col, float bevel = 0.05f, bool collide = true, Transform parent = null, string name = "Box", bool fade = false, Quaternion? rot = null, Color? emission = null)
        {
            var go = new GameObject(name); go.transform.SetParent(parent != null ? parent : S, false);
            go.transform.position = center; if (rot.HasValue) go.transform.rotation = rot.Value;
            go.AddComponent<MeshFilter>().sharedMesh = MeshFactory.BevelBox(size, bevel);
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = MaterialLibrary.Toon(col, 0.3f, emission);
            if (collide) { var bc = go.AddComponent<BoxCollider>(); bc.size = size; }
            if (fade && Fader != null) { var w = go.AddComponent<WallFadeTarget>(); w.Renderers = new[] { (Renderer)mr }; Fader.Register(w); }
            return go;
        }

        public GameObject Prim(PrimitiveType t, Vector3 center, Vector3 scale, Color col, bool collide = false, Transform parent = null, string name = "Prim", Color? emission = null)
        {
            var go = new GameObject(name); go.transform.SetParent(parent != null ? parent : S, false);
            go.transform.position = center; go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = MeshFactory.Primitive(t);
            go.AddComponent<MeshRenderer>().sharedMaterial = MaterialLibrary.Toon(col, 0.3f, emission);
            if (collide) { if (t == PrimitiveType.Cylinder) go.AddComponent<CapsuleCollider>(); else if (t == PrimitiveType.Sphere) go.AddComponent<SphereCollider>(); else go.AddComponent<BoxCollider>(); }
            return go;
        }

        public void Floor(float x0, float z0, float x1, float z1, float top, Color col)
        { Box(new Vector3((x0 + x1) * 0.5f, top - 0.15f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, 0.3f, z1 - z0), col, 0.02f, true, null, "Floor"); }

        public void Wall(Vector2 a, Vector2 b, float y, float h, Color col, params Op[] ops)
        {
            Vector2 d = b - a; float len = d.magnitude; Vector2 dir = d / len; bool alongX = Mathf.Abs(dir.x) > 0.5f; const float thick = 0.2f;
            Array.Sort(ops, (p, q) => p.T.CompareTo(q.T));
            void Seg(float s, float e, float y0, float y1)
            {
                if (e - s < 0.02f || y1 - y0 < 0.02f) return;
                Vector2 m = a + dir * ((s + e) * 0.5f);
                Vector3 size = alongX ? new Vector3(e - s, y1 - y0, thick) : new Vector3(thick, y1 - y0, e - s);
                Box(new Vector3(m.x, y + (y0 + y1) * 0.5f, m.y), size, col, 0.03f, true, null, "Wall", true);
            }
            float cur = 0f;
            foreach (var op in ops)
            {
                float s = Mathf.Max(0f, op.T - op.W * 0.5f), e = Mathf.Min(len, op.T + op.W * 0.5f);
                Seg(cur, s, 0f, h);
                if (op.Sill > 0f) Seg(s, e, 0f, op.Sill);
                if (op.Top < h) Seg(s, e, op.Top, h);
                if (op.Glass)
                {
                    Vector2 m = a + dir * ((s + e) * 0.5f);
                    var g = Box(new Vector3(m.x, y + (op.Sill + Mathf.Min(op.Top, h)) * 0.5f, m.y), alongX ? new Vector3(e - s, Mathf.Min(op.Top, h) - op.Sill, 0.06f) : new Vector3(0.06f, Mathf.Min(op.Top, h) - op.Sill, e - s), new Color(0.62f, 0.85f, 0.95f), 0.01f, true, D, "Glass", false, null, new Color(0.08f, 0.16f, 0.2f));
                    var gp = g.AddComponent<GlassPane>(); gp.Tier = 2; C.Glass.Add(gp);
                }
                cur = e;
            }
            Seg(cur, len, 0f, h);
        }

        // ---------- furnitur dan props ----------
                public void Table(Vector3 pos, Vector2 size, float h, Color col, bool cover = true)
        {
            var top = Box(pos + new Vector3(0, h - 0.04f, 0), new Vector3(size.x, 0.08f, size.y), col, 0.02f, true, null, "TableTop");
            float lx = size.x * 0.5f - 0.06f, lz = size.y * 0.5f - 0.06f;
            foreach (var sx in new[] { -1f, 1f }) foreach (var sz in new[] { -1f, 1f }) Box(pos + new Vector3(sx * lx, (h - 0.08f) * 0.5f, sz * lz), new Vector3(0.07f, h - 0.08f, 0.07f), Palette.DarkBrown, 0.01f, !cover, null, "Leg");
            if (cover)
            {
                var go = new GameObject("Cover"); go.transform.SetParent(S, false);
                var cv = go.AddComponent<CoverVolume>(); cv.Area = new Bounds(pos + new Vector3(0, h * 0.4f, 0), new Vector3(size.x - 0.1f, h * 0.8f, size.y - 0.1f));
                cv.Top = top.GetComponent<Collider>();
            }
        }

        public GameObject Shelf(Vector3 pos, Vector2 size, float h, Color col, int tier)
        {
            var go = Box(pos + new Vector3(0, h * 0.5f, 0), new Vector3(size.x, h, size.y), col, 0.04f, true, D, "Shelf");
            Color[] bc = { Palette.Terracotta, Palette.Teal, Palette.Mustard, Palette.SafeBlue };
            for (int i = 0; i < 3; i++) Box(pos + new Vector3(0, h * (0.22f + i * 0.26f), 0.02f), new Vector3(size.x * 0.8f, 0.14f, size.y * 0.7f), bc[i % bc.Length], 0.02f, false, go.transform, "Books");
            var f = go.AddComponent<FallingHazard>(); f.Tier = tier; C.Hazards.Add(f);
            return go;
        }

        public void Lamp(Vector3 pos, int tier)
        {
            var root = new GameObject("Lamp"); root.transform.SetParent(D, false); root.transform.position = pos;
            Prim(PrimitiveType.Cylinder, pos + new Vector3(0, 0.3f, 0), new Vector3(0.02f, 0.3f, 0.02f), Palette.DarkBrown, false, root.transform, "Cord");
            Prim(PrimitiveType.Sphere, pos + new Vector3(0, -0.05f, 0), new Vector3(0.45f, 0.3f, 0.45f), new Color(1f, 0.95f, 0.8f), false, root.transform, "Shade", new Color(0.6f, 0.55f, 0.35f));
            var col = root.AddComponent<BoxCollider>(); col.center = new Vector3(0, -0.05f, 0); col.size = new Vector3(0.45f, 0.3f, 0.45f);
            root.AddComponent<SwayProp>().Amount = 9f;
            var f = root.AddComponent<FallingHazard>(); f.Tier = tier; f.IsLamp = true; C.Hazards.Add(f); _lampCount++;
        }

        public void Bed(Vector3 pos, Vector2 size, Color col)
        {
            Box(pos + new Vector3(0, 0.25f, 0), new Vector3(size.x, 0.5f, size.y), Palette.Wood, 0.04f, true, null, "BedBase");
            Box(pos + new Vector3(0, 0.55f, 0.05f), new Vector3(size.x - 0.1f, 0.2f, size.y - 0.15f), col, 0.07f, false, null, "Mattress");
            Box(pos + new Vector3(0, 0.7f, -size.y * 0.5f + 0.3f), new Vector3(size.x * 0.6f, 0.14f, 0.4f), Palette.Cream, 0.06f, false, null, "Pillow");
        }

        /// <summary>
        /// Sofa. pos = titik tengah di lantai; size = (lebar, kedalaman); yawDeg = putaran pada sumbu vertikal
        /// (positif = searah jarum jam jika dilihat dari atas, sama seperti Quaternion.Euler(0, yaw, 0)).
        /// Seluruh bagian sofa diputar bersama di sekitar titik tengahnya sehingga alas tetap menapak lantai.
        /// Tebal sandaran 0,3 m pada kedalaman 0,9 m dan ikut menyusut proporsional jika kedalaman dikurangi.
        /// </summary>
        public void Sofa(Vector3 pos, Vector2 size, Color col, float yawDeg = 0f)
        {
            var root = new GameObject("Sofa").transform; root.SetParent(S, false); root.position = pos; root.rotation = Quaternion.Euler(0f, yawDeg, 0f);
            float backT = Mathf.Min(0.3f, size.y / 3f);
            Box(root.TransformPoint(new Vector3(0, 0.25f, 0)), new Vector3(size.x, 0.5f, size.y), col, 0.08f, true, root, "SofaSeat", false, root.rotation);
            Box(root.TransformPoint(new Vector3(0, 0.65f, size.y * 0.5f - backT * 0.5f)), new Vector3(size.x, 0.6f, backT), col, 0.08f, false, root, "SofaBack", false, root.rotation);
        }

        public void Counter(Vector3 pos, Vector2 size, Color col) { Box(pos + new Vector3(0, 0.45f, 0), new Vector3(size.x, 0.9f, size.y), col, 0.04f, true, null, "Counter"); Box(pos + new Vector3(0, 0.92f, 0), new Vector3(size.x + 0.05f, 0.06f, size.y + 0.05f), Palette.Concrete, 0.02f, false, null, "CounterTop"); }
        public void Plant(Vector3 pos) { Prim(PrimitiveType.Cylinder, pos + new Vector3(0, 0.2f, 0), new Vector3(0.35f, 0.2f, 0.35f), Palette.Terracotta, true, null, "Pot"); Prim(PrimitiveType.Sphere, pos + new Vector3(0, 0.65f, 0), new Vector3(0.6f, 0.55f, 0.6f), Palette.Grass, false, null, "Leaves"); }
        public void Tree(Vector3 pos, float s = 1f)
        {
            Prim(PrimitiveType.Cylinder, pos + new Vector3(0, 1.2f * s, 0), new Vector3(0.3f * s, 1.2f * s, 0.3f * s), Palette.Brown, true, null, "Trunk");
            Prim(PrimitiveType.Sphere, pos + new Vector3(0, 3.0f * s, 0), new Vector3(2.4f * s, 2.0f * s, 2.4f * s), new Color(0.3f, 0.6f, 0.34f), false, null, "Crown");
            Prim(PrimitiveType.Sphere, pos + new Vector3(0.7f * s, 2.5f * s, 0.3f * s), new Vector3(1.5f * s, 1.3f * s, 1.5f * s), new Color(0.38f, 0.68f, 0.38f), false, null, "Crown2");
        }
        public Transform Car(Vector3 pos, float yaw, Color col)
        {
            var root = new GameObject("Car").transform; root.SetParent(S, false); root.position = pos; root.rotation = Quaternion.Euler(0, yaw, 0);
            Box(pos + root.TransformVector(new Vector3(0, 0.55f, 0)), new Vector3(1.8f, 0.7f, 4.0f), col, 0.18f, true, root, "Body", false, root.rotation);
            Box(pos + root.TransformVector(new Vector3(0, 1.1f, -0.2f)), new Vector3(1.6f, 0.55f, 2.1f), new Color(0.75f, 0.88f, 0.95f), 0.15f, false, root, "Cabin", false, root.rotation);
            foreach (var sx in new[] { -0.9f, 0.9f }) foreach (var sz in new[] { -1.3f, 1.3f }) { var w = Prim(PrimitiveType.Cylinder, pos + root.TransformVector(new Vector3(sx, 0.3f, sz)), new Vector3(0.6f, 0.12f, 0.6f), Palette.DarkBrown, false, root, "Wheel"); w.transform.rotation = root.rotation * Quaternion.Euler(0, 0, 90); }
            return root;
        }
        public void Pole(Vector3 pos, float h = 6f)
        {
            Prim(PrimitiveType.Cylinder, pos + new Vector3(0, h * 0.5f, 0), new Vector3(0.22f, h * 0.5f, 0.22f), Palette.Brown, true, null, "Pole");
            Box(pos + new Vector3(0, h - 0.4f, 0), new Vector3(2.4f, 0.12f, 0.12f), Palette.DarkBrown, 0.02f, false, null, "Crossbar");
        }
        public void Cable(Vector3 a, Vector3 b)
        {
            var d = b - a; var mid = (a + b) * 0.5f - new Vector3(0, 0.3f, 0);
            var go = Prim(PrimitiveType.Cylinder, mid, new Vector3(0.04f, d.magnitude * 0.5f, 0.04f), new Color(0.12f, 0.12f, 0.12f), false, null, "Cable");
            go.transform.rotation = Quaternion.FromToRotation(Vector3.up, d.normalized);
        }
        public void Sign(Vector3 pos, Color col)
        {
            Prim(PrimitiveType.Cylinder, pos + new Vector3(0, 1f, 0), new Vector3(0.06f, 1f, 0.06f), Palette.Concrete, false, null, "SignPost");
            Box(pos + new Vector3(0, 2.2f, 0), new Vector3(0.9f, 0.9f, 0.08f), col, 0.03f, false, null, "SignBoard", false, null, col * 0.35f);
            Box(pos + new Vector3(0, 2.2f, -0.05f), new Vector3(0.15f, 0.55f, 0.04f), Color.white, 0.01f, false, null, "SignMark");
        }
        public void Switch(Vector3 pos, string kind)
        {
            var go = Box(pos, new Vector3(0.35f, 0.5f, 0.12f), Palette.Concrete, 0.03f, false, D, "Switch_" + kind);
            var lamp = Box(pos + new Vector3(0, 0.1f, -0.07f), new Vector3(0.14f, 0.14f, 0.05f), Palette.Red, 0.02f, false, go.transform, "Lamp", false, null, Palette.Red * 0.7f);
            var sw = go.AddComponent<SwitchInteractable>(); sw.Kind = kind; sw.Lamp = lamp.GetComponent<Renderer>(); C.UtilityCount++;
            var trig = go.AddComponent<BoxCollider>(); trig.size = new Vector3(0.5f, 0.6f, 0.3f); trig.isTrigger = true;
        }
        public void Pickup(Vector3 pos)
        {
            var go = Box(pos, new Vector3(0.25f, 0.18f, 0.25f), Palette.Mustard, 0.05f, false, D, "Valuables", false, null, Palette.Mustard * 0.5f);
            var p = go.AddComponent<PickupInteractable>(); p.Item = ItemLookup != null ? ItemLookup(15) : null;
        }
        public void LiftDoor(Vector3 pos)
        {
            var go = Box(pos, new Vector3(1.6f, 2.3f, 0.2f), Palette.Mustard, 0.04f, false, D, "Lift");
            Box(pos + new Vector3(0, 0, -0.12f), new Vector3(0.05f, 2.2f, 0.05f), Palette.DarkBrown, 0.01f, false, go.transform, "Seam");
            go.AddComponent<LiftInteractable>();
        }

        public void Stairs(float xCenter, float yTop, float z0, float width, int steps, float rise, float run)
        {
            for (int i = 0; i < steps; i++)
            {
                float top = yTop - (i + 1) * rise;
                if (top < 0.02f) top = 0.02f;
                Box(new Vector3(xCenter, top * 0.5f, z0 + (i + 0.5f) * run), new Vector3(width, top, run), i % 2 == 0 ? Palette.Concrete : new Color(0.84f, 0.83f, 0.8f), 0.02f, true, null, "Step");
            }
        }

        public void Slope(Vector3 from, Vector3 to, float width, Color col)
        {
            Vector3 dir = (to - from); float len = dir.magnitude; var rot = Quaternion.LookRotation(dir.normalized, Vector3.up);
            Vector3 mid = (from + to) * 0.5f - rot * Vector3.up * 0.2f;
            Box(mid, new Vector3(width, 0.4f, len), col, 0.03f, true, null, "Slope", false, rot);
        }

        // ---------- zona / titik ----------
        public void Zone(string name, Vector3 center, Vector3 size, bool safe = false)
        {
            var go = new GameObject("Zone_" + name); go.transform.SetParent(S, false);
            var z = go.AddComponent<ZoneTrigger>(); z.ZoneName = name; z.IsSafe = safe; z.Area = new Bounds(center + new Vector3(0, size.y * 0.5f, 0), size);
            if (safe)
            {
                C.SafePos = center; C.SafeArea = new Bounds(center, new Vector3(size.x, 6f, size.z));
                var m = new GameObject("SafeMarker"); m.transform.SetParent(S, false); m.transform.position = center;
                var disc = Prim(PrimitiveType.Cylinder, center + new Vector3(0, 0.03f, 0), new Vector3(Mathf.Min(size.x, size.z) * 0.8f, 0.02f, Mathf.Min(size.x, size.z) * 0.8f), Palette.Safe, false, m.transform, "Disc", Palette.Safe * 0.35f);
                Prim(PrimitiveType.Cylinder, center + new Vector3(0, 3f, 0), new Vector3(0.18f, 3f, 0.18f), Palette.SafeBlue, false, m.transform, "Pillar", Palette.SafeBlue * 0.7f);
                Box(center + new Vector3(0.7f, 5.4f, 0), new Vector3(1.4f, 0.8f, 0.06f), Palette.Safe, 0.02f, false, m.transform, "Flag", false, null, Palette.Safe * 0.7f);
                m.AddComponent<SafeMarkerPulse>();
            }
        }

        public void Anchor(string name, Vector3 pos) { C.Anchors[name] = pos; }
        public void Rubble(Vector3 pos, Vector3 size) { C.Rubble.Add(new RubbleSpawn { Pos = pos, Size = size }); }
        public void Hazard(HazardKind k, Vector3 center, Vector3 size, Vector3 flow)
        {
            var go = new GameObject("Hazard_" + k); go.transform.SetParent(S, false);
            var h = go.AddComponent<HazardZone>(); h.Kind = k; h.Area = new Bounds(center, size); h.FlowDir = flow;
        }

        public static void MakeRubble(Transform parent, Vector3 pos, Vector3 size)
        {
            var root = new GameObject("Rubble"); root.transform.SetParent(parent, false); root.transform.position = pos;
            var rnd = new System.Random((int)(pos.x * 31 + pos.z * 17));
            Color[] cs = { Palette.Concrete, Palette.Terracotta, Palette.Brown, new Color(0.6f, 0.6f, 0.58f) };
            for (int i = 0; i < 9; i++)
            {
                var s = new Vector3(0.3f + (float)rnd.NextDouble() * size.x * 0.4f, 0.2f + (float)rnd.NextDouble() * size.y * 0.7f, 0.3f + (float)rnd.NextDouble() * size.z * 0.4f);
                var p = pos + new Vector3(((float)rnd.NextDouble() - 0.5f) * (size.x - s.x), s.y * 0.5f, ((float)rnd.NextDouble() - 0.5f) * (size.z - s.z));
                var go = new GameObject("Chunk"); go.transform.SetParent(root.transform, false); go.transform.position = p; go.transform.rotation = Quaternion.Euler(0, (float)rnd.NextDouble() * 80f, 0);
                go.AddComponent<MeshFilter>().sharedMesh = MeshFactory.BevelBox(s, 0.06f);
                go.AddComponent<MeshRenderer>().sharedMaterial = MaterialLibrary.Toon(cs[i % cs.Length], 0.2f);
            }
            var bc = root.AddComponent<BoxCollider>(); bc.center = new Vector3(0, size.y * 0.5f, 0); bc.size = size;
            var ob = root.AddComponent<NavMeshObstacle>(); ob.shape = NavMeshObstacleShape.Box; ob.center = bc.center; ob.size = size; ob.carving = true;
            if (VfxHub.Instance != null) VfxHub.Instance.Emit(VfxType.Dust, pos + Vector3.up, 25);
            AudioManager.Instance.PlayAt(Sfx.Impact, pos, 0.8f);
        }

        public static void BakeNavMesh(Bounds b)
        {
            var sources = new List<NavMeshBuildSource>(); var markups = new List<NavMeshBuildMarkup>();
            NavMeshBuilder.CollectSources(b, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, markups, sources);
            var settings = NavMesh.GetSettingsByID(0);
            settings.agentRadius = 0.28f; settings.agentHeight = 1.7f; settings.agentClimb = 0.4f; settings.agentSlope = 50f;
            var data = NavMeshBuilder.BuildNavMeshData(settings, sources, b, Vector3.zero, Quaternion.identity);
            NavMesh.RemoveAllNavMeshData();
            NavMesh.AddNavMeshData(data);
        }
    }

    public class SafeMarkerPulse : MonoBehaviour
    {
        private Vector3 _s;
        private void Awake() { _s = transform.localScale; }
        private void Update() { float k = 1f + Mathf.Sin(Time.time * 2.5f) * 0.03f; transform.localScale = _s * k; }
    }
}
