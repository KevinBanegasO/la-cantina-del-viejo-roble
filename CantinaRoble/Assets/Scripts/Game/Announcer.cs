using UnityEngine;
using UnityEngine.Accessibility;

namespace Cantina.Game
{
    /// <summary>
    /// Avisos para lectores de pantalla (accesibilidad). Solo habla si el sistema tiene un lector activo y Unity lo
    /// soporta en esa plataforma; en los demas casos no hace nada, asi que es seguro llamarlo siempre.
    /// </summary>
    public static class Announcer
    {
        static string last;
        static float lastTime;

        static bool HasLetter(string t) { foreach (var c in t) if (char.IsLetter(c)) return true; return false; }

        public static void Say(string text)
        {
            if (string.IsNullOrWhiteSpace(text) || !HasLetter(text)) return;   // ignora marcas como "*"
            // Evita repetir el mismo aviso varias veces seguidas (p. ej. al pasar el raton por el mismo boton)
            if (text == last && Time.unscaledTime - lastTime < 0.5f) return;
            try
            {
                if (!AssistiveSupport.isScreenReaderEnabled) return;
                AssistiveSupport.notificationDispatcher?.SendAnnouncement(text);
                last = text;
                lastTime = Time.unscaledTime;
            }
            catch (System.Exception) { /* plataforma sin soporte: se ignora */ }
        }
    }
}
