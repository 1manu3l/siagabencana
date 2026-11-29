using UnityEngine;

namespace SiagaBencana.Gameplay
{
    public enum CharacterKind { Player, Dewasa, Anak, Lansia, IbuHamil, KursiRoda, KakSiaga }

    public class CharacterRig
    {
        public GameObject Root; public Transform Body, Head, LArm, RArm, LLeg, RLeg, WheelL, WheelR, EyeL, EyeR, Mouth;
        public float BaseScale = 1f; public bool Wheelchair;
    }

    /// <summary>Membangun karakter stylized dari mesh prosedural (tanpa aset eksternal): torso ber-bevel, kepala, rambut, anggota badan berpivot.</summary>
    public static class CharacterFactory
    {
        private static GameObject Part(Mesh mesh, Color col, Transform parent, Vector3 pos, Vector3 scale, string name, float rim = 0.35f)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            go.transform.localPosition = pos; go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = MaterialLibrary.Toon(col, rim);
            return go;
        }
        private static Transform Pivot(Transform parent, Vector3 pos, string name) { var t = new GameObject(name).transform; t.SetParent(parent, false); t.localPosition = pos; return t; }

        private static GameObject PartE(Mesh mesh, Color col, Transform parent, Vector3 pos, Vector3 scale, string name, Color emission, float rim = 0.3f)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false); go.transform.localPosition = pos; go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh; go.AddComponent<MeshRenderer>().sharedMaterial = MaterialLibrary.Toon(col, rim, emission); return go;
        }

        /// <summary>Kak Siaga 3D (stylized chibi): helm turquoise berlambang, rompi reflektif, wajah ekspresif, tas, peluit, sarung tangan, sepatu.</summary>
        public static CharacterRig BuildKakSiaga()
        {
            var rig = new CharacterRig { Root = new GameObject("KakSiaga3D") };
            var cyl = MeshFactory.Primitive(PrimitiveType.Cylinder); var sph = MeshFactory.Primitive(PrimitiveType.Sphere);
            Color blue = new Color(0.2f, 0.52f, 0.9f), vest = new Color(1f, 0.72f, 0.18f), turq = new Color(0.08f, 0.78f, 0.72f), skin = new Color(0.97f, 0.76f, 0.6f), white = new Color(0.97f, 0.97f, 0.92f), dark = new Color(0.14f, 0.1f, 0.14f);
            var body = Pivot(rig.Root.transform, Vector3.zero, "Body"); rig.Body = body;
            const float hip = 0.46f;
            rig.LLeg = Pivot(body, new Vector3(-0.12f, hip, 0), "LLeg"); rig.RLeg = Pivot(body, new Vector3(0.12f, hip, 0), "RLeg");
            foreach (var leg in new[] { rig.LLeg, rig.RLeg })
            {
                Part(cyl, Palette.Navy, leg, new Vector3(0, -0.22f, 0), new Vector3(0.17f, 0.22f, 0.17f), "Leg");
                Part(MeshFactory.BevelBox(new Vector3(0.19f, 0.11f, 0.29f), 0.04f), new Color(0.45f, 0.28f, 0.18f), leg, new Vector3(0, -0.43f, 0.03f), Vector3.one, "Boot");
            }
            Part(MeshFactory.BevelBox(new Vector3(0.5f, 0.5f, 0.34f), 0.09f), blue, body, new Vector3(0, 0.72f, 0), Vector3.one, "Torso");
            Part(MeshFactory.BevelBox(new Vector3(0.52f, 0.38f, 0.36f), 0.07f), vest, body, new Vector3(0, 0.68f, 0), Vector3.one, "Vest");
            PartE(MeshFactory.BevelBox(new Vector3(0.54f, 0.05f, 0.375f), 0.015f), white, body, new Vector3(0, 0.62f, 0), Vector3.one, "StripeLow", white * 0.25f);
            PartE(MeshFactory.BevelBox(new Vector3(0.54f, 0.05f, 0.375f), 0.015f), white, body, new Vector3(0, 0.77f, 0), Vector3.one, "StripeHigh", white * 0.25f);
            Part(MeshFactory.BevelBox(new Vector3(0.1f, 0.115f, 0.02f), 0.02f), Palette.Safe, body, new Vector3(-0.14f, 0.84f, 0.185f), Vector3.one, "Emblem");
            Part(MeshFactory.BevelBox(new Vector3(0.38f, 0.42f, 0.16f), 0.06f), Palette.Terracotta, body, new Vector3(0, 0.74f, -0.25f), Vector3.one, "Backpack");
            Part(sph, Palette.Gold(), body, new Vector3(0.06f, 0.9f, 0.19f), Vector3.one * 0.07f, "Whistle");
            var head = Pivot(body, new Vector3(0, 1.18f, 0), "Head"); rig.Head = head;
            Part(sph, skin, head, Vector3.zero, new Vector3(0.64f, 0.58f, 0.6f), "Face", 0.2f);
            Part(sph, skin, head, new Vector3(-0.31f, 0, 0), Vector3.one * 0.1f, "EarL", 0.1f); Part(sph, skin, head, new Vector3(0.31f, 0, 0), Vector3.one * 0.1f, "EarR", 0.1f);
            Part(sph, dark, head, new Vector3(-0.27f, 0.05f, -0.06f), new Vector3(0.14f, 0.17f, 0.18f), "HairL"); Part(sph, dark, head, new Vector3(0.27f, 0.05f, -0.06f), new Vector3(0.14f, 0.17f, 0.18f), "HairR");
            foreach (var sx in new[] { -1f, 1f })
            {
                var eye = Pivot(head, new Vector3(sx * 0.14f, 0.03f, 0.25f), sx < 0 ? "EyeL" : "EyeR"); if (sx < 0) rig.EyeL = eye; else rig.EyeR = eye;
                Part(sph, Color.white, eye, Vector3.zero, new Vector3(0.17f, 0.2f, 0.07f), "Sclera", 0f);
                Part(sph, new Color(0.1f, 0.14f, 0.3f), eye, new Vector3(0, -0.01f, 0.03f), new Vector3(0.1f, 0.13f, 0.05f), "Pupil", 0f);
                PartE(sph, Color.white, eye, new Vector3(0.025f, 0.035f, 0.055f), new Vector3(0.04f, 0.04f, 0.03f), "Glint", Color.white * 0.8f, 0f);
                var br = Part(MeshFactory.BevelBox(new Vector3(0.13f, 0.03f, 0.03f), 0.012f), dark, head, new Vector3(sx * 0.14f, 0.17f, 0.265f), Vector3.one, "Brow"); br.transform.localRotation = Quaternion.Euler(0, 0, -sx * 9f);
                Part(sph, new Color(1f, 0.58f, 0.58f), head, new Vector3(sx * 0.21f, -0.09f, 0.23f), new Vector3(0.1f, 0.065f, 0.03f), "Cheek", 0f);
            }
            Part(sph, new Color(0.9f, 0.62f, 0.5f), head, new Vector3(0, -0.04f, 0.295f), Vector3.one * 0.06f, "Nose", 0.1f);
            var mouth = Pivot(head, new Vector3(0, -0.15f, 0.27f), "Mouth"); rig.Mouth = mouth;
            Part(sph, new Color(0.55f, 0.12f, 0.16f), mouth, Vector3.zero, new Vector3(0.18f, 0.095f, 0.05f), "Smile", 0f);
            Part(MeshFactory.BevelBox(new Vector3(0.13f, 0.03f, 0.04f), 0.01f), Color.white, mouth, new Vector3(0, 0.03f, 0.015f), Vector3.one, "Teeth", 0f);
            Part(sph, turq, head, new Vector3(0, 0.21f, -0.02f), new Vector3(0.7f, 0.52f, 0.68f), "Helmet", 0.5f);
            Part(cyl, turq * 0.88f, head, new Vector3(0, 0.19f, 0), new Vector3(0.8f, 0.02f, 0.8f), "Brim", 0.3f);
            Part(MeshFactory.BevelBox(new Vector3(0.5f, 0.035f, 0.22f), 0.015f), turq * 0.82f, head, new Vector3(0, 0.185f, 0.36f), Vector3.one, "Visor", 0.3f);
            Part(MeshFactory.BevelBox(new Vector3(0.09f, 0.05f, 0.62f), 0.02f), turq * 1.12f, head, new Vector3(0, 0.47f, -0.02f), Vector3.one, "Ridge", 0.5f);
            var disc = PartE(cyl, white, head, new Vector3(0, 0.33f, 0.335f), new Vector3(0.2f, 0.01f, 0.2f), "Badge", white * 0.2f, 0.1f); disc.transform.localRotation = Quaternion.Euler(90, 0, 0);
            PartE(MeshFactory.BevelBox(new Vector3(0.11f, 0.03f, 0.014f), 0.005f), Palette.Safe, head, new Vector3(0, 0.33f, 0.352f), Vector3.one, "CrossH", Palette.Safe * 0.3f, 0f);
            PartE(MeshFactory.BevelBox(new Vector3(0.03f, 0.11f, 0.014f), 0.005f), Palette.Safe, head, new Vector3(0, 0.33f, 0.352f), Vector3.one, "CrossV", Palette.Safe * 0.3f, 0f);
            rig.LArm = Pivot(body, new Vector3(-0.31f, 0.9f, 0), "LArm"); rig.RArm = Pivot(body, new Vector3(0.31f, 0.9f, 0), "RArm");
            foreach (var arm in new[] { rig.LArm, rig.RArm })
            {
                Part(cyl, blue, arm, new Vector3(0, -0.2f, 0), new Vector3(0.13f, 0.2f, 0.13f), "Arm");
                Part(sph, new Color(1f, 0.6f, 0.2f), arm, new Vector3(0, -0.43f, 0), Vector3.one * 0.15f, "Glove", 0.25f);
            }
            return rig;
        }

        public static CharacterRig Build(CharacterKind kind, Color shirt, Color pants, Color hair, Color? skinOverride = null)
        {
            var rig = new CharacterRig { Root = new GameObject("Char_" + kind) };
            var cyl = MeshFactory.Primitive(PrimitiveType.Cylinder); var sph = MeshFactory.Primitive(PrimitiveType.Sphere);
            var skin = skinOverride ?? Palette.Skin;
            float scale = kind == CharacterKind.Anak ? 0.72f : (kind == CharacterKind.Lansia ? 0.95f : 1f);
            rig.BaseScale = scale; rig.Root.transform.localScale = Vector3.one * scale;
            rig.Wheelchair = kind == CharacterKind.KursiRoda;
            var body = Pivot(rig.Root.transform, Vector3.zero, "Body"); rig.Body = body;

            float hipY = rig.Wheelchair ? 0.55f : 0.9f;
            // kaki
            if (!rig.Wheelchair)
            {
                rig.LLeg = Pivot(body, new Vector3(-0.13f, hipY, 0), "LLeg"); rig.RLeg = Pivot(body, new Vector3(0.13f, hipY, 0), "RLeg");
                Part(cyl, pants, rig.LLeg, new Vector3(0, -0.45f, 0), new Vector3(0.2f, 0.45f, 0.2f), "LegMesh");
                Part(cyl, pants, rig.RLeg, new Vector3(0, -0.45f, 0), new Vector3(0.2f, 0.45f, 0.2f), "LegMesh");
                Part(MeshFactory.BevelBox(new Vector3(0.2f, 0.1f, 0.3f), 0.03f), Palette.DarkBrown, rig.LLeg, new Vector3(0, -0.88f, 0.04f), Vector3.one, "Shoe");
                Part(MeshFactory.BevelBox(new Vector3(0.2f, 0.1f, 0.3f), 0.03f), Palette.DarkBrown, rig.RLeg, new Vector3(0, -0.88f, 0.04f), Vector3.one, "Shoe");
            }
            else
            {
                Part(MeshFactory.BevelBox(new Vector3(0.5f, 0.1f, 0.5f), 0.04f), Palette.Navy, body, new Vector3(0, 0.5f, 0), Vector3.one, "Seat");
                Part(MeshFactory.BevelBox(new Vector3(0.5f, 0.6f, 0.08f), 0.03f), Palette.Navy, body, new Vector3(0, 0.85f, -0.22f), Vector3.one, "Back");
                Part(cyl, pants, body, new Vector3(-0.13f, 0.58f, 0.3f), new Vector3(0.2f, 0.28f, 0.2f), "ThighL").transform.localRotation = Quaternion.Euler(90, 0, 0);
                Part(cyl, pants, body, new Vector3(0.13f, 0.58f, 0.3f), new Vector3(0.2f, 0.28f, 0.2f), "ThighR").transform.localRotation = Quaternion.Euler(90, 0, 0);
                rig.WheelL = Pivot(body, new Vector3(-0.34f, 0.3f, 0), "WheelL"); rig.WheelR = Pivot(body, new Vector3(0.34f, 0.3f, 0), "WheelR");
                foreach (var w in new[] { rig.WheelL, rig.WheelR })
                {
                    var wm = Part(cyl, Palette.DarkBrown, w, Vector3.zero, new Vector3(0.6f, 0.03f, 0.6f), "Wheel"); wm.transform.localRotation = Quaternion.Euler(0, 0, 90);
                    Part(MeshFactory.BevelBox(new Vector3(0.04f, 0.5f, 0.04f), 0.01f), Palette.Concrete, w, Vector3.zero, Vector3.one, "Spoke");
                }
            }
            // torso
            Part(MeshFactory.BevelBox(new Vector3(0.5f, 0.62f, 0.28f), 0.07f), shirt, body, new Vector3(0, hipY + 0.34f, 0), Vector3.one, "Torso");
            if (kind == CharacterKind.IbuHamil) Part(sph, shirt, body, new Vector3(0, hipY + 0.28f, 0.2f), new Vector3(0.34f, 0.34f, 0.34f), "Belly");
            if (kind == CharacterKind.KakSiaga) { Part(MeshFactory.BevelBox(new Vector3(0.52f, 0.2f, 0.3f), 0.05f), Palette.Mustard, body, new Vector3(0, hipY + 0.5f, 0), Vector3.one, "Vest"); }
            // kepala
            float headY = hipY + 0.82f;
            var head = Pivot(body, new Vector3(0, headY, 0), "Head"); rig.Head = head;
            Part(sph, skin, head, Vector3.zero, new Vector3(0.34f, 0.36f, 0.34f), "Face", 0.25f);
            Color hc = kind == CharacterKind.Lansia ? new Color(0.9f, 0.9f, 0.92f) : hair;
            if (kind == CharacterKind.KakSiaga) { Part(sph, Palette.Safe, head, new Vector3(0, 0.07f, 0), new Vector3(0.4f, 0.28f, 0.4f), "Helmet"); }
            else Part(sph, hc, head, new Vector3(0, 0.08f, -0.02f), new Vector3(0.37f, 0.28f, 0.37f), "Hair");
            Part(sph, Palette.DarkBrown, head, new Vector3(-0.07f, 0.01f, 0.15f), Vector3.one * 0.05f, "EyeL", 0f);
            Part(sph, Palette.DarkBrown, head, new Vector3(0.07f, 0.01f, 0.15f), Vector3.one * 0.05f, "EyeR", 0f);
            // lengan
            rig.LArm = Pivot(body, new Vector3(-0.34f, hipY + 0.56f, 0), "LArm"); rig.RArm = Pivot(body, new Vector3(0.34f, hipY + 0.56f, 0), "RArm");
            Part(cyl, shirt, rig.LArm, new Vector3(0, -0.28f, 0), new Vector3(0.14f, 0.28f, 0.14f), "ArmMesh");
            Part(cyl, shirt, rig.RArm, new Vector3(0, -0.28f, 0), new Vector3(0.14f, 0.28f, 0.14f), "ArmMesh");
            Part(sph, skin, rig.LArm, new Vector3(0, -0.58f, 0), Vector3.one * 0.13f, "Hand", 0.2f);
            Part(sph, skin, rig.RArm, new Vector3(0, -0.58f, 0), Vector3.one * 0.13f, "Hand", 0.2f);
            if (kind == CharacterKind.Lansia) Part(cyl, Palette.Wood, rig.RArm, new Vector3(0.05f, -0.8f, 0.1f), new Vector3(0.04f, 0.5f, 0.04f), "Cane");
            if (kind == CharacterKind.Player) Part(MeshFactory.BevelBox(new Vector3(0.36f, 0.42f, 0.16f), 0.05f), Palette.Terracotta, body, new Vector3(0, hipY + 0.38f, -0.22f), Vector3.one, "Backpack");
            return rig;
        }
    }
}
