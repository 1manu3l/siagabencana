using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SiagaBencana.Gameplay
{
    /// <summary>Pembaca input terpadu: Unity Input System (utama) dengan cadangan Input Manager lama bila proyek memakainya.</summary>
    public static class InputReader
    {
#if ENABLE_INPUT_SYSTEM
        private static bool Held(Key k) { var kb = Keyboard.current; return kb != null && kb[k].isPressed; }
        private static bool Down(Key k) { var kb = Keyboard.current; return kb != null && kb[k].wasPressedThisFrame; }

        public static Vector2 Move()
        {
            float x = (Held(Key.D) || Held(Key.RightArrow) ? 1f : 0f) - (Held(Key.A) || Held(Key.LeftArrow) ? 1f : 0f);
            float y = (Held(Key.W) || Held(Key.UpArrow) ? 1f : 0f) - (Held(Key.S) || Held(Key.DownArrow) ? 1f : 0f);
            var v = new Vector2(x, y); return v.sqrMagnitude > 1f ? v.normalized : v;
        }
        public static bool Run() => Held(Key.LeftShift) || Held(Key.RightShift);
        public static bool Crouch() => Held(Key.C);
        public static bool InteractDown() => Down(Key.E);
        public static bool BagDown() => Down(Key.Tab);
        public static bool PauseDown() => Down(Key.Escape);
        public static bool FlashDown() => Down(Key.F);
        public static int ChoiceDown()
        {
            if (Down(Key.Digit1) || Down(Key.Numpad1)) return 1;
            if (Down(Key.Digit2) || Down(Key.Numpad2)) return 2;
            if (Down(Key.Digit3) || Down(Key.Numpad3)) return 3;
            return 0;
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        public static Vector2 Move() { var v = new Vector2((Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f), (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1f : 0f)); return v.sqrMagnitude > 1f ? v.normalized : v; }
        public static bool Run() => Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        public static bool Crouch() => Input.GetKey(KeyCode.C);
        public static bool InteractDown() => Input.GetKeyDown(KeyCode.E);
        public static bool BagDown() => Input.GetKeyDown(KeyCode.Tab);
        public static bool PauseDown() => Input.GetKeyDown(KeyCode.Escape);
        public static bool FlashDown() => Input.GetKeyDown(KeyCode.F);
        public static int ChoiceDown() { if (Input.GetKeyDown(KeyCode.Alpha1)) return 1; if (Input.GetKeyDown(KeyCode.Alpha2)) return 2; if (Input.GetKeyDown(KeyCode.Alpha3)) return 3; return 0; }
#else
        public static Vector2 Move() => Vector2.zero;
        public static bool Run() => false; public static bool Crouch() => false; public static bool InteractDown() => false;
        public static bool BagDown() => false; public static bool PauseDown() => false; public static bool FlashDown() => false; public static int ChoiceDown() => 0;
#endif
    }
}
