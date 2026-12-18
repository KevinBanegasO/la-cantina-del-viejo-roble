using UnityEngine;

namespace Cantina.Game
{
    /// <summary>
    /// Anima a un personaje sin esqueleto: rebote y balanceo al caminar, inclinacion hacia donde va, sombra bajo los pies y,
    /// si existen, sprites de espalda y de lado para que mire hacia donde camina.
    ///
    /// Arte opcional (docs/ARTE.md), junto al sprite de frente <c>nombre</c>:
    ///   <c>nombre_espalda</c>: de espalda (camina hacia arriba).
    ///   <c>nombre_lado</c>: de perfil MIRANDO A LA DERECHA (se voltea solo al ir a la izquierda).
    /// Los que falten se sustituyen por el de frente. Con alto contraste solo se mueve la forma plana.
    /// Con «reducir movimiento» no hay rebote ni balanceo; la orientacion si cambia.
    /// </summary>
    public class WalkAnimator
    {
        enum Face { Down, Up, Side }

        /// <summary>Caja de los personajes en unidades de mundo (el sprite se ajusta a ella sin deformarse).</summary>
        public static readonly Vector2 CharacterBox = new Vector2(0.68f, 0.92f);

        const float RefSpeed = 235f;        // velocidad del tabernero (px/s): referencia para el ritmo de pasos y la inclinacion
        const float MoveThreshold = 25f;    // por debajo de esto se considera parado
        const float BobHeight = 0.035f;     // unidades de mundo (~3,5 px de juego)
        const float SwayDegrees = 3.5f;
        const float LeanDegrees = 5f;

        readonly SalonController salon;
        readonly SpriteRenderer body;
        readonly Vector2 box;
        readonly Sprite front, back, side;
        readonly Transform shadow;
        readonly SpriteRenderer shadowRenderer;
        readonly int baseOrder;

        Vector2 last;
        bool hasLast;
        Vector2 smoothVel;
        float phase, moveBlend, idleTime;
        Face face = Face.Down;
        bool facingLeft;
        Face restFace = Face.Down;     // hacia donde mira cuando esta quieto (sentado: hacia la mesa o la barra)
        bool restLeft;
        Vector2 restOffset, curOffset;   // sentado en una mesa se corre hacia fuera de ella (unidades de mundo)
        bool restBehind;                 // sentado arriba de la mesa: se dibuja por detras del tablero

        public WalkAnimator(SalonController owner, SpriteRenderer bodyRenderer, string artName, Vector2 spriteBox, float shadowWidth = 0.62f)
        {
            salon = owner;
            body = bodyRenderer;
            box = spriteBox;
            front = Art.Get(artName);
            back = Art.Get(artName + "_espalda");
            side = Art.Get(artName + "_lado");

            baseOrder = body.sortingOrder;
            var sh = Greybox.Circle("Sombra", body.transform.parent, new Vector2(0f, -0.4f), 1f, new Color(0f, 0f, 0f, 0.28f), body.sortingOrder - 1);
            shadow = sh.transform;
            shadowRenderer = sh;
            shadow.localScale = new Vector3(shadowWidth, shadowWidth * 0.34f, 1f);
        }

        /// <summary>
        /// Hacia donde mira al quedarse quieto, como direccion en pixeles del canvas (Y hacia abajo):
        /// sentado en una silla, hacia la mesa; en un taburete, hacia la barra. Sin llamarlo, mira al frente.
        /// </summary>
        public void SetRestFacing(Vector2 lookDirection, float push = 0f)
        {
            float ax = Mathf.Abs(lookDirection.x), ay = Mathf.Abs(lookDirection.y);
            if (ax > ay * 1.2f) { restFace = Face.Side; restLeft = lookDirection.x < 0f; }
            else restFace = lookDirection.y < 0f ? Face.Up : Face.Down;

            // Con push > 0 (sentado en una mesa) el cuerpo se corre hacia el lado contrario al que mira, para no montarse sobre el tablero.
            // El que se sienta arriba (mira hacia abajo) queda detras de la mesa; el de abajo, delante.
            restOffset = restFace == Face.Down ? new Vector2(0f, push)
                       : restFace == Face.Up ? new Vector2(0f, -push)
                       : new Vector2(restLeft ? push : -push, 0f);
            restBehind = push > 0f && restFace == Face.Down;
        }

        /// <summary>Desplazamiento actual del cuerpo (sentado en una mesa), para que la barra y el texto de encima lo acompanen.</summary>
        public Vector2 Offset => curOffset;

        /// <summary>Llamar una vez por fotograma con la posicion actual (pixeles del canvas) mientras se juega.</summary>
        public void Tick(Vector2 pos, float dt)
        {
            if (dt <= 0f) return;
            if (!hasLast) { last = pos; hasLast = true; }
            var vel = (pos - last) / dt;
            last = pos;
            smoothVel = Vector2.Lerp(smoothVel, vel, 1f - Mathf.Exp(-12f * dt));

            float speed = smoothVel.magnitude;
            bool moving = speed > MoveThreshold;
            moveBlend = Mathf.MoveTowards(moveBlend, moving ? 1f : 0f, dt * 8f);
            idleTime = moving ? 0f : idleTime + dt;
            if (moving) phase += dt * (speed / RefSpeed) * 9f;

            UpdateFacing(moving);
            Apply(dt);
        }

        void UpdateFacing(bool moving)
        {
            if (moving)
            {
                float ax = Mathf.Abs(smoothVel.x), ay = Mathf.Abs(smoothVel.y);
                if (ax > ay * 1.25f) { face = Face.Side; facingLeft = smoothVel.x < 0f; }
                else if (ay > ax * 1.25f) face = smoothVel.y < 0f ? Face.Up : Face.Down;   // en el canvas, arriba = Y menor
            }
            else if (idleTime > 0.25f) { face = restFace; facingLeft = restLeft; }           // quieto: mira hacia donde descansa
        }

        void Apply(float dt)
        {
            bool plain = salon.HighContrast;
            bool calm = GameSession.Settings.calm;

            float bob = 0f, sway = 0f;
            if (!calm)
            {
                bob = Mathf.Abs(Mathf.Sin(phase)) * BobHeight * moveBlend;
                sway = Mathf.Sin(phase) * SwayDegrees * moveBlend;
            }
            float lean = -Mathf.Clamp(smoothVel.x / RefSpeed, -1f, 1f) * LeanDegrees * moveBlend;
            if (calm) lean = 0f;

            bool resting = idleTime > 0.25f;
            curOffset = Vector2.MoveTowards(curOffset, resting ? restOffset : Vector2.zero, dt * 0.8f);   // se corre suavemente al sentarse
            body.transform.localPosition = new Vector3(curOffset.x, curOffset.y + bob, 0f);
            int order = resting && restBehind ? -39 : baseOrder;
            if (body.sortingOrder != order) { body.sortingOrder = order; shadowRenderer.sortingOrder = order - 1; }
            body.transform.localRotation = Quaternion.Euler(0f, 0f, sway + lean);
            shadow.gameObject.SetActive(true);

            if (plain || front == null) { body.flipX = false; return; }

            Sprite want = face == Face.Up && back != null ? back
                        : face == Face.Side && side != null ? side
                        : front;
            if (body.sprite != want)
            {
                body.sprite = want;
                body.transform.localScale = Art.Fit(want, box);
            }
            body.flipX = face == Face.Side && side != null && facingLeft;
        }
    }
}
