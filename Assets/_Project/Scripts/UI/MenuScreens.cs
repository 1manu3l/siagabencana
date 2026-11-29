using SiagaBencana.Core;
using SiagaBencana.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiagaBencana.UI
{
    public static class MenuScreens
    {
        private static readonly Color Ink = UiTheme.Ink, Cream = UiTheme.Cream, Sunset = UiTheme.Sunset;
        private static readonly Color[] ChapterColors = { new Color(0.97f, 0.60f, 0.22f), new Color(0.45f, 0.68f, 0.92f), new Color(0.74f, 0.70f, 0.62f) };
        private static readonly string[] ChapterTitles = { "BAB 1  ·  GEMPA BUMI", "BAB 2  ·  BANJIR", "BAB 3  ·  ERUPSI GUNUNG API" };
        private const float CardW = 428f, CardH = 180f, Pitch = 448f, LeftX = 72f;

        public static void BuildLevelSelect(Canvas canvas)
        {
            var db = DatabaseManager.Instance; var gm = GameManager.Instance; var cfg = gm.Config; var root = canvas.transform;
            Backdrop.Build(root);

            // ---- judul + total bintang ----
            var title = MainMenuView.OutlinedText(root, "PILIH LEVEL", 76, Cream, 4f, new Vector2(LeftX, -28), new Vector2(620, 92), 4f);
            title.localRotation = Quaternion.Euler(0, 0, -1.5f);
            var levels = db.Contents.Levels();
            RectTransform cf; MainMenuView.Plate(root, "ChipBintang", new Vector2(0, 1), new Vector2(LeftX + 650, -44), new Vector2(176, 64), Cream, 6, 3, out cf);
            MainMenuView.Pic(cf, "IkonTepi", UiTheme.IconSprite(Icon.Star), Ink, new Vector2(0, 0.5f), new Vector2(15, 0), 40);
            MainMenuView.Pic(cf, "Ikon", UiTheme.IconSprite(Icon.Star), new Color(0.98f, 0.78f, 0.22f), new Vector2(0, 0.5f), new Vector2(16, 1), 36);
            var ct = MainMenuView.Txt(cf, db.Progress.TotalStars() + " / " + levels.Count * 3, 28, Ink, TextAlignmentOptions.MidlineLeft, true, "Nilai"); ct.rectTransform.offsetMin = new Vector2(66, 0); ct.rectTransform.offsetMax = new Vector2(-8, 0);

            // ---- mode kesulitan (kanan atas) ----
            var modes = new[] { "mudah", "normal", "realistis" }; var labels = new[] { "Mudah", "Normal", "Realistis" }; bool realUnlocked = db.Progress.RealisticUnlocked();
            if (gm.SelectedMode == "realistis" && !realUnlocked) gm.SelectedMode = "normal";
            var faces = new Image[3];
            void Refresh() { for (int j = 0; j < 3; j++) faces[j].color = modes[j] == gm.SelectedMode ? Sunset : Cream; }
            var cap = MainMenuView.Txt(root, "MODE PERMAINAN", 20, Ink, TextAlignmentOptions.TopRight, true, "Caption"); cap.characterSpacing = 3;
            var cr = cap.rectTransform; cr.anchorMin = cr.anchorMax = new Vector2(1, 1); cr.pivot = new Vector2(1, 1); cr.sizeDelta = new Vector2(400, 28); cr.anchoredPosition = new Vector2(-LeftX, -22);
            for (int i = 0; i < 3; i++)
            {
                int k = i; bool locked = i == 2 && !realUnlocked;
                RectTransform pf; var pill = MainMenuView.Plate(root, "Mode_" + labels[i], new Vector2(1, 1), new Vector2(-LeftX - (2 - i) * 168f, -56), new Vector2(158, 60), Cream, 6, 3, out pf);
                faces[i] = pf.GetComponent<Image>();
                foreach (var im in pill.GetComponentsInChildren<Image>()) if (im.name == "Base" || im.name == "Face") im.raycastTarget = true;
                float tx = 0f;
                if (locked) { MainMenuView.Pic(pf, "Gembok", UiTheme.IconSprite(Icon.Lock), Ink, new Vector2(0, 0.5f), new Vector2(14, 0), 28); tx = 18f; }
                var lt = MainMenuView.Txt(pf, labels[i], 24, Ink, TextAlignmentOptions.Center, true, "Label"); lt.rectTransform.offsetMin = new Vector2(tx, 0);
                var mb = pill.gameObject.AddComponent<Button>(); mb.targetGraphic = faces[i]; mb.interactable = !locked;
                pill.gameObject.AddComponent<ButtonFx>();
                mb.onClick.AddListener(() => { gm.SelectedMode = modes[k]; Refresh(); });
            }
            Refresh();

            // ---- bab + kartu level ----
            for (int ch = 1; ch <= 3; ch++)
            {
                float tagY = -168f - (ch - 1) * 264f;
                Tag(root, ChapterTitles[ch - 1], ChapterColors[ch - 1], new Vector2(LeftX, tagY), ch == 2 ? 1f : -1f);
                float cardY = tagY - 52f;
                if (ch == 3) { Card(canvas, null, new Vector2(LeftX, cardY), "Segera hadir", true, "Bab ini menyusul di pembaruan berikutnya.", ChapterColors[2], db, gm, cfg); continue; }
                var inChapter = levels.FindAll(l => l.chapter_no == ch);
                for (int i = 0; i < inChapter.Count; i++) Card(canvas, inChapter[i], new Vector2(LeftX + i * Pitch, cardY), null, false, null, ChapterColors[ch - 1], db, gm, cfg);
            }

            // ---- tombol kembali (kiri bawah) ----
            var back = MainMenuView.Tombol(root, "Kembali", new Vector2(LeftX, -980), new Vector2(280, 76), Cream, Icon.Play, Ink, 30, false, () => gm.LoadScene(SceneNames.MainMenu));
            var br = (RectTransform)back.transform; br.anchorMin = br.anchorMax = Vector2.zero; br.pivot = Vector2.zero; br.anchoredPosition = new Vector2(LeftX, 28);
            var arrow = br.Find("Face/Ikon"); if (arrow != null) arrow.localRotation = Quaternion.Euler(0, 0, 180);
            AudioManager.Instance.SetMusicPhase(MusicPhase.Preparation);
        }

        private static void Tag(Transform root, string text, Color col, Vector2 pos, float tilt)
        {
            RectTransform f; var p = MainMenuView.Plate(root, "Bab", new Vector2(0, 1), pos, new Vector2(46 + text.Length * 16f, 44), col, 4, 3, out f);
            p.localRotation = Quaternion.Euler(0, 0, tilt);
            var t = MainMenuView.Txt(f, text, 22, Ink, TextAlignmentOptions.Center, true, "Teks"); t.characterSpacing = 2;
        }

        private static void Card(Canvas canvas, LevelModel l, Vector2 pos, string lockedTitle, bool forceLocked, string note, Color chCol, DatabaseManager db, GameManager gm, GameConfig cfg)
        {
            bool unlocked = !forceLocked && l != null && db.Progress.IsLevelUnlocked(l);
            RectTransform face; var rt = MainMenuView.Plate(canvas.transform, "Kartu", new Vector2(0, 1), pos, new Vector2(CardW, CardH), unlocked ? Cream : new Color(0.84f, 0.80f, 0.72f), 8, 4, out face);
            foreach (var im in rt.GetComponentsInChildren<Image>()) if (im.name == "Base" || im.name == "Face") im.raycastTarget = true;
            rt.localRotation = Quaternion.Euler(0, 0, l != null ? ((l.level_no * 37) % 7 - 3) * 0.3f : 0.5f);   // miring tipis, tiap kartu beda
            var btn = rt.gameObject.AddComponent<Button>(); btn.targetGraphic = face.GetComponent<Image>();
            var cb = btn.colors; cb.highlightedColor = unlocked ? new Color(1f, 0.93f, 0.78f) : Color.white; cb.pressedColor = new Color(0.82f, 0.76f, 0.66f); btn.colors = cb;
            rt.gameObject.AddComponent<ButtonFx>();
            UiTween.Slide(rt, new Vector2(pos.x, pos.y - 50), pos, 0.45f, (l != null ? l.level_no : 8) * 0.06f);

            // nomor level: lingkaran bergaris tinta
            MainMenuView.Pic(face, "NomorTepi", UiTheme.Circle, Ink, new Vector2(0, 0.5f), new Vector2(14, 0), 96);
            MainMenuView.Pic(face, "Nomor", UiTheme.Circle, unlocked ? chCol : new Color(0.72f, 0.68f, 0.60f), new Vector2(0, 0.5f), new Vector2(18, 0), 88);
            if (unlocked)
            {
                var nb = UiKit.Fixed(face, "NomorTeks", new Vector2(0, 0.5f), new Vector2(18, 0), new Vector2(88, 88));
                MainMenuView.Txt(nb, l.level_no.ToString(), 48, Ink, TextAlignmentOptions.Center, true, "Angka");
            }
            else MainMenuView.Pic(face, "Gembok", UiTheme.IconSprite(Icon.Lock), Ink, new Vector2(0, 0.5f), new Vector2(40, 0), 44);

            // nama (otomatis mengecil bila panjang)
            var nm = MainMenuView.Txt(face, lockedTitle ?? l.name, 28, unlocked ? Ink : UiTheme.Muted, TextAlignmentOptions.TopLeft, true, "Nama");
            nm.textWrappingMode = TextWrappingModes.Normal; nm.enableAutoSizing = true; nm.fontSizeMin = 20; nm.fontSizeMax = 28;
            nm.rectTransform.offsetMin = new Vector2(126, 84); nm.rectTransform.offsetMax = new Vector2(-14, -12);

            // bintang: bergaris tinta, isi emas / kosong
            int best = l != null ? db.Progress.BestStars(l.level_id) : 0;
            for (int s = 0; s < 3; s++)
            {
                MainMenuView.Pic(face, "BintangTepi", UiTheme.IconSprite(Icon.Star), Ink, new Vector2(0, 0), new Vector2(126 + s * 48, 12), 44);
                MainMenuView.Pic(face, "Bintang", UiTheme.IconSprite(Icon.Star), s < best ? new Color(0.98f, 0.78f, 0.22f) : new Color(0.86f, 0.82f, 0.74f), new Vector2(0, 0), new Vector2(128 + s * 48, 14), 40);
            }

            if (l != null)
            {
                var tl = MainMenuView.Txt(face, Mathf.RoundToInt(l.time_limit_sec * cfg.GetDifficulty(gm.SelectedMode).timeMult) + " dtk", 22, UiTheme.Muted, TextAlignmentOptions.MidlineRight, true, "Waktu");
                tl.rectTransform.offsetMin = new Vector2(280, 14); tl.rectTransform.offsetMax = new Vector2(-14, -114);
                MainMenuView.Pic(face, "Jam", UiTheme.IconSprite(Icon.Clock), UiTheme.Muted, new Vector2(1, 0), new Vector2(-94, 17), 30);
                if (!unlocked)
                {
                    string reason = db.Progress.TotalStars() < l.unlock_requirement ? "Butuh " + l.unlock_requirement + " bintang" : "Selesaikan level sebelumnya";
                    var r = MainMenuView.Txt(face, reason, 20, UiTheme.DangerText, TextAlignmentOptions.MidlineLeft, true, "Syarat");
                    r.rectTransform.offsetMin = new Vector2(126, 58); r.rectTransform.offsetMax = new Vector2(-14, -80);
                }
            }
            else if (note != null)
            {
                var nt = MainMenuView.Txt(face, note, 20, UiTheme.Muted, TextAlignmentOptions.TopLeft, false, "Catatan"); nt.textWrappingMode = TextWrappingModes.Normal;
                nt.rectTransform.offsetMin = new Vector2(126, 58); nt.rectTransform.offsetMax = new Vector2(-14, -48);
            }
            btn.onClick.AddListener(() => { if (unlocked) gm.LoadLevel(l.level_id); else { AudioManager.Instance.Play(Sfx.Fail, 0.5f); UiTween.Pop(rt, 0.25f); } });
        }
    }
}