using SiagaBencana.Core;
using SiagaBencana.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiagaBencana.UI
{
    /// <summary>Speech bubble Kak Siaga: mengikuti kepala maskot 3D, bergantian beberapa sapaan, animasi pop.</summary>
    public class MenuBubble : MonoBehaviour
    {
        private static readonly string[] Lines =
        {
            "Halo, Sahabat Siaga! Aku Kak Siaga. Yuk, belajar menghadapi bencana dengan cara yang tepat!",
            "Tahukah kamu? Saat gempa: merunduk, berlindung, dan bertahan!",
            "Siapkan tas siagamu sebelum bencana datang. Isi dengan yang penting saja!",
            "Bantu teman, keluarga, dan tetangga yang membutuhkan. Selamat bersama!"
        };
        public Canvas Canvas; public MenuDiorama Dio; public TextMeshProUGUI Text; private RectTransform _rt; private float _t = 7f; private int _i;
        private void Awake() { _rt = (RectTransform)transform; }
        private void Update()
        {
            if (Dio == null || Dio.Cam == null) return;
            float sf = Mathf.Max(0.01f, Canvas.scaleFactor);
            Vector3 sp = Dio.HeadScreenPoint();
            float halfW = _rt.rect.width * 0.5f * sf;
            float x = Mathf.Clamp(sp.x - 30f * sf, halfW + 20f * sf, Screen.width - halfW - 20f * sf);
            float y = Mathf.Min(sp.y + 40f * sf, Screen.height - (_rt.rect.height + 150f) * sf);
            _rt.position = new Vector3(x, y, 0f);
            _t -= Time.unscaledDeltaTime;
            if (_t <= 0f) { _t = 7f; _i = (_i + 1) % Lines.Length; Text.text = Lines[_i]; UiTween.Pop(_rt, 0.4f); }
        }
        public string First => Lines[0];
    }

    /// <summary>Napas halus pada skala elemen (dipakai tombol utama agar terasa hidup, bukan statis).</summary>
    public class IdleSway : MonoBehaviour
    {
        public float Amount = 0.018f, Speed = 2.2f, Phase;
        private Vector3 _base;
        private void Awake() { _base = transform.localScale; }
        private void Update() { transform.localScale = _base * (1f + Amount * Mathf.Sin(Time.unscaledTime * Speed + Phase)); }
    }

    /// <summary>
    /// Halaman utama. Gaya: stiker/kartu bergaris tinta + bayangan keras, palet krem, navy, dan oranye siaga.
    ///  kiri   : logo miring tipis, slogan, tombol Mulai besar, lima tombol sekunder berjajar ke bawah
    ///  kanan atas: dua chip status (bintang, badge)
    ///  bubble Kak Siaga mengikuti kepala maskot 3D. Tidak ada footer/kredit di layar ini.
    /// </summary>
    public static class MainMenuView
    {
        private static readonly Color Ink = UiTheme.Ink, Cream = UiTheme.Cream, Sunset = UiTheme.Sunset;
        private const float LeftX = 72f;

        // ---------- komponen gambar ----------

        /// <summary>Isi sebuah rect menjadi "kartu stiker": bayangan keras, garis tepi tinta, tebal bibir bawah, lalu permukaan berwarna.</summary>
        private static void BuildPlate(RectTransform root, Color face, float lip, float edge, bool shadow, out RectTransform faceRt)
        {
            if (shadow)
            {
                var d = UiKit.Rect(root, "Drop", Vector2.zero, Vector2.one, new Vector2(2, -9), new Vector2(2, -9));
                var di = d.gameObject.AddComponent<Image>(); di.sprite = UiTheme.Rounded; di.type = Image.Type.Sliced; di.color = new Color(Ink.r, Ink.g, Ink.b, 0.22f); di.raycastTarget = false;
            }
            var b = UiKit.Full(root, "Base"); var bi = b.gameObject.AddComponent<Image>(); bi.sprite = UiTheme.Rounded; bi.type = Image.Type.Sliced; bi.color = Ink; bi.raycastTarget = false;
            faceRt = UiKit.Rect(root, "Face", Vector2.zero, Vector2.one, new Vector2(edge, edge + lip), new Vector2(-edge, -edge));
            var fi = faceRt.gameObject.AddComponent<Image>(); fi.sprite = UiTheme.Rounded; fi.type = Image.Type.Sliced; fi.color = face; fi.raycastTarget = false;
        }

        private static RectTransform Plate(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size, Color face, float lip, float edge, out RectTransform faceRt)
        {
            var root = UiKit.Fixed(parent, name, anchor, pos, size); BuildPlate(root, face, lip, edge, true, out faceRt); return root;
        }

        private static TextMeshProUGUI Txt(Transform parent, string text, float size, Color color, TextAlignmentOptions align, bool bold, string name = "Text")
        {
            var t = UiKit.Label(parent, text, size, color, align, bold, name, true);   // logo = true: ukuran bebas, tidak dipaksa 18 pt
            t.textWrappingMode = TextWrappingModes.NoWrap; return t;
        }

        private static Image Pic(Transform parent, string name, Sprite sprite, Color color, Vector2 anchor, Vector2 pos, float size)
        {
            var rt = UiKit.Fixed(parent, name, anchor, pos, new Vector2(size, size));
            var im = rt.gameObject.AddComponent<Image>(); im.sprite = sprite; im.color = color; im.raycastTarget = false; return im;
        }

        private static readonly Vector2[] Dirs = { new Vector2(1, 0), new Vector2(-1, 0), new Vector2(0, 1), new Vector2(0, -1), new Vector2(0.7f, 0.7f), new Vector2(-0.7f, 0.7f), new Vector2(0.7f, -0.7f), new Vector2(-0.7f, -0.7f) };

        /// <summary>Teks judul bergaris tepi tinta (8 salinan bergeser) + bayangan keras, seperti huruf stiker.</summary>
        private static RectTransform OutlinedText(Transform parent, string text, float size, Color face, float w, Vector2 pos, Vector2 box, float spacing)
        {
            var root = UiKit.Fixed(parent, "Judul_" + text, new Vector2(0, 1), pos, box);
            void Shift(TextMeshProUGUI t, Vector2 o) { t.characterSpacing = spacing; t.rectTransform.offsetMin = o; t.rectTransform.offsetMax = o; }
            Shift(Txt(root, text, size, Ink, TextAlignmentOptions.MidlineLeft, true, "Drop"), new Vector2(0, -w - 8f));
            for (int i = 0; i < Dirs.Length; i++) Shift(Txt(root, text, size, Ink, TextAlignmentOptions.MidlineLeft, true, "Edge"), Dirs[i] * w);
            Shift(Txt(root, text, size, face, TextAlignmentOptions.MidlineLeft, true, "Face"), Vector2.zero);
            return root;
        }

        private static RectTransform Logo(Transform root)
        {
            var holder = UiKit.Fixed(root, "Logo", new Vector2(0, 1), new Vector2(LeftX, -48), new Vector2(760, 216));
            holder.pivot = new Vector2(0, 1); holder.localRotation = Quaternion.Euler(0, 0, -2.5f);
            var shield = UiTheme.IconSprite(Icon.Shield);
            Pic(holder, "PerisaiBayang", shield, Ink, new Vector2(0, 1), new Vector2(7, -22), 120);
            for (int i = 0; i < Dirs.Length; i++) Pic(holder, "PerisaiTepi", shield, Ink, new Vector2(0, 1), new Vector2(Dirs[i].x * 4f, -16f + Dirs[i].y * 4f), 120);
            Pic(holder, "Perisai", shield, UiTheme.Accent, new Vector2(0, 1), new Vector2(0, -16), 120);
            OutlinedText(holder, "SIAGA", 100, Cream, 5f, new Vector2(146, 0), new Vector2(620, 112), 6f);
            OutlinedText(holder, "BENCANA", 100, Sunset, 5f, new Vector2(146, -100), new Vector2(620, 112), 6f);
            return holder;
        }

        private static RectTransform Tagline(Transform root, string text)
        {
            RectTransform face; var plate = Plate(root, "Slogan", new Vector2(0, 1), new Vector2(LeftX + 6, -292), new Vector2(660, 64), Cream, 6, 3, out face);
            plate.localRotation = Quaternion.Euler(0, 0, 0.8f);
            var t = Txt(face, text, 26, Ink, TextAlignmentOptions.MidlineLeft, true, "Teks"); t.rectTransform.offsetMin = new Vector2(24, 0); t.rectTransform.offsetMax = new Vector2(-12, 0);
            return plate;
        }

        private static Button Tombol(Transform parent, string label, Vector2 pos, Vector2 size, Color face, Icon icon, Color iconColor, float fontSize, bool primary, System.Action onClick)
        {
            RectTransform faceRt; var root = Plate(parent, "Btn_" + label, new Vector2(0, 1), pos, size, face, primary ? 10 : 8, 4, out faceRt);
            foreach (var g in root.GetComponentsInChildren<Image>()) if (g.name == "Base" || g.name == "Face") g.raycastTarget = true;
            float isz = primary ? 60 : 40, ix = primary ? 30 : 24;
            Pic(faceRt, "Ikon", UiTheme.IconSprite(icon), iconColor, new Vector2(0, 0.5f), new Vector2(ix, 0), isz);
            var t = Txt(faceRt, label, fontSize, Ink, TextAlignmentOptions.MidlineLeft, true, "Label"); t.rectTransform.offsetMin = new Vector2(ix + isz + 18, 0); t.rectTransform.offsetMax = new Vector2(-12, 0);
            var b = root.gameObject.AddComponent<Button>(); b.targetGraphic = faceRt.GetComponent<Image>();
            var cb = b.colors; cb.highlightedColor = primary ? new Color(1f, 0.93f, 0.82f) : new Color(1f, 0.92f, 0.76f); cb.pressedColor = new Color(0.82f, 0.76f, 0.66f); cb.fadeDuration = 0.08f; b.colors = cb;
            root.gameObject.AddComponent<ButtonFx>(); if (onClick != null) b.onClick.AddListener(() => onClick());
            if (primary) faceRt.gameObject.AddComponent<IdleSway>();
            return b;
        }

        private static void Chip(Transform parent, string name, Icon icon, Color iconColor, string text, Vector2 pos)
        {
            RectTransform face; Plate(parent, name, new Vector2(1, 1), pos, new Vector2(176, 64), Cream, 6, 3, out face);
            Pic(face, "Ikon", UiTheme.IconSprite(icon), Ink, new Vector2(0, 0.5f), new Vector2(15, 0), 40);   // garis tepi ikon
            Pic(face, "IkonIsi", UiTheme.IconSprite(icon), iconColor, new Vector2(0, 0.5f), new Vector2(16, 1), 36);
            var t = Txt(face, text, 28, Ink, TextAlignmentOptions.MidlineLeft, true, "Nilai"); t.rectTransform.offsetMin = new Vector2(66, 0); t.rectTransform.offsetMax = new Vector2(-8, 0);
        }

        public static void Build(Canvas canvas, MenuDiorama dio)
        {
            var db = DatabaseManager.Instance; var gm = GameManager.Instance; var root = canvas.transform;

            // ---- kiri: logo + slogan ----
            var logo = Logo(root);
            var slogan = Tagline(root, "Latih keputusanmu saat gempa dan banjir.");

            // ---- kiri: menu ----
            var levels = db.Contents.Levels(); LevelModel next = null;
            foreach (var l in levels) if (db.Progress.IsLevelUnlocked(l) && db.Progress.BestStars(l.level_id) < 1) { next = l; break; }
            bool progressed = db.Save.player_progress.Count > 0;
            string startLabel = progressed && next != null ? "Lanjutkan" : "Mulai Bermain";

            var bStart = Tombol(root, startLabel, new Vector2(LeftX, -386), new Vector2(520, 116), Sunset, Icon.Play, Ink, 42, true, () => { dio.React(Mood.Cheer, 1.5f); gm.SelectedLevelId = next != null ? next.level_id : levels[0].level_id; gm.LoadLevel(gm.SelectedLevelId); });
            Vector2 sz = new Vector2(400, 76); float y = -530f, step = 88f;
            var bLevel = Tombol(root, "Pilih Level", new Vector2(LeftX, y + 0 * step), sz, Cream, Icon.Flag, Ink, 30, false, () => gm.LoadScene(SceneNames.LevelSelect));
            var bEnc = Tombol(root, "Ensiklopedia", new Vector2(LeftX, y + -1 * step), sz, Cream, Icon.Book, Ink, 30, false, () => EncyclopediaPanel.Open(canvas));
            var bBadge = Tombol(root, "Badge", new Vector2(LeftX, y + -2 * step), sz, Cream, Icon.Medal, Ink, 30, false, () => BadgePanel.Open(canvas));
            var bSet = Tombol(root, "Pengaturan", new Vector2(LeftX, y + -3 * step), sz, Cream, Icon.Gear, Ink, 30, false, () => SettingsPanel.Open(canvas));
            var bExit = Tombol(root, "Keluar", new Vector2(LeftX, y + -4 * step), sz, Cream, Icon.Cross, UiTheme.DangerText, 30, false, () => gm.Quit());

            var btns = new[] { bStart, bLevel, bEnc, bBadge, bSet, bExit };
            Mood[] moods = { Mood.Cheer, Mood.Point, Mood.Point, Mood.Cheer, Mood.Point, Mood.Sad };
            for (int i = 0; i < btns.Length; i++)
            {
                int k = i; var hr = btns[i].gameObject.AddComponent<HoverReact>(); hr.OnEnter = () => dio.React(moods[k], 4f); hr.OnExit = () => dio.React(Mood.Wave, 0f);
                var rt = (RectTransform)btns[i].transform; var target = rt.anchoredPosition; UiTween.Slide(rt, target + new Vector2(-70, 0), target, 0.5f, 0.25f + i * 0.07f);
                var cg = btns[i].gameObject.AddComponent<CanvasGroup>(); cg.alpha = 0; UiTween.Fade(cg, 1f, 0.45f);
            }
            var lcg = logo.gameObject.AddComponent<CanvasGroup>(); lcg.alpha = 0; UiTween.Fade(lcg, 1f, 0.5f); UiTween.Slide(logo, logo.anchoredPosition + new Vector2(-50, 0), logo.anchoredPosition, 0.55f);
            var scg = slogan.gameObject.AddComponent<CanvasGroup>(); scg.alpha = 0; UiTween.Fade(scg, 1f, 0.5f, null); UiTween.Slide(slogan, slogan.anchoredPosition + new Vector2(-50, 0), slogan.anchoredPosition, 0.55f, 0.12f);

            // ---- kanan atas: chip status ----
            int stars = db.Progress.TotalStars(), maxStars = levels.Count * 3, badges = db.Save.player_badges.Count, badgeTotal = db.Content.Badges.Count;
            Chip(root, "ChipBadge", Icon.Medal, new Color(0.93f, 0.55f, 0.28f), badges + " / " + badgeTotal, new Vector2(-48, -40));
            Chip(root, "ChipBintang", Icon.Star, new Color(0.98f, 0.78f, 0.22f), stars + " / " + maxStars, new Vector2(-48 - 176 - 14, -40));

            // ---- speech bubble Kak Siaga (mengikuti kepala maskot) ----
            var bub = UiKit.Fixed(root, "Bubble", new Vector2(0, 0), Vector2.zero, new Vector2(640, 172)); bub.pivot = new Vector2(0.5f, 0f); bub.localRotation = Quaternion.Euler(0, 0, -1.2f);
            Ekor(bub, "EkorTepi", Ink, 44f); 
            RectTransform bface; var bplate = UiKit.Full(bub, "Kartu"); BuildPlate(bplate, Cream, 0f, 4f, true, out bface);
            Ekor(bub, "Ekor", Cream, 36f);
            var body = Txt(bface, "", 28, Ink, TextAlignmentOptions.TopLeft, false, "Isi"); body.textWrappingMode = TextWrappingModes.Normal;
            body.rectTransform.offsetMin = new Vector2(30, 18); body.rectTransform.offsetMax = new Vector2(-30, -40);
            RectTransform tface; var tag = Plate(bub, "Nama", new Vector2(0, 1), new Vector2(28, 24), new Vector2(172, 46), Sunset, 4, 3, out tface); tag.localRotation = Quaternion.Euler(0, 0, 2.5f);
            var nm = Txt(tface, "KAK SIAGA", 22, Ink, TextAlignmentOptions.Center, true, "Teks"); nm.characterSpacing = 3;
            var mb = bub.gameObject.AddComponent<MenuBubble>(); mb.Canvas = canvas; mb.Dio = dio; mb.Text = body; body.text = mb.First;
            var bg = bub.gameObject.AddComponent<CanvasGroup>(); bg.alpha = 0; UiTween.Delay(0.9f, () => { UiTween.Fade(bg, 1f, 0.3f); UiTween.Pop(bub, 0.45f); });

            AudioManager.Instance.SetMusicPhase(MusicPhase.Preparation);
            dio.React(Mood.Wave, 0f);
        }

        /// <summary>Ekor speech bubble: belah ketupat membulat di tepi bawah. Dipanggil dua kali (tinta di belakang, krem di depan kartu) agar garis tepi menyatu.</summary>
        private static void Ekor(RectTransform bub, string name, Color color, float size)
        {
            var rt = UiKit.Rect(bub, name, new Vector2(0.56f, 0), new Vector2(0.56f, 0), Vector2.zero, Vector2.zero);
            rt.pivot = new Vector2(0.5f, 0.5f); rt.sizeDelta = new Vector2(size, size); rt.anchoredPosition = new Vector2(0, 8); rt.localRotation = Quaternion.Euler(0, 0, 45);
            var im = rt.gameObject.AddComponent<Image>(); im.sprite = UiTheme.Rounded; im.color = color; im.raycastTarget = false;
        }
    }
}
