using System;
using System.Collections.Generic;
using UnityEngine;
using Cantina.Data;
using Cantina.Rules;

namespace Cantina.Game
{
    /// <summary>
    /// Jugador del prototipo: movimiento con WASD/flechas, colisiones del salon (portadas de collisions.js)
    /// e interaccion con E/Espacio. La posicion se guarda en pixeles del canvas web (Y hacia abajo) para
    /// conservar identicas las distancias de la web; el transform se actualiza a unidades de mundo.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        public const float Radius = 17f;
        const float MaxDt = 0.05f;
        const float Accel = 1800f;           // px/s^2: unos 0,13 s hasta la velocidad maxima, y lo mismo al frenar

        public Vector2 Pos;                                  // pixeles del canvas
        public readonly List<List<string>> Hands = new List<List<string>>();

        /// <summary>Algo que usar al llegar: se interactua en cuanto el jugador queda a su alcance (igual que con el teclado).</summary>
        public class WalkTarget
        {
            public Vector2 goal;                       // adonde caminar (pixeles del canvas)
            public Func<Vector2, bool> inReach;        // desde esta posicion ya se puede usar
            public Func<bool> use;
        }

        SalonController salon;
        // Huecos de las manos sobre la cabeza: uno por mano, con un punto de color por ingrediente o el icono de la bebida terminada
        class HandSlot { public SpriteRenderer border, fill, icon; public readonly List<SpriteRenderer> dots = new List<SpriteRenderer>(); public string sig; }
        readonly List<HandSlot> slots = new List<HandSlot>();
        const float SlotY = 0.7f, SlotSize = 0.2f, SlotGap = 0.235f;
        List<Vector2> path;
        int pathIndex;
        WalkTarget target;
        float stuckTime;
        Vector2 vel;
        WalkAnimator anim;

        public bool Walking => path != null;

        /// <summary>Camina por los puntos dados (clic o toque) y usa el objetivo al llegar a su alcance.</summary>
        public void WalkTo(List<Vector2> points, WalkTarget goal)
        {
            path = points;
            pathIndex = 0;
            target = goal;
            stuckTime = 0f;
        }

        public void StopWalking()
        {
            path = null;
            target = null;
            salon.HideTapMarker();
        }

        public void Init(SalonController owner, Vector2 startPos)
        {
            salon = owner;
            Pos = startPos;
            var body = Greybox.Circle("Cuerpo", transform, Vector2.zero, CanvasSpace.ToWorldLength(Radius * 2f), new Color(0.38f, 0.65f, 0.98f), 20);
            salon.RegisterTint(body, new Color(0f, 1f, 1f));
            bool art = salon.ApplyArt(body, "jugador", box: WalkAnimator.CharacterBox);
            var tag = Greybox.Label("Jugador", transform, Vector2.zero, "TU", Color.black, 21, 0.035f);
            tag.gameObject.SetActive(!art || salon.HighContrast);
            anim = new WalkAnimator(salon, body, "jugador", WalkAnimator.CharacterBox);
            Sync();
        }

        void Update()
        {
            if (!salon.Playing) { vel = Vector2.zero; Sync(); return; }

            float dt = Mathf.Min(Time.deltaTime, MaxDt);
            float speed = salon.playerSpeed;
            var dir = GameInput.Move();
            Vector2 desired = Vector2.zero;
            if (dir != Vector2.zero)
            {
                if (path != null) StopWalking();                       // teclado o mando mandan sobre el camino
                desired = dir * speed;
            }
            else if (path != null)
            {
                if (target != null && target.inReach(Pos)) Arrive();    // ya a su alcance: no hace falta seguir
                else desired = PathVelocity(speed);
            }

            // Arranque y parada suaves: la velocidad sube y baja en vez de saltar de 0 a la maxima
            vel = Vector2.MoveTowards(vel, desired, Accel * dt);
            if (vel != Vector2.zero)
            {
                var before = Pos;
                Pos += vel * dt;
                Pos = salon.ResolveCollisions(Pos, Radius);

                // Si algo lo frena (una silla, otro cliente) no se queda empujando para siempre
                if (path != null)
                {
                    float expected = desired.magnitude * dt;
                    stuckTime = expected > 0f && (Pos - before).magnitude < expected * 0.3f ? stuckTime + dt : 0f;
                    if (stuckTime > 0.6f) StopWalking();
                }
            }

            if (GameInput.Interact()) salon.TryInteract(Pos);

            anim.Tick(Pos, dt);
            Sync();
        }

