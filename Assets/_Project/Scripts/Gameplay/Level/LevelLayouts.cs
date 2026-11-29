using UnityEngine;

namespace SiagaBencana.Gameplay
{
    /// <summary>Tata letak 7 level (6 layout; L5 dan L7 memakai kampung yang sama, L7 malam hari). Koordinat dalam meter; +Z = atas layar.</summary>
    public static class LevelLayouts
    {
        private static Vector3 V(float x, float y, float z) { return new Vector3(x, y, z); }
        private static Vector2 P(float x, float z) { return new Vector2(x, z); }
        private static void SetBounds(LevelBuilder b, float x0, float z0, float x1, float z1, float y0 = -3f, float y1 = 9f)
        {
            b.C.Bounds = new Bounds(new Vector3((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, y1 - y0, z1 - z0));
        }

        public static void Build(int levelId, LevelBuilder b)
        {
            switch (levelId)
            {
                case 1: House(b); break;
                case 2: Classroom(b); break;
                case 3: Mall(b); break;
                case 4: Tower(b); break;
                case 5: Village(b, false); break;
                case 6: Street(b); break;
                default: Village(b, true); break;
            }
        }

        // ---------------- L1: Rumah ----------------
        private static void House(LevelBuilder b)
        {
            var c = b.C; c.SkyColor = new Color(0.66f, 0.82f, 0.95f);
            b.Floor(-10, -8, 26, 36, 0f, Palette.Grass);
            b.Floor(0, 0, 14, 10, 0.04f, new Color(0.84f, 0.7f, 0.5f));
            float y = 0.04f, H = 2.8f; var wc = Palette.Cream;
            b.Wall(P(0, 0), P(14, 0), y, H, wc, Op.Win(3f, 1.6f), Op.Win(10f, 1.6f));
            b.Wall(P(0, 10), P(14, 10), y, H, wc, Op.Win(3f, 1.6f), Op.Door(9.5f, 1.3f), Op.Win(12.5f, 1.4f));
            b.Wall(P(0, 0), P(0, 10), y, H, wc, Op.Win(2.5f, 1.6f));
            b.Wall(P(14, 0), P(14, 10), y, H, wc);
            b.Wall(P(5, 0), P(5, 10), y, H, new Color(0.95f, 0.86f, 0.74f), Op.Door(2.5f, 1.2f), Op.Door(7.5f, 1.4f));
            b.Wall(P(0, 5), P(5, 5), y, H, new Color(0.95f, 0.86f, 0.74f), Op.Door(2.5f, 1.0f));
            b.Wall(P(5, 5), P(14, 5), y, H, new Color(0.95f, 0.86f, 0.74f), Op.Gap(4.5f, 3f));
            // kamar tidur
            b.Bed(V(1.2f, y, 1.3f), P(1.4f, 2f), Palette.SafeBlue);
            b.Table(V(3.6f, y, 1.2f), P(1.4f, 0.7f), 0.75f, Palette.Wood);
            b.Shelf(V(0.5f, y, 3.9f), P(0.5f, 1.0f), 2.0f, Palette.Wood, 2);
            b.Lamp(V(2.5f, y + 2.65f, 2.5f), 1);
            // kamar anak
            b.Bed(V(1.0f, y, 6.3f), P(1.0f, 1.8f), Palette.Mustard);
            b.Shelf(V(4.5f, y, 8.8f), P(0.4f, 1.2f), 1.4f, Palette.Terracotta, 2);
            b.Table(V(2.6f, y, 9.2f), P(1.0f, 0.6f), 0.7f, Palette.Wood, false);
            b.Pickup(V(2.6f, y + 0.82f, 9.2f));
            // dapur
            b.Counter(V(10f, y, 0.6f), P(5f, 0.7f), Palette.Teal);
            b.Table(V(9f, y, 2.9f), P(1.7f, 1.0f), 0.75f, Palette.Wood);
            b.Shelf(V(13.4f, y, 4.2f), P(0.8f, 0.7f), 1.9f, Palette.Concrete, 3);
            b.Switch(V(13.8f, y + 1.1f, 1.2f), "gas");
            // ruang tamu
            // REVISI: sofa sebelumnya menutup pintu depan (x 8,85-10,15 pada dinding z=10) sehingga pemain tidak bisa keluar.
            // Posisi asli (10, 9) dengan ukuran 2,6 x 0,9 m. Sekarang: geser 0,8 m ke kanan (+X), putar 15 derajat searah jarum jam,
            // kedalaman dikurangi 10% (0,9 -> 0,81 m); lebar, tinggi, warna, dan material tidak berubah.
            // Celah bebas ke pintu naik dari ~0,46 m menjadi ~0,81 m (pemain butuh ~0,68 m: radius 0,3 + skinWidth 0,04 per sisi).
            const float SofaShiftRight = 0.8f, SofaYawDeg = 15f, SofaDepthScale = 0.9f;
            b.Sofa(V(10f + SofaShiftRight, y, 9.0f), P(2.6f, 0.9f * SofaDepthScale), Palette.Terracotta, SofaYawDeg);
            b.Table(V(9f, y, 7.0f), P(1.4f, 0.8f), 0.45f, Palette.Wood);
            b.Shelf(V(13.4f, y, 7.5f), P(0.6f, 1.8f), 1.2f, Palette.Wood, 2);
            b.Lamp(V(9.5f, y + 2.65f, 7f), 2);
            b.Switch(V(6f, y + 1.4f, 9.8f), "listrik");
            b.Plant(V(13.2f, y, 9.2f));
            b.Rubble(V(5f, y, 7.1f), V(0.8f, 0.7f, 0.6f));
            // halaman
            b.Tree(V(-4, 0, 5)); b.Tree(V(19, 0, 4)); b.Tree(V(21, 0, 15)); b.Tree(V(-5, 0, 16));
            for (int i = 0; i < 5; i++) b.Box(V(9.5f, 0.02f, 11.5f + i * 1.0f), V(1.2f, 0.04f, 0.7f), Palette.Concrete, 0.02f, false, null, "Path");
            b.Floor(2, 17, 16, 30, 0.02f, new Color(0.56f, 0.78f, 0.42f));
            b.Zone("lapangan_terbuka", V(9, 0.02f, 23.5f), V(10, 3, 10), true);
            b.Zone("kamar_anak", V(2.5f, y, 7.6f), V(4, 3, 4));
            b.Anchor("kamar_anak", V(2.4f, y, 7.6f));
            c.PlayerStart = V(2.6f, y, 2.8f);
            SetBounds(b, -10, -8, 26, 36);
        }

        // ---------------- L2: Ruang kelas ----------------
        private static void Classroom(LevelBuilder b)
        {
            var c = b.C; c.SkyColor = new Color(0.68f, 0.84f, 0.96f);
            b.Floor(-8, -6, 40, 22, 0f, Palette.Grass);
            b.Floor(10, -2, 36, 16, 0.02f, Palette.Concrete);
            b.Floor(0, 0, 10, 11, 0.04f, new Color(0.82f, 0.66f, 0.45f));
            float y = 0.04f, H = 3.0f; var wc = new Color(0.96f, 0.9f, 0.78f);
            b.Wall(P(0, 0), P(10, 0), y, H, wc, Op.Win(2f, 1.6f), Op.Win(5f, 1.6f), Op.Win(8f, 1.6f));
            b.Wall(P(0, 8), P(10, 8), y, H, wc, Op.Win(3f, 1.6f), Op.Door(8.8f, 1.2f));
            b.Wall(P(0, 11), P(10, 11), y, H, wc, Op.Win(2.5f, 1.4f), Op.Win(6f, 1.4f));
            b.Wall(P(0, 0), P(0, 11), y, H, wc);
            b.Wall(P(10, 0), P(10, 8), y, H, wc);
            foreach (var dx in new[] { 2.0f, 4.5f, 7.0f }) foreach (var dz in new[] { 1.8f, 3.6f, 5.4f })
                b.Table(V(dx, y, dz), P(1.3f, 0.6f), 0.72f, Palette.Wood);
            b.Table(V(5f, y, 7.2f), P(1.8f, 0.8f), 0.78f, Palette.DarkBrown, false);
            b.Box(V(0.15f, y + 1.6f, 4f), V(0.1f, 1.2f, 3f), Color.white, 0.02f, false, null, "Whiteboard");
            b.Lamp(V(3.5f, y + 2.85f, 3f), 1); b.Lamp(V(6.5f, y + 2.85f, 3f), 2); b.Lamp(V(3.5f, y + 2.85f, 6f), 2); b.Lamp(V(6.5f, y + 2.85f, 6f), 3);
            b.Shelf(V(9.6f, y, 1.0f), P(0.5f, 1.6f), 1.8f, Palette.Wood, 2);
            b.Rubble(V(6f, y, 10.1f), V(0.8f, 0.7f, 2.0f));
            b.Tree(V(18, 0, 14)); b.Tree(V(30, 0, 14)); b.Tree(V(14, 0, -4));
            b.Zone("lapangan_sekolah", V(24, 0.02f, 6), V(12, 3, 10), true);
            b.Zone("teman_cedera", V(8.2f, y, 6.2f), V(3, 3, 3));
            b.Anchor("guru", V(2f, y, 7.2f)); b.Anchor("meja_1", V(3.25f, y, 2.7f)); b.Anchor("meja_2", V(5.75f, y, 4.5f)); b.Anchor("meja_cedera", V(8.3f, y, 6.3f));
            c.PlayerStart = V(1.2f, y, 3f);
            SetBounds(b, -8, -6, 40, 22);
        }

        // ---------------- L3: Pusat perbelanjaan ----------------
        private static void Mall(LevelBuilder b)
        {
            var c = b.C; c.SkyColor = new Color(0.72f, 0.84f, 0.95f);
            b.Floor(-10, -8, 44, 46, 0f, new Color(0.4f, 0.42f, 0.45f));
            b.Floor(0, 0, 30, 20, 0.04f, new Color(0.9f, 0.86f, 0.8f));
            b.Floor(30, 8, 33, 12, 0.04f, Palette.Concrete);
            float y = 0.04f, H = 3.4f; var wc = new Color(0.93f, 0.9f, 0.84f);
            b.Wall(P(0, 0), P(30, 0), y, H, wc);
            b.Wall(P(0, 0), P(0, 20), y, H, wc);
            b.Wall(P(0, 20), P(30, 20), y, H, wc, Op.Gap(15f, 2.2f));
            b.Wall(P(30, 0), P(30, 20), y, H, wc, Op.Gap(10f, 3f));
            b.Wall(P(0, 5), P(30, 5), y, 3.0f, new Color(0.8f, 0.9f, 0.95f), Op.Gap(5f, 2.4f), Op.Win(8.2f, 2.0f), Op.Win(11.8f, 2.0f), Op.Gap(15f, 2.4f), Op.Win(18.2f, 2.0f), Op.Win(21.8f, 2.0f), Op.Gap(25f, 2.4f), Op.Win(28.5f, 1.5f));
            b.Wall(P(0, 15), P(30, 15), y, 3.0f, new Color(0.8f, 0.9f, 0.95f), Op.Gap(4f, 2.4f), Op.Win(8f, 2.4f), Op.Gap(15f, 6f), Op.Win(22f, 2.4f), Op.Gap(26f, 2.4f));
            b.Wall(P(10, 0), P(10, 5), y, 3.0f, wc); b.Wall(P(20, 0), P(20, 5), y, 3.0f, wc);
            b.Wall(P(10, 15), P(10, 20), y, 3.0f, wc); b.Wall(P(20, 15), P(20, 20), y, 3.0f, wc);
            foreach (var p in new[] { P(3f, 1.5f), P(6.5f, 3.5f), P(13f, 1.5f), P(16f, 3.5f), P(23f, 1.5f), P(27f, 3.5f) }) b.Shelf(V(p.x, y, p.y), P(2.2f, 0.6f), 1.9f, Palette.Wood, 2);
            foreach (var p in new[] { P(3f, 18f), P(6.5f, 16.5f), P(23f, 18f), P(27f, 16.5f) }) b.Shelf(V(p.x, y, p.y), P(2.2f, 0.6f), 1.9f, Palette.Terracotta, 3);
            b.Box(V(15, y + 0.5f, 10), V(5f, 1.0f, 1.4f), Palette.Mustard, 0.06f, true, null, "Eskalator");
            foreach (var p in new[] { P(8f, 10f), P(22f, 10f), P(8f, 7f), P(22f, 13f) }) b.Box(V(p.x, y + 1.6f, p.y), V(0.8f, 3.2f, 0.8f), Palette.Concrete, 0.05f, true, null, "Pilar");
            b.Lamp(V(7, y + 3.2f, 10), 1); b.Lamp(V(23, y + 3.2f, 10), 2); b.Lamp(V(15, y + 3.2f, 13), 2); b.Lamp(V(15, y + 3.2f, 7), 3);
            b.Plant(V(12f, y, 8f)); b.Plant(V(18f, y, 12f));
            b.Rubble(V(29.4f, y, 10f), V(1.2f, 1.6f, 3.4f));
            b.Rubble(V(9f, y, 13.2f), V(1.6f, 0.6f, 1.0f));
            for (int i = 0; i < 4; i++) b.Car(V(2 + i * 8f, 0.02f, 32f), 0, i % 2 == 0 ? Palette.SafeBlue : Palette.Terracotta);
            b.Floor(-4, 21, 34, 40, 0.02f, Palette.Asphalt);
            b.Zone("area_parkir", V(15, 0.02f, 36), V(14, 3, 6), true);
            b.Zone("kerumunan_pintu_utama", V(25f, y, 10f), V(8, 3, 8));
            b.Zone("lorong_lansia", V(9.5f, y, 12.5f), V(5, 3, 4));
            c.HasCrowd = true; c.CrowdTarget = V(28.5f, y, 10f);
            b.Anchor("toko_a", V(3, y, 3.2f)); b.Anchor("toko_b", V(24, y, 3.2f)); b.Anchor("pintu_utama_ramai", V(26.5f, y, 9f)); b.Anchor("pintu_utama_ramai2", V(26.5f, y, 11f));
            b.Anchor("anak_hilang", V(11.5f, y, 12f)); b.Anchor("toko_c", V(3, y, 17f)); b.Anchor("lorong_lansia", V(8f, y, 12.5f)); b.Anchor("eskalator", V(12.5f, y, 8f)); b.Anchor("kursi_roda", V(20f, y, 11.8f));
            c.PlayerStart = V(5f, y, 9.5f);
            SetBounds(b, -10, -8, 44, 46);
        }

        // ---------------- L4: Gedung bertingkat ----------------
        private static void Tower(LevelBuilder b)
        {
            var c = b.C; c.SkyColor = new Color(0.7f, 0.84f, 0.96f);
            const float U = 3.4f;
            b.Floor(-8, -6, 34, 40, 0f, new Color(0.45f, 0.47f, 0.5f));
            b.Floor(-2, -2, 26, 16, 0.02f, Palette.Concrete);
            b.Floor(-6, 16, 30, 34, 0.02f, Palette.Asphalt);
            b.Wall(P(-2, 16), P(26, 16), 0.02f, 3.2f, new Color(0.7f, 0.85f, 0.92f), Op.Gap(11f, 3f), Op.Win(4f, 3f, 0f, 3.0f), Op.Win(19f, 3f, 0f, 3.0f));
            // lantai 2
            b.Floor(0, 0, 18.5f, 12, U, new Color(0.82f, 0.78f, 0.7f));
            b.Floor(18.5f, 0, 24, 2.2f, U, new Color(0.82f, 0.78f, 0.7f));
            float y = U; var wc = new Color(0.93f, 0.9f, 0.84f);
            b.Wall(P(0, 0), P(24, 0), y, 2.8f, wc); b.Wall(P(0, 0), P(0, 12), y, 2.8f, wc); b.Wall(P(24, 0), P(24, 12), y, 2.8f, wc);
            b.Wall(P(0, 12), P(24, 12), y, 2.8f, wc, Op.Win(3f, 2.2f), Op.Win(7f, 2.2f), Op.Win(11f, 2.2f), Op.Win(15f, 2.2f));
            b.Stairs(21.25f, U, 2.2f, 5f, 20, 0.17f, 0.45f);
            b.Box(V(18.45f, y + 0.55f, 7.1f), V(0.1f, 1.1f, 9.8f), Palette.Concrete, 0.02f, true, null, "Railing");
            foreach (var dx in new[] { 6f, 9f, 12f }) foreach (var dz in new[] { 2.5f, 5.5f }) b.Table(V(dx, y, dz), P(1.5f, 0.7f), 0.75f, Palette.Wood);
            b.Lamp(V(7.5f, y + 2.7f, 4f), 1); b.Lamp(V(10.5f, y + 2.7f, 4f), 2); b.Lamp(V(9f, y + 2.7f, 8f), 3);
            b.Shelf(V(0.6f, y, 6f), P(0.5f, 2.0f), 2.0f, Palette.Wood, 2); b.Shelf(V(14f, y, 11.3f), P(2.0f, 0.5f), 1.9f, Palette.Wood, 3);
            b.Box(V(3f, y + 1.15f, 11.5f), V(3.2f, 2.3f, 0.9f), Palette.Concrete, 0.05f, true, null, "Poros_Lift");
            b.LiftDoor(V(3f, y + 1.15f, 10.95f));
            b.Plant(V(16f, y, 0.8f));
            b.Zone("area_lift", V(3f, y, 9f), V(5, 3, 3)); b.Zone("area_tunggu", V(16.5f, y, 1.6f), V(3, 3, 3));
            b.Zone("lobi_aman", V(11f, 0.02f, 25f), V(14, 3, 10), true);
            b.Tree(V(-4, 0, 22)); b.Tree(V(26, 0, 22));
            b.Anchor("kantor_a", V(7.5f, y, 4f)); b.Anchor("kantor_b", V(10.5f, y, 4f)); b.Anchor("lift_lobi", V(3f, y, 8.4f)); b.Anchor("kantor_lansia", V(14f, y, 7f));
            b.Anchor("kantor_hamil", V(15f, y, 3.6f)); b.Anchor("area_tunggu_npc", V(16.5f, y, 1.6f));
            c.PlayerStart = V(4.5f, y, 4f);
            SetBounds(b, -8, -6, 34, 40, -2f, 9f);
        }

        // ---------------- L5 / L7: Kampung tepi sungai ----------------
        private static void House6(LevelBuilder b, float x0, float z0, float x1, float z1, Color wallCol, bool night)
        {
            float fy = 0.3f, H = 2.6f; float mx = (x0 + x1) * 0.5f;
            b.Floor(x0, z0, x1, z1, fy, new Color(0.8f, 0.66f, 0.46f));
            b.Wall(P(x0, z0), P(x1, z0), fy, H, wallCol, Op.Win(1.5f, 1.2f));
            b.Wall(P(x0, z1), P(x1, z1), fy, H, wallCol, Op.Door(mx - x0, 1.2f), Op.Win(x1 - x0 - 1.2f, 1.1f));
            b.Wall(P(x0, z0), P(x0, z1), fy, H, wallCol, Op.Win((z1 - z0) * 0.5f, 1.2f));
            b.Wall(P(x1, z0), P(x1, z1), fy, H, wallCol);
            b.Box(V(mx, 0.15f, z1 + 0.5f), V(1.6f, 0.3f, 1.0f), Palette.Concrete, 0.03f, true, null, "Tangga");
            b.Counter(V(x0 + 1.0f, fy, z0 + 0.5f), P(1.6f, 0.6f), Palette.Teal);
            b.Table(V(x1 - 1.4f, fy, z0 + 1.6f), P(1.2f, 0.8f), 0.7f, Palette.Wood, false);
            if (night) b.Box(V(x0 + 0.2f, fy + 1.4f, (z0 + z1) * 0.5f), V(0.1f, 0.5f, 0.5f), Palette.Mustard, 0.02f, false, null, "Lampu", false, null, Palette.Mustard * 1.2f);
        }

        private static void Village(LevelBuilder b, bool night)
        {
            var c = b.C; c.Night = night; c.Rain = true;
            c.SkyColor = night ? new Color(0.05f, 0.07f, 0.13f) : new Color(0.55f, 0.62f, 0.7f);
            c.SunColor = night ? new Color(0.35f, 0.45f, 0.8f) : new Color(0.85f, 0.88f, 0.95f);
            b.Floor(-12, -10, 40, 34, 0f, new Color(0.5f, 0.66f, 0.4f));
            b.Floor(-26, -10, -12, 34, -1.2f, new Color(0.45f, 0.36f, 0.28f));
            b.Slope(V(14, 0, 34), V(14, 4, 50), 44f, new Color(0.52f, 0.68f, 0.42f));
            b.Floor(-8, 50, 36, 68, 4f, new Color(0.56f, 0.74f, 0.45f));
            House6(b, 2, 2, 10, 10, Palette.Cream, night);
            House6(b, 14, 4, 20, 10, new Color(0.9f, 0.78f, 0.6f), night);
            House6(b, 28, 4, 34, 10, new Color(0.78f, 0.88f, 0.84f), night);
            b.Switch(V(2.4f, 1.8f, 9.8f), "listrik");
            b.Bed(V(3.4f, 0.3f, 4f), P(1.3f, 1.9f), Palette.Mustard);
            // jalur tinggi (papan jalan) di sisi timur
            b.Slope(V(24, 0, 12f), V(24, 0.9f, 15f), 3f, Palette.Wood);
            b.Box(V(24, 0.75f, 24f), V(3f, 0.3f, 18f), Palette.Wood, 0.04f, true, null, "PapanJalan");
            b.Slope(V(24, 0.9f, 33f), V(24, 0f, 36f), 3f, Palette.Wood);
            // bahaya
            b.Pole(V(10.5f, 0, 16f)); b.Pole(V(13.5f, 0, 15f)); b.Cable(V(10.5f, 5.6f, 16f), V(13.5f, 5.6f, 15f));
            b.Hazard(HazardKind.Electric, V(12f, 0, 15.5f), V(7f, 4f, 5f), Vector3.zero);
            b.Sign(V(8f, 0, 16f), Palette.Danger);
            b.Hazard(HazardKind.Current, V(4f, 0, 23f), V(22f, 4f, 6f), new Vector3(-1f, 0, 0));
            b.Sign(V(16f, 0, 19f), Palette.Red);
            // dekorasi
            b.Tree(V(-9, 0, 4)); b.Tree(V(-8, 0, 20)); b.Tree(V(36, 0, 16)); b.Tree(V(0, 0, 30));
            b.Box(V(-10.5f, 1.2f, 6f), V(0.2f, 2.4f, 0.2f), Palette.Red, 0.02f, true, null, "TiangUkur");
            b.Zone("bukit", V(14, 4f, 59f), V(20, 3, 12), true);
            b.Zone(night ? "jalur_arus_malam" : "jembatan_arus", V(8f, 0, 19.2f), V(16, 3, 2.4f));
            b.Zone("rumah_tetangga", V(17f, 0.3f, 8f), V(5.5f, 3, 4.5f));
            if (night) b.Zone("titik_komunikasi", V(14f, 0, 31f), V(16, 3, 3));
            b.Anchor("rumah_tetangga", V(17f, 0.3f, 7f)); b.Anchor("halaman_anak", V(12f, 0, 13f)); b.Anchor("rumah_hamil", V(31f, 0.3f, 7f));
            b.Anchor("warga_a", V(6f, 0, 14f)); b.Anchor("warga_b", V(20f, 0, 15f));
            c.PlayerStart = V(6f, 0.3f, 5f);
            c.WaterCenter = V(7f, 0, 20f); c.WaterSize = new Vector3(100f, 0, 90f);
            SetBounds(b, -26, -10, 40, 68, -3f, 10f);
        }

        // ---------------- L6: Jalan kota ----------------
        private static void Street(LevelBuilder b)
        {
            var c = b.C; c.Rain = true; c.SkyColor = new Color(0.5f, 0.56f, 0.64f); c.SunColor = new Color(0.8f, 0.84f, 0.92f);
            b.Floor(-30, -6, 30, 92, -0.05f, new Color(0.45f, 0.48f, 0.5f));
            b.Floor(-5, 0, 5, 66, 0f, Palette.Asphalt);
            b.Floor(-9, 0, -5, 90, 0.15f, Palette.Concrete); b.Floor(5, 0, 9, 90, 0.15f, Palette.Concrete);
            b.Slope(V(0, 0, 66), V(0, 3.2f, 72), 14f, Palette.Asphalt);
            b.Floor(-9, 72, 9, 90, 3.2f, Palette.Asphalt);
            for (int i = 0; i < 6; i++)
            {
                float z = 4 + i * 11.5f; float h = 6 + (i * 37 % 5) * 2.2f;
                b.Box(V(-15.5f, h * 0.5f, z + 4), V(11, h, 9), new Color(0.78f - i * 0.04f, 0.68f, 0.58f + i * 0.03f), 0.12f, true, null, "Gedung");
                b.Box(V(15.5f, h * 0.5f, z + 4), V(11, h * 0.85f, 9), new Color(0.6f, 0.7f + i * 0.02f, 0.72f), 0.12f, true, null, "Gedung");
            }
            b.Car(V(-3, 0, 10), 0, Palette.Red); b.Car(V(3, 0, 18), 180, Palette.SafeBlue); b.Car(V(-3, 0, 32), 0, Palette.Mustard); b.Car(V(3, 0, 38f), 8, Palette.Teal); b.Car(V(-2.5f, 0, 56), 0, Palette.Concrete);
            b.Pole(V(-6.5f, 0.15f, 25f)); b.Pole(V(-0.5f, 0, 25f)); b.Cable(V(-6.5f, 5.6f, 25f), V(-0.5f, 5.6f, 25f));
            b.Hazard(HazardKind.Electric, V(-3f, 0, 25f), V(9f, 4f, 5f), Vector3.zero);
            b.Pole(V(6.5f, 0.15f, 48f)); b.Pole(V(0.5f, 0, 48f)); b.Cable(V(6.5f, 5.6f, 48f), V(0.5f, 5.6f, 48f));
            b.Hazard(HazardKind.Electric, V(3f, 0, 48f), V(9f, 4f, 5f), Vector3.zero);
            b.Sign(V(-4f, 0, 21f), Palette.Danger);
            b.Hazard(HazardKind.Current, V(0f, 0, 58f), V(14f, 4f, 6f), new Vector3(1f, 0, 0));
            b.Sign(V(-4f, 0, 55f), Palette.Red);
            // jembatan penyeberangan di trotoar timur
            b.Slope(V(7, 0.15f, 50f), V(7, 3f, 55.5f), 2.4f, Palette.Concrete);
            b.Box(V(7, 2.8f, 59.5f), V(2.4f, 0.4f, 7f), Palette.Concrete, 0.04f, true, null, "DekJembatan");
            b.Slope(V(7, 3f, 63f), V(7, 0.15f, 68.5f), 2.4f, Palette.Concrete);
            b.Box(V(7, 3.5f, 62f), V(0.1f, 1f, 6f), Palette.Mustard, 0.01f, false, null, "PagarJembatan");
            b.Box(V(7.6f, 0.9f, 20f), V(2.0f, 1.8f, 3f), new Color(0.4f, 0.55f, 0.6f), 0.08f, true, null, "Halte");
            b.Tree(V(-7.5f, 0.15f, 40f), 0.8f); b.Tree(V(8f, 0.15f, 10f), 0.8f);
            b.Zone("tempat_tinggi", V(0f, 3.2f, 81f), V(14, 3, 10), true);
            b.Zone("tiang_listrik", V(-3f, 0, 22.2f), V(10, 3, 2.4f));
            b.Zone("mobil_mogok", V(2f, 0, 38.5f), V(6, 3, 5));
            b.Anchor("trotoar_a", V(-7f, 0.15f, 12f)); b.Anchor("halte", V(6.5f, 0.15f, 17.5f)); b.Anchor("mobil_mogok_npc", V(2.2f, 0, 41.5f)); b.Anchor("trotoar_b", V(7f, 0.15f, 30f));
            c.PlayerStart = V(-2f, 0, 4f);
            c.WaterCenter = V(0f, 0, 40f); c.WaterSize = new Vector3(70f, 0, 110f);
            SetBounds(b, -30, -6, 30, 92, -3f, 10f);
        }
    }
}
