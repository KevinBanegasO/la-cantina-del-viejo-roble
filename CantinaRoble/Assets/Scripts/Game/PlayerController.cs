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
        // Huecos de las manos sobre la cabeza: uno por mano
        readonly List<GlassBadge> slots = new List<GlassBadge>();
        const float SlotSize = 0.27f, SlotGap = 0.29f;
        CharacterRig rig;
        float nextStep;
        List<Vector2> path;
        int pathIndex;
        WalkTarget target;
        float stuckTime;
        Vector2 vel;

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
            rig = new CharacterRig(transform, "jugador", body, 9, 1.06f);
            bool art = rig.Valid;
            if (!art) rig = new CharacterRig(transform, "", null, 9);
            var tag = Greybox.Label("Jugador", transform, Vector2.zero, "TU", Color.black, 21, 0.035f);
            tag.gameObject.SetActive(!art || salon.HighContrast);
            Sync();
        }

        void Update()
        {
            if (!salon.Playing) { vel = Vector2.zero; if (salon.Phase != SalonPhase.Paused) rig.TickIdle(Mathf.Min(Time.deltaTime, MaxDt)); Sync(); return; }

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

            rig.Tick(Pos, dt);
            rig.SetDepth(Pos.y, salon.BehindTable(Pos));
            if (vel.magnitude > 60f && (nextStep -= dt) <= 0f) { nextStep = 0.2f; Fx.Dust((Vector2)transform.position + new Vector2(0f, -0.4f)); }
            Sync();
        }

        /// <summary>Gesto hacia algo del salon (pixeles del canvas): se gira y extiende el brazo, se agacha...</summary>
        public void Act(Gesture g, Vector2 at, float seconds = 0.45f)
        {
            rig.LookAt(at - Pos, seconds);
            rig.Play(g, seconds);
        }

        /// <summary>Mano con la que sirve, en el mundo.</summary>
        public Vector2 Hand => rig.HandPosition();
        /// <summary>Centro del cuerpo en el mundo.</summary>
        public Vector2 Body => transform.position;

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
            var w = CanvasSpace.ToWorld(Pos.x, Pos.y);
            transform.position = new Vector3(w.x, w.y, -Pos.y * 0.0005f);
            UpdateSlots();
        }

        void UpdateSlots()
        {
            int n = salon.maxHands;
            if (slots.Count != n)
            {
                foreach (var s in slots) s.Destroy();
                slots.Clear();
                for (int i = 0; i < n; i++) slots.Add(new GlassBadge(transform, SlotSize, 30 + i * 3));
            }
            for (int i = 0; i < slots.Count; i++)
                slots[i].Set(i < Hands.Count ? Hands[i] : null, new Vector2((i - (n - 1) / 2f) * SlotGap, salon.HighContrast ? 0.38f : rig.Top + 0.2f));
        }
    }
}