        /// <summary>
        /// Velocidad deseada hacia el siguiente punto del camino. Las esquinas se redondean (se cambia de punto un poco antes)
        /// y se frena al acercarse al ultimo para no pasarse ni llegar en seco.
        /// </summary>
        Vector2 PathVelocity(float speed)
        {
            while (path != null && pathIndex < path.Count)
            {
                var delta = path[pathIndex] - Pos;
                float d = delta.magnitude;
                bool last = pathIndex == path.Count - 1;
                if (d <= (last ? 2f : 8f)) { pathIndex++; continue; }
                float v = last ? Mathf.Min(speed, Mathf.Max(30f, d * 9f)) : speed;
                return delta / d * v;
            }
            Arrive();
            return Vector2.zero;
        }

        void Arrive()
        {
            var t = target;
            StopWalking();
            if (t != null && t.inReach(Pos)) t.use();
        }

        void Sync()
        {
            transform.position = CanvasSpace.ToWorld(Pos.x, Pos.y);
            UpdateSlots();
        }

        void UpdateSlots()
        {
            int n = salon.maxHands;
            if (slots.Count != n)
            {
                foreach (var s in slots)
                {
                    if (s.border != null) Destroy(s.border.gameObject);
                    if (s.icon != null) Destroy(s.icon.gameObject);
                    foreach (var d in s.dots) if (d != null) Destroy(d.gameObject);
                }
                slots.Clear();
                for (int i = 0; i < n; i++)
                {
                    float x = (i - (n - 1) / 2f) * SlotGap;
                    var s = new HandSlot();
                    s.border = Greybox.Rect("HuecoBorde" + i, transform, new Vector2(x, SlotY), new Vector2(SlotSize + 0.03f, SlotSize + 0.03f), new Color(0.79f, 0.54f, 0.18f, 0.9f), 30);
                    s.fill = Greybox.Rect("HuecoFondo", s.border.transform, Vector2.zero, new Vector2(SlotSize / (SlotSize + 0.03f), SlotSize / (SlotSize + 0.03f)), new Color(0.06f, 0.03f, 0.02f, 0.9f), 31);
                    s.fill.transform.localPosition = Vector3.zero;
                    s.icon = Greybox.Rect("HuecoIcono", transform, new Vector2(x, SlotY), new Vector2(SlotSize * 0.9f, SlotSize * 0.9f), Color.white, 33);
                    s.icon.gameObject.SetActive(false);
                    slots.Add(s);
                }
            }

            for (int i = 0; i < slots.Count; i++)
            {
                var s = slots[i];
                var glass = i < Hands.Count ? Hands[i] : null;
                var recipe = glass != null ? GameRules.IdentifyDrink(glass) : null;
                string sig = glass == null ? "" : string.Join(",", glass) + "|" + (recipe != null ? recipe.id : "");
                if (sig == s.sig) continue;
                s.sig = sig;
                s.border.color = glass == null ? new Color(0.79f, 0.54f, 0.18f, 0.45f) : new Color(0.79f, 0.54f, 0.18f, 0.95f);
                foreach (var d in s.dots) if (d != null) Destroy(d.gameObject);
                s.dots.Clear();
                if (recipe != null)
                {
                    s.icon.sprite = RecipeIcons.GetSprite(recipe);
                    s.icon.gameObject.SetActive(true);
                }
                else
                {
                    s.icon.gameObject.SetActive(false);
                    if (glass == null) continue;
                    float x0 = s.border.transform.localPosition.x;
                    for (int k = 0; k < glass.Count; k++)
                    {
                        var ing = GameDatabase.GetIngredient(glass[k]);
                        float dx = (k - (glass.Count - 1) / 2f) * 0.05f;
                        s.dots.Add(Greybox.Circle("Punto", transform, new Vector2(x0 + dx, SlotY), 0.055f, ing != null ? ing.Color : Color.gray, 33));
                    }
                }
            }
        }
    }
}
