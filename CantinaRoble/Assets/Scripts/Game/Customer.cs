using UnityEngine;
using Cantina.Data;
using Cantina.Rules;

namespace Cantina.Game
{
    public enum CustomerState { Entering, Seated, Leaving }

    /// <summary>
    /// Cliente: entra por la derecha, se sienta, pide una receta y pierde paciencia.
    /// Si se agota: el de taburete se va (baja reputacion) y el de mesa provoca una pelea (update.js).
    /// </summary>
    public class Customer : MonoBehaviour
    {
        const float EnterSpeed = 125f;   // px/s
        const float LeaveSpeed = 160f;
        const float MaxDt = 0.05f;
        const float BarWidth = 0.45f;

        public CustomerState State { get; private set; } = CustomerState.Entering;
        public CustomerTypeDef Type { get; private set; }
        public RecipeDef Recipe { get; private set; }
        public Stool Stool { get; private set; }
        public Chair Chair { get; private set; }
        public DiningTable Table { get; private set; }
        public float Patience { get; private set; }
        public float MaxPatience { get; private set; }
        public Vector2 Pos;                                   // pixeles del canvas

        SalonController salon;
        NightDef night;
        Vector2 target;
        SpriteRenderer barFill;
        TextMesh orderLabel;
        string displayName;
        bool warned;

        public void Init(SalonController owner, NightDef nightDef, CustomerTypeDef type, RecipeDef recipe,
                         Stool stool, Chair chair, DiningTable table, Color shirt, string customerName,
                         float entryY, float delay)
        {
            salon = owner;
            night = nightDef;
            Type = type;
            Recipe = recipe;
            Stool = stool;
            Chair = chair;
            Table = table;
            displayName = customerName;
            MaxPatience = GameRules.MaxPatience(nightDef, type);
            Patience = MaxPatience;

            target = stool != null ? stool.pos : chair.pos;
            Pos = new Vector2(CanvasSpace.Width + 30f + delay * 90f, Mathf.Clamp(entryY, 95f, 545f));
            if (stool != null) stool.occupant = this;
            if (chair != null) chair.occupant = this;
            salon.Customers.Add(this);

            Greybox.Circle("Cuerpo", transform, Vector2.zero, 0.34f, shirt, 15);
            Greybox.Label("Inicial", transform, Vector2.zero, type.label.Substring(0, 1), Color.black, 16, 0.035f);
            orderLabel = Greybox.Label("Pedido", transform, new Vector2(0f, 0.52f), "", Color.white, 17, 0.03f);
            Greybox.Rect("BarraFondo", transform, new Vector2(0f, 0.27f), new Vector2(BarWidth, 0.06f), new Color(0f, 0f, 0f, 0.7f), 16);
            barFill = Greybox.Rect("BarraPaciencia", transform, new Vector2(0f, 0.27f), new Vector2(BarWidth, 0.05f), Color.green, 17);
            Sync();
        }

        void OnDestroy() { if (salon != null) salon.Customers.Remove(this); }

        public void RestorePatience() => Patience = MaxPatience;

        void Update()
        {
            if (salon.Playing)
            {
                float dt = Mathf.Min(Time.deltaTime, MaxDt);
                switch (State)
                {
                    case CustomerState.Entering:
                        if (MoveTowards(target, dt, EnterSpeed)) Sit();
                        break;
                    case CustomerState.Seated:
                        TickPatience(dt);
                        break;
                    case CustomerState.Leaving:
                        Pos.x += LeaveSpeed * dt;
                        if (Pos.x > CanvasSpace.Width + 60f) Destroy(gameObject);
                        break;
                }
            }
            Sync();
        }

        bool MoveTowards(Vector2 to, float dt, float speed)
        {
            var delta = to - Pos;
            if (delta.magnitude <= 4f) { Pos = to; return true; }
            Pos += delta.normalized * (speed * dt);
            return false;
        }

        void Sit()
        {
            State = CustomerState.Seated;
            Say(Type.greet, new Color(0.9f, 0.95f, 1f));
        }

        void TickPatience(float dt)
        {
            Patience -= dt * salon.PatienceDecayMult;
            if (!warned && GameRules.IsUrgent(Patience, MaxPatience))
            {
                warned = true;
                Say(Type.angry, new Color(1f, 0.75f, 0.4f));
            }
            if (Patience > 0f) return;

            Patience = 0f;
            if (Table != null) salon.StartTableBrawl(Table);   // pelea: expulsa a toda la mesa
            else LeaveAngry(true);                              // taburete: se va y baja la reputacion
        }

        /// <summary>El jugador sirvio la bebida pedida: se libera el asiento y el cliente se va contento.</summary>
        public void LeaveHappy()
        {
            Say(Type.thanks, new Color(0.6f, 1f, 0.6f));
            Release();
        }

        /// <summary>Se va enfadado. Con penalty, aplica la penalizacion de taburete de la noche.</summary>
        public void LeaveAngry(bool penalty)
        {
            Say(Type.angry, new Color(1f, 0.5f, 0.5f));
            Release();
            if (!penalty) return;
            Greybox.Float($"Se fue: -{night.stoolPenalty:0} reputacion", Pos + Vector2.up * 30f, new Color(0.97f, 0.44f, 0.44f));
            salon.AddReputation(-night.stoolPenalty);
        }

        void Release()
        {
            if (Stool != null) Stool.occupant = null;
            if (Chair != null) Chair.occupant = null;
            State = CustomerState.Leaving;
        }

        void Say(string[] lines, Color color)
        {
            if (lines != null && lines.Length > 0)
                Greybox.Float(lines[Random.Range(0, lines.Length)], Pos + Vector2.up * 48f, color);
        }

        void Sync()
        {
            transform.position = CanvasSpace.ToWorld(Pos.x, Pos.y);
            float ratio = MaxPatience > 0f ? Mathf.Clamp01(Patience / MaxPatience) : 0f;
            barFill.transform.localScale = new Vector3(BarWidth * ratio, 0.05f, 1f);
            barFill.transform.localPosition = new Vector3(-BarWidth / 2f + BarWidth * ratio / 2f, 0.27f, 0f);
            barFill.color = ratio > 0.5f ? Color.green : ratio > GameRules.UrgentThreshold ? Color.yellow : Color.red;
            orderLabel.text = State == CustomerState.Seated
                ? displayName + "\n" + Recipe.name + (night.showHints ? "\n(" + salon.IngredientText(Recipe) + ")" : "")
                : "";
        }
    }
}
