using System;

namespace Cantina.Game
{
    public enum SoundEvent { Pour, Coins, Bell, Brawl, Meow, Trash }

    /// <summary>
    /// Punto unico por el que pasan los sonidos del juego. Hoy solo alimenta los subtitulos de accesibilidad;
    /// cuando llegue el audio real (fase 9) se suscribira aqui para reproducir los clips.
    /// </summary>
    public static class SoundEvents
    {
        public static event Action<SoundEvent> Played;

        public static void Play(SoundEvent e) => Played?.Invoke(e);

        /// <summary>Clave del subtitulo (las mismas que usa la web: caption.pour, caption.coins...).</summary>
        public static string CaptionKey(SoundEvent e) => "caption." + e.ToString().ToLowerInvariant();
    }
}
