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

        SalonController salon;
        TextMesh handsLabel;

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
                Pos += dir * (salon.playerSpeed * dt);
                Pos = salon.ResolveCollisions(Pos, Radius);
            }

            if (GameInput.Interact()) salon.TryInteract(Pos);

            Sync();
        }

        void Sync()
        {
            transform.position = CanvasSpace.ToWorld(Pos.x, Pos.y);
            handsLabel.text = Hands.Count == 0 ? "" : string.Join(" ", Hands.ConvertAll(salon.GlassText));
        }
    }
}
