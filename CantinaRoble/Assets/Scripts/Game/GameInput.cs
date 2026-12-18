using UnityEngine;
using UnityEngine.InputSystem;

namespace Cantina.Game
{
    /// <summary>
    /// Entrada del juego en un solo sitio: teclado y mando dan las mismas acciones (accesibilidad: no hace falta raton).
    /// Mando: stick o cruceta = mover, A = interactuar/aceptar, B o Start = pausa/atras, Y = recetario, X = campana.
    /// </summary>
    public static class GameInput
    {
        public enum TouchAction { Bell, Book, Pause, Workshop, Market }

        // Una pulsacion tactil dura dos fotogramas, asi no se pierde aunque la UI se procese despues del jugador
        class Latch
        {
            int frame = -100;
            public void Set() => frame = Time.frameCount;
            public bool Take()
            {
                if (Time.frameCount - frame > 1) return false;
                frame = -100;
                return true;
            }
        }
        static readonly Latch touchBell = new Latch(), touchBook = new Latch(), touchWorkshop = new Latch(), touchMarket = new Latch(), touchPause = new Latch();

        public static void TouchPress(TouchAction action)
        {
            switch (action)
            {
                case TouchAction.Bell: touchBell.Set(); break;
                case TouchAction.Book: touchBook.Set(); break;
                case TouchAction.Pause: touchPause.Set(); break;
                case TouchAction.Workshop: touchWorkshop.Set(); break;
                case TouchAction.Market: touchMarket.Set(); break;
            }
        }

        static Keyboard Kb => Keyboard.current;
        static Gamepad Pad => Gamepad.current;

        public static Vector2 Move()
        {
            var v = Vector2.zero;
            var kb = Kb;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) v.x -= 1;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) v.x += 1;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) v.y -= 1;      // canvas: arriba = Y menor
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) v.y += 1;
            }
            var pad = Pad;
            if (pad != null)
            {
                var stick = pad.leftStick.ReadValue();
                if (stick.magnitude > 0.3f) { v.x += stick.x; v.y -= stick.y; }
                var dpad = pad.dpad.ReadValue();
                v.x += dpad.x; v.y -= dpad.y;
            }
            return v.sqrMagnitude > 1f ? v.normalized : v;
        }

        /// <summary>Actuar sobre lo que haya cerca (botella, vaso, cliente, mesa...).</summary>
        public static bool Interact()
            => (Kb != null && (Kb.eKey.wasPressedThisFrame || Kb.spaceKey.wasPressedThisFrame))
            || (Pad != null && Pad.buttonSouth.wasPressedThisFrame);

        /// <summary>Aceptar en menus y pantallas.</summary>
        public static bool Confirm()
            => (Kb != null && (Kb.enterKey.wasPressedThisFrame || Kb.numpadEnterKey.wasPressedThisFrame || Kb.spaceKey.wasPressedThisFrame))
            || (Pad != null && Pad.buttonSouth.wasPressedThisFrame);

        /// <summary>Pausa, o cerrar lo que este abierto.</summary>
        public static bool Back()
            => (Kb != null && (Kb.escapeKey.wasPressedThisFrame || Kb.pKey.wasPressedThisFrame))
            || (Pad != null && (Pad.startButton.wasPressedThisFrame || Pad.buttonEast.wasPressedThisFrame))
            || touchPause.Take();

        public static bool Book()
            => (Kb != null && Kb.rKey.wasPressedThisFrame) || (Pad != null && Pad.buttonNorth.wasPressedThisFrame) || touchBook.Take();

        /// <summary>Taller de mejoras del tabernero (tecla T, boton izquierdo del mando o boton tactil).</summary>
        public static bool Workshop()
            => (Kb != null && Kb.tKey.wasPressedThisFrame) || (Pad != null && Pad.leftShoulder.wasPressedThisFrame) || touchWorkshop.Take();

        /// <summary>Mercado de ingredientes y recetas (tecla M, boton derecho del mando o boton tactil).</summary>
        public static bool Market()
            => (Kb != null && Kb.mKey.wasPressedThisFrame) || (Pad != null && Pad.rightShoulder.wasPressedThisFrame) || touchMarket.Take();

        public static bool Bell()
            => (Kb != null && Kb.qKey.wasPressedThisFrame) || (Pad != null && Pad.buttonWest.wasPressedThisFrame) || touchBell.Take();

        public static bool MenuShortcut()
            => Kb != null && Kb.mKey.wasPressedThisFrame;

        /// <summary>Tecla numerica 1..9 (elegir noche o mejora).</summary>
        public static bool Digit(int n)
            => Kb != null && n >= 1 && n <= 9 && Kb[(Key)((int)Key.Digit1 + n - 1)].wasPressedThisFrame;

        // Navegacion por menus (una pulsacion = un paso)
        public static bool NavUp() => Pressed(k => k.upArrowKey, k => k.wKey, p => p.dpad.up);
        public static bool NavDown() => Pressed(k => k.downArrowKey, k => k.sKey, p => p.dpad.down);
        public static bool NavLeft() => Pressed(k => k.leftArrowKey, k => k.aKey, p => p.dpad.left);
        public static bool NavRight() => Pressed(k => k.rightArrowKey, k => k.dKey, p => p.dpad.right);

        static bool Pressed(System.Func<Keyboard, UnityEngine.InputSystem.Controls.KeyControl> a,
                            System.Func<Keyboard, UnityEngine.InputSystem.Controls.KeyControl> b,
                            System.Func<Gamepad, UnityEngine.InputSystem.Controls.ButtonControl> pad)
            => (Kb != null && (a(Kb).wasPressedThisFrame || b(Kb).wasPressedThisFrame))
            || (Pad != null && pad(Pad).wasPressedThisFrame);
    }
}
