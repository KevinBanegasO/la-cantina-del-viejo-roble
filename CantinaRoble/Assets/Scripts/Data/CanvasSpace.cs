using UnityEngine;

namespace Cantina.Data
{
    /// <summary>
    /// Convierte entre las coordenadas del canvas web (1000x600, origen arriba-izquierda, Y hacia abajo)
    /// y el mundo de Unity (origen en el centro del salon, Y hacia arriba). 1 unidad = 100 px.
    /// </summary>
    public static class CanvasSpace
    {
        public const float PixelsPerUnit = 100f;
        public const float Width = 1000f;
        public const float Height = 600f;

        public static Vector2 ToWorld(float x, float y)
            => new Vector2((x - Width / 2f) / PixelsPerUnit, (Height / 2f - y) / PixelsPerUnit);

        public static Vector2 ToCanvas(Vector2 world)
            => new Vector2(world.x * PixelsPerUnit + Width / 2f, Height / 2f - world.y * PixelsPerUnit);

        public static float ToWorldLength(float pixels) => pixels / PixelsPerUnit;
    }

    public static class ColorUtil
    {
        public static Color Parse(string hex)
            => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta; // magenta = dato mal escrito
    }
}
