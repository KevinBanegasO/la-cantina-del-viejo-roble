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
        System.Collections.Generic.List<Vector2> route;     // puntos que sigue al entrar y al irse
        int routeIdx;
        SpriteRenderer barFill;
        Transform barBack;
        const float BarY = 0.54f;       // justo encima de la cabeza (el sprite llega a 0,46)
        const float LabelY = 0.6f;      // el texto crece hacia arriba desde aqui
        TextMesh orderLabel, initialLabel;
        OrderBubble bubble;
        string displayName;
        bool warned, hasArt;
        WalkAnimator anim;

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
            route = salon.CustomerRoute(Pos, target, target) ?? new System.Collections.Generic.List<Vector2> { target };   // sin camino: en linea recta
            routeIdx = 0;
            if (stool != null) stool.occupant = this;
            if (chair != null) chair.occupant = this;
            salon.Customers.Add(this);

            var body = Greybox.Circle("Cuerpo", transform, Vector2.zero, 0.34f, shirt, 15);
            salon.RegisterTint(body, Color.white);
            hasArt = salon.ApplyArt(body, "cliente_" + type.id, box: WalkAnimator.CharacterBox);       // sin arte queda el circulo con la camisa de color
            anim = new WalkAnimator(salon, body, "cliente_" + type.id, WalkAnimator.CharacterBox);
            initialLabel = Greybox.Label("Inicial", transform, Vector2.zero, "", Color.black, 16, 0.035f);
            orderLabel = Greybox.Label("Pedido", transform, new Vector2(0f, LabelY), "", Color.white, 17, 0.03f);
            var orderIcon = Greybox.Rect("IconoPedido", transform, Vector2.zero, new Vector2(0.46f, 0.46f), Color.white, 20);
            orderIcon.sprite = RecipeIcons.GetSprite(recipe);
            bubble = new OrderBubble(transform, orderLabel, orderIcon);        // el pedido va en un globo de texto con el icono de la mezcla
            barBack = Greybox.Rect("BarraFondo", transform, new Vector2(0f, BarY), new Vector2(BarWidth, 0.06f), new Color(0f, 0f, 0f, 0.7f), 16).transform;
            barFill = Greybox.Rect("BarraPaciencia", transform, new Vector2(0f, BarY), new Vector2(BarWidth, 0.05f), Color.green, 17);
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
                        if (FollowRoute(dt, EnterSpeed)) Sit();
                        break;
                    case CustomerState.Seated:
                        TickPatience(dt);
                        break;
                    case CustomerState.Leaving:
                        if (FollowRoute(dt, LeaveSpeed)) Destroy(gameObject);
                        break;
                }
                anim.Tick(Pos, dt);
            }
            Sync();
        }

        // Sigue la ruta punto a punto; true cuando llega al ultimo
        bool FollowRoute(float dt, float speed)
        {
            if (route == null || routeIdx >= route.Count) return true;
            if (MoveTowards(route[routeIdx], dt, speed)) routeIdx++;
            return routeIdx >= route.Count;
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
            // Sentado, mira hacia la mesa (en una silla) o hacia la barra (en un taburete)
            anim.SetRestFacing(Table != null ? Table.pos - Chair.pos : Vector2.left, Table != null ? 0.14f : 0f);
            Say(Loc.Greet(Type), new Color(0.9f, 0.95f, 1f));
            Announcer.Say(Loc.T("sr.order", ("customer", displayName), ("recipe", Loc.Name(Recipe))));
        }

        void TickPatience(float dt)
        {
            // Ajuste de accesibilidad: 1 = normal, 1.5 / 2 = mas paciencia, 0 = sin limite (como la web)
            float factor = GameSession.Settings.PatienceFactor;
            if (factor > 0f) Patience -= dt * salon.PatienceDecayMult / factor;

            if (!warned && GameRules.IsUrgent(Patience, MaxPatience))
            {
                warned = true;
                Say(Loc.Angry(Type), new Color(1f, 0.75f, 0.4f));
            }
            if (Patience > 0f) return;

            Patience = 0f;
            if (Table != null) salon.StartTableBrawl(Table);   // pelea: expulsa a toda la mesa
            else LeaveAngry(true);                              // taburete: se va y baja la reputacion
        }

        /// <summary>El jugador sirvio la bebida pedida: se libera el asiento y el cliente se va contento.</summary>
        public void LeaveHappy()
        {
            Say(Loc.Thanks(Type), new Color(0.6f, 1f, 0.6f));
            Release();
        }

        /// <summary>Se va enfadado. Con penalty, aplica la penalizacion de taburete de la noche.</summary>
        public void LeaveAngry(bool penalty)
        {
            Say(Loc.Angry(Type), new Color(1f, 0.5f, 0.5f));
            Release();
            if (!penalty) return;
            Greybox.Float(Loc.T("float.left", ("penalty", night.stoolPenalty.ToString("0"))), Pos + Vector2.up * 30f, new Color(0.97f, 0.44f, 0.44f));
            SoundEvents.Play(SoundEvent.Brawl);
            salon.AddReputation(-night.stoolPenalty, "gameover.left");
        }

        void Release()
        {
            if (Stool != null) Stool.occupant = null;
            if (Chair != null) Chair.occupant = null;
            State = CustomerState.Leaving;

            // Se va por el mismo salon: rodea los muebles hasta el borde derecho y sale de pantalla
            float y = Mathf.Clamp(Pos.y, 120f, 520f);
            route = salon.CustomerRoute(Pos, new Vector2(CanvasSpace.Width - 50f, y), target) ?? new System.Collections.Generic.List<Vector2>();
            route.Add(new Vector2(CanvasSpace.Width + 70f, y));
            routeIdx = 0;
        }

        void Say(string[] lines, Color color)
        {
            if (lines == null || lines.Length == 0) return;
            Greybox.Float(lines[Random.Range(0, lines.Length)], Pos + Vector2.up * 48f, color);
            SoundEvents.Play(SoundEvent.Voice, Type.voice);
        }

        static void SetText(TextMesh t, string value) { if (t.text != value) t.text = value; }

        void Sync()
        {
            transform.position = CanvasSpace.ToWorld(Pos.x, Pos.y);
            float ratio = MaxPatience > 0f ? Mathf.Clamp01(Patience / MaxPatience) : 0f;
            barFill.transform.localScale = new Vector3(BarWidth * ratio, 0.05f, 1f);
            var off = anim.Offset;                                                   // la barra y el texto acompanan al cuerpo al sentarse
            barBack.localPosition = new Vector3(off.x, BarY + off.y, 0f);
            barFill.transform.localPosition = new Vector3(off.x - BarWidth / 2f + BarWidth * ratio / 2f, BarY + off.y, 0f);
            barFill.color = ratio > 0.5f ? Color.green : ratio > GameRules.UrgentThreshold ? Color.yellow : Color.red;

            var label = Loc.Label(Type);
            SetText(initialLabel, hasArt && !salon.HighContrast || label.Length == 0 ? "" : label.Substring(0, 1));
            bool hints = GameSession.Settings.alwaysHints;      // los ingredientes solo salen si el jugador activa la opcion (en todas las noches)
            SetText(orderLabel, State == CustomerState.Seated
                ? displayName + "\n" + Loc.Name(Recipe) + (hints ? "\n(" + salon.IngredientText(Recipe) + ")" : "")
                : "");
            bubble.Layout(off, State == CustomerState.Seated, salon.HighContrast);
        }
    }
}
