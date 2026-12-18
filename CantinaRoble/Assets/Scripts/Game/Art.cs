using System.Collections.Generic;
using UnityEngine;

namespace Cantina.Game
{
    /// <summary>
    /// Arte del salon: busca PNG en Resources/Art/&lt;nombre&gt;. Si el sprite existe se usa; si no, el juego sigue con las
    /// formas grises. Asi el arte se puede ir sumando pieza a pieza (lista y medidas en docs/ARTE.md).
    /// </summary>
    public static class Art
    {
        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        public static Sprite Get(string name)
        {
            if (cache.TryGetValue(name, out var cached) && cached != null) return cached;
            Sprite sprite = Resources.Load<Sprite>("Art/" + name);
            if (sprite == null)
            {
                var tex = Resources.Load<Texture2D>("Art/" + name);          // PNG importado como textura normal
                if (tex != null)
                {
                    tex.filterMode = FilterMode.Bilinear;
                    sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                }
            }
            // Solo se guardan los que existen: con la recarga de dominio desactivada (Enter Play Mode Options) la cache sobrevive
            // entre ejecuciones, y un «no existe» guardado ocultaria el arte que se anade despues.
            if (sprite != null) cache[name] = sprite;
            return sprite;
        }

        /// <summary>Escala uniforme para que el sprite quepa en la caja <paramref name="box"/> (unidades de mundo).</summary>
        public static Vector3 Fit(Sprite sprite, Vector2 box)
        {
            var size = sprite.bounds.size;
            float s = Mathf.Min(box.x / size.x, box.y / size.y);
            return new Vector3(s, s, 1f);
        }

        /// <summary>
        /// Rellena la caja entera estirando cada eje por separado. Para el fondo del salon: una imagen 3:2 se estira un 11 % a lo ancho
        /// hasta 5:3, asi las posiciones del arte (estanteria, pared) coinciden con las del juego sin recortar nada.
        /// </summary>
        public static Vector3 Stretch(Sprite sprite, Vector2 box)
        {
            var size = sprite.bounds.size;
            return new Vector3(box.x / size.x, box.y / size.y, 1f);
        }

        /// <summary>Como Fit, pero rellena toda la caja (para suelos y paredes).</summary>
        public static Vector3 Cover(Sprite sprite, Vector2 box)
        {
            var size = sprite.bounds.size;
            float s = Mathf.Max(box.x / size.x, box.y / size.y);
            return new Vector3(s, s, 1f);
        }
    }
}
