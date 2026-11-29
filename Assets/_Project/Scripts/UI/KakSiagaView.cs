using UnityEngine;
using UnityEngine.UI;

namespace SiagaBencana.UI
{
    /// <summary>Maskot Kak Siaga dari bentuk UI (helm hijau, rompi kuning), dipakai di menu, tips, dan debrief.</summary>
    public static class KakSiagaView
    {
        public static RectTransform Create(Transform parent, float size, Vector2 anchor, Vector2 pos)
        {
            var root = UiKit.Fixed(parent, "KakSiaga", anchor, pos, new Vector2(size, size));
            void Shape(string n, Sprite sp, Color c, Vector2 center, Vector2 sz, bool sliced = false)
            {
                var rt = UiKit.Fixed(root, n, new Vector2(0.5f, 0.5f), center * size, sz * size); var im = rt.gameObject.AddComponent<Image>(); im.sprite = sp; im.color = c; im.raycastTarget = false; if (sliced) im.type = Image.Type.Sliced;
            }
            Shape("Body", UiTheme.Rounded, new Color(0.23f, 0.56f, 0.92f), new Vector2(0, -0.24f), new Vector2(0.56f, 0.46f), true);
            Shape("Vest", UiTheme.Rounded, UiTheme.Gold, new Vector2(0, -0.27f), new Vector2(0.34f, 0.4f), true);
            Shape("Stripe", UiTheme.Rounded, Color.white, new Vector2(0, -0.2f), new Vector2(0.34f, 0.05f), true);
            Shape("ArmL", UiTheme.Rounded, new Color(0.23f, 0.56f, 0.92f), new Vector2(-0.34f, -0.22f), new Vector2(0.14f, 0.34f), true);
            Shape("ArmR", UiTheme.Rounded, new Color(0.23f, 0.56f, 0.92f), new Vector2(0.34f, -0.22f), new Vector2(0.14f, 0.34f), true);
            Shape("Head", UiTheme.Circle, new Color(0.9f, 0.68f, 0.52f), new Vector2(0, 0.13f), new Vector2(0.46f, 0.46f));
            Shape("Helmet", UiTheme.Circle, UiTheme.Accent, new Vector2(0, 0.26f), new Vector2(0.5f, 0.4f));
            Shape("Brim", UiTheme.Rounded, UiTheme.Accent, new Vector2(0, 0.17f), new Vector2(0.56f, 0.07f), true);
            Shape("Face", UiTheme.Circle, new Color(0.9f, 0.68f, 0.52f), new Vector2(0, 0.09f), new Vector2(0.38f, 0.3f));
            Shape("EyeL", UiTheme.Circle, new Color(0.15f, 0.1f, 0.1f), new Vector2(-0.07f, 0.1f), new Vector2(0.05f, 0.06f));
            Shape("EyeR", UiTheme.Circle, new Color(0.15f, 0.1f, 0.1f), new Vector2(0.07f, 0.1f), new Vector2(0.05f, 0.06f));
            Shape("Smile", UiTheme.Rounded, new Color(0.6f, 0.25f, 0.2f), new Vector2(0, 0.0f), new Vector2(0.12f, 0.03f), true);
            return root;
        }
    }
}
