using System;
using System.Collections.Generic;
using UnityEngine;
using Cantina.Data;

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
        TextMesh handsLabel;
        List<Vector2> path;
        int pathIndex;
        WalkTarget target;
        float stuckTime;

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
            bool art = salon.ApplyArt(body, "jugador", box: new Vector2(0.55f, 0.75f));
            var tag = Greybox.Label("Jugador", transform, Vector2.zero, "TU", Color.black, 21, 0.035f);
            tag.gameObject.SetActive(!art || salon.HighContrast);
            handsLabel = Greybox.Label("Manos", transform, new Vector2(0f, 0.38f), "", new Color(1f, 0.93f, 0.6f), 22, 0.035f);
            Sync();
        }

        void Update()
        {
            if (!salon.Playing) { Sync(); return; }

            float dt = Mathf.Min(Time.deltaTime, MaxDt);
            var dir = GameInput.Move();
            if (dir != Vector2.zero)
            {
                if (path != null) StopWalking();                       // teclado o mando mandan sobre el camino
                Pos += dir * (salon.playerSpeed * dt);
                Pos = salon.ResolveCollisions(Pos, Radius);
            }
            else if (path != null)
            {
                if (target != null && target.inReach(Pos)) Arrive();    // ya a su alcance: no hace falta seguir
                else FollowPath(dt);
            }

            if (GameInput.Interact()) salon.TryInteract(Pos);

            Sync();
        }

        void FollowPath(float dt)
        {
            var wp = path[pathIndex];
            var delta = wp - Pos;
            float step = salon.playerSpeed * dt;
            var before = Pos;
            if (delta.magnitude <= step)
            {
                Pos = wp;
                pathIndex++;
            }
            else Pos += delta / delta.magnitude * step;
            Pos = salon.ResolveCollisions(Pos, Radius);

            // Si algo lo frena (una silla, otro cliente) no se queda empujando para siempre
            stuckTime = (Pos - before).magnitude < step * 0.3f ? stuckTime + dt : 0f;
            if (stuckTime > 0.6f) { StopWalking(); return; }
            if (pathIndex >= path.Count) Arrive();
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
            handsLabel.text = Hands.Count == 0 ? "" : string.Join(" ", Hands.ConvertAll(salon.GlassText));
        }
    }
}
