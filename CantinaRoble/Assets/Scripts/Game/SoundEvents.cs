using System;

namespace Cantina.Game
{
    public enum SoundEvent { Pour, Coins, Bell, Brawl, Meow, Trash, Voice }

    /// <summary>
    /// Punto unico por el que pasan los sonidos del juego: AudioManager los reproduce y GameUI los subtitula (accesibilidad).
    /// El parametro afina el sonido: tono de la botella (Pour), frecuencia de la campana (Bell) o voz del cliente (Voice); 0 = por defecto.
    /// </summary>
    public static class SoundEvents
    {
        public static event Action<SoundEvent, float> Played;

        public static void Play(SoundEvent e, float param = 0f) => Played?.Invoke(e, param);

        /// <summary>Clave del subtitulo (las mismas que usa la web: caption.pour, caption.coins...).</summary>
        public static string CaptionKey(SoundEvent e) => "caption." + e.ToString().ToLowerInvariant();

        /// <summary>La voz de los clientes no se subtitula: su texto ya sale sobre el cliente (como en la web).</summary>
        public static bool HasCaption(SoundEvent e) => e != SoundEvent.Voice;
    }
}
