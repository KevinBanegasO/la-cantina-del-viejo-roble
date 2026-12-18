using UnityEngine;
using Cantina.Data;
using Cantina.Rules;

namespace Cantina.Game
{
    public enum CustomerState { Entering, Seated, Leaving }

    /// <summary>
    /// Cliente del prototipo: entra por la derecha, se sienta, pide una receta y pierde paciencia.
    /// Maquina de estados reducida de customers.js (sin grupos ni peleas; eso es de la fase 4).
    /// </summary>
    public class Customer : MonoBehaviour
    {
        const float WalkSpeed = 130f;   // px/s
        const float MaxDt = 0.05f;
        const float BarWidth = 0.45f;

        public CustomerState State { get; private set; } = CustomerState.Entering;
        public CustomerTypeDef Type { get; private set; }
        public RecipeDef Recipe { get; private set; }
        public Stool Stool { get; private set; }
        public Chair Chair { get; private set; }
        public float Patience { get; private set; }
        public float MaxPatience { get; private set; }
        public Vector2 Pos;                                   // pixeles del canvas

        SalonController salon;
        NightDef night;
        Vector2 target;
        SpriteRenderer barFill;
        TextMesh orderLabel;
        string displayName;

        public void Init(SalonController owner, NightDef nightDef, CustomerTypeDef type, RecipeDef recipe,
                         Stool stool, Chair chair, Color shirt, string customerName)
        {
            salon = owner;
            night = nightDef;
            Type = type;
            Recipe = recipe;
            Stool = stool;
            Chair = chair;
            displayName = customerName;
            MaxPatience = GameRules.MaxPatience(nightDef, type);
            Patience = MaxPatience;

            target = stool != null ? stool.pos : chair.pos;
            Pos = new Vector2(CanvasSpace.Width + 30f, Mathf.Clamp(target.y, 95f, 545f));
            if (stool != null) stool.occupant = this;
            if (chair != null) chair.occupant = this;

            Greybox.Circle("Cuerpo", transform, Vector2.zero, 0.34f, shirt, 15);
            Greybox.Label("Inicial", transform, Vector2.zero, type.label.Substring(0, 1), Color.black, 16, 0.035f);
            orderLabel = Greybox.Label("Pedido", transform, new Vector2(0f, 0.52f), "", Color.white, 17, 0.03f);
            Greybox.Rect("BarraFondo", transform, new Vector2(0f, 0.27f), new Vector2(BarWidth, 0.06f), new Color(0f, 0f, 0f, 0.7f), 16);
            barFill = Greybox.Rect("BarraPaciencia", transform, new Vector2(0f, 0.27f), new Vector2(BarWidth, 0.05f), Color.green, 17);
            Sync();
        }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, MaxDt);
            switch (State)
            {
                case CustomerState.Entering:
                    if (MoveTowards(target, dt)) Sit();
                    break;
                case CustomerState.Seated:
                    Patience -= dt;
                    if (Patience <= 0f) LeaveAngry();
                    break;
                case CustomerState.Leaving:
                    MoveTowards(target, dt, 1.2f);
                    if (Pos.x > CanvasSpace.Width + 40f) Destroy(gameObject);
                    break;
            }
            Sync();
        }

        bool MoveTowards(Vector2 to, float dt, float speedMult = 1f)
        {
            var step = WalkSpeed * speedMult * dt;
            var delta = to - Pos;
            if (delta.magnitude <= step) { Pos = to; return true; }
            Pos += delta.normalized * step;
            return false;
        }

        void Sit()
        {
            State = CustomerState.Seated;
            if (Type.greet != null && Type.greet.Length > 0)
                Greybox.Float(Type.greet[Random.Range(0, Type.greet.Length)], Pos + Vector2.down * 30f, Color.white);
        }

        /// <summary>El jugador sirvio la bebida pedida: se libera el asiento y el cliente se va contento.</summary>
        public void LeaveHappy()
        {
            if (Type.thanks != null && Type.thanks.Length > 0)
                Greybox.Float(Type.thanks[Random.Range(0, Type.thanks.Length)], Pos + Vector2.down * 50f, new Color(0.6f, 1f, 0.6f));
            StartLeaving();
        }

        void LeaveAngry()
        {
            if (Stool != null) salon.AddReputation(-night.stoolPenalty);   // los de mesa dan pelea en la fase 4
            if (Type.angry != null && Type.angry.Length > 0)
                Greybox.Float(Type.angry[Random.Range(0, Type.angry.Length)], Pos + Vector2.down * 30f, new Color(1f, 0.5f, 0.5f));
            StartLeaving();
        }

        void StartLeaving()
        {
            if (Stool != null) Stool.occupant = null;
            if (Chair != null) Chair.occupant = null;
            State = CustomerState.Leaving;
            target = new Vector2(CanvasSpace.Width + 45f, Pos.y);
        }

        void Sync()
        {
            transform.position = CanvasSpace.ToWorld(Pos.x, Pos.y);
            float ratio = Mathf.Clamp01(Patience / MaxPatience);
            barFill.transform.localScale = new Vector3(BarWidth * ratio, 0.05f, 1f);
            barFill.transform.localPosition = new Vector3(-BarWidth / 2f + BarWidth * ratio / 2f, 0.27f, 0f);
            barFill.color = ratio > 0.5f ? Color.green : ratio > 0.25f ? Color.yellow : Color.red;
            orderLabel.text = State == CustomerState.Seated
                ? displayName + "\n" + Recipe.name + (night.showHints ? "\n(" + salon.IngredientText(Recipe) + ")" : "")
                : "";
        }
    }
}
