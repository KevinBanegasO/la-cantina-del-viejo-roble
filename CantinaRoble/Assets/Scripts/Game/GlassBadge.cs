using System.Collections.Generic;
using UnityEngine;
using Cantina.Data;
using Cantina.Rules;

namespace Cantina.Game
{
    /// <summary>
    /// Chapa redonda con lo que hay en un vaso: un punto de color por ingrediente o el icono de la bebida ya terminada.
    /// La usan las manos del tabernero y el vaso mezclador de la barra.
    /// </summary>
    public class GlassBadge
    {
        readonly Transform root;
        readonly SpriteRenderer plate, icon;
        readonly List<SpriteRenderer> dots = new List<SpriteRenderer>();
        readonly float size;
        string signature;
        float pop = 1f;

        public GlassBadge(Transform parent, float diameter, int order)
        {
            size = diameter;
            root = new GameObject("Chapa").transform;
            root.SetParent(parent, false);
            var art = Art.Get("mano");
            plate = Greybox.Circle("Plato", root, Vector2.zero, diameter, new Color(1f, 0.97f, 0.9f), order);
            if (art != null) { plate.sprite = art; plate.color = Color.white; plate.transform.localScale = Art.Fit(art, new Vector2(diameter, diameter)); }
            icon = Greybox.Rect("Bebida", root, Vector2.zero, new Vector2(diameter * 0.8f, diameter * 0.8f), Color.white, order + 1);
            icon.enabled = false;
        }

        public void Destroy() { if (root != null) Object.Destroy(root.gameObject); }

        /// <summary>glass null = hueco vacio (se ve apagado, o nada si hideEmpty).</summary>
        public void Set(List<string> glass, Vector2 localPos, bool hideEmpty = false)
        {
            bool empty = glass == null || glass.Count == 0;
            bool show = !(empty && hideEmpty);
            if (root.gameObject.activeSelf != show) root.gameObject.SetActive(show);
            if (!show) { signature = ""; return; }
            root.localPosition = localPos;
            pop = GameSession.Settings.calm ? 1f : Mathf.MoveTowards(pop, 1f, Time.deltaTime * 4.5f);
            float s = 1f + 0.4f * Mathf.Sin(pop * Mathf.PI) * (1f - pop);
            root.localScale = new Vector3(s, s, 1f);

            string sig = empty ? "" : string.Join(",", glass);
            if (sig == signature) return;
            signature = sig;
            pop = 0f;
            var recipe = empty ? null : GameRules.IdentifyDrink(glass);
            plate.color = new Color(1f, 1f, 1f, empty ? 0.5f : 1f);
            icon.enabled = recipe != null;
            foreach (var d in dots) if (d != null) Object.Destroy(d.gameObject);
            dots.Clear();
            if (recipe != null) { icon.sprite = RecipeIcons.GetSprite(recipe); return; }
            if (empty) return;
            float gap = Mathf.Min(size * 0.27f, size * 0.62f / glass.Count), dot = Mathf.Min(size * 0.27f, gap * 1.05f);
            for (int k = 0; k < glass.Count; k++)
            {
                var ing = GameDatabase.GetIngredient(glass[k]);
                float x = (k - (glass.Count - 1) / 2f) * gap;
                dots.Add(Greybox.Circle("Borde", root, new Vector2(x, 0f), dot * 1.35f, new Color(0.17f, 0.08f, 0.04f), plate.sortingOrder + 1));
                dots.Add(Greybox.Circle("Punto", root, new Vector2(x, 0f), dot, ing != null ? ing.Color : Color.gray, plate.sortingOrder + 2));
            }
        }
    }
}
