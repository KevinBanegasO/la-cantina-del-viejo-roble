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
        TextMesh initialLabel;
        public OrderBubble Bubble { get; private set; }
        const float CheerTime = 1.05f;  // brinda en su sitio antes de irse (el asiento ya queda libre)
        const float SitPush = 0.14f;
        float cheer, nextPuff, nextStep, urgentLevel;
        string displayName;
        bool warned, hasArt;
        CharacterRig rig;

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
            rig = new CharacterRig(transform, "cliente_" + type.id, body, 8);
            hasArt = rig.Valid;                                          // sin esqueleto queda el circulo con la camisa de color
            if (!hasArt) rig = new CharacterRig(transform, "", null, 8);
            initialLabel = Greybox.Label("Inicial", transform, Vector2.zero, "", Color.black, 16, 0.035f);
            Bubble = new OrderBubble(transform, RecipeIcons.GetSprite(recipe));        // el pedido, con el icono de la mezcla y la barra de paciencia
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
                        if (cheer > 0f) { cheer -= dt; if (cheer <= 0f) rig.StandUp(); }
                        else if (FollowRoute(dt, LeaveSpeed)) Destroy(gameObject);
                        break;
                }
                rig.Tick(Pos, dt);
                rig.SetDepth(Pos.y, salon.BehindTable(Pos));
                UpdateFx(dt);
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
            rig.Sit(Table != null ? Table.pos - Chair.pos : Vector2.left, Table != null ? SitPush : 0f);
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
            cheer = GameSession.Settings.calm ? 0f : CheerTime;
            rig.SetMood(Mood.Happy);
            rig.Hold(RecipeIcons.GetSprite(Recipe));
            rig.Hop(0.4f, 34f);
            Fx.Sparkles(Head, 5);
            Fx.Coins(Head, 5);
            Say(Loc.Thanks(Type), new Color(0.6f, 1f, 0.6f));
            Release();
        }

        /// <summary>Se va enfadado. Con penalty, aplica la penalizacion de taburete de la noche.</summary>
        public void LeaveAngry(bool penalty)
        {
            Say(Loc.Angry(Type), new Color(1f, 0.5f, 0.5f));
            rig.StandUp();
            rig.SetMood(Mood.Angry);
            Fx.Steam(Head);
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

        /// <summary>Coronilla del cliente en el mundo.</summary>
        public Vector2 Head => (Vector2)transform.position + rig.Offset + new Vector2(0f, rig.Top);

        /// <summary>Zona de la cara: los globos de otros clientes procuran no taparla.</summary>
        public Rect FaceRect { get { var h = Head; return new Rect(h.x - 0.22f, h.y - 0.62f, 0.44f, 0.5f); } }

        // Humo y rabia al impacientarse, notas del bardo contento, polvo al andar
        void UpdateFx(float dt)
        {
            float ratio = MaxPatience > 0f ? Patience / MaxPatience : 1f;
            if (State == CustomerState.Seated)
            {
                bool urgent = GameRules.IsUrgent(Patience, MaxPatience);
                urgentLevel = urgent ? 1f - Mathf.Clamp01(ratio / GameRules.UrgentThreshold) * 0.6f : 0f;
                rig.SetMood(urgent ? Mood.Urgent : Mood.Normal, urgentLevel);
                if (urgent && (nextPuff -= dt) <= 0f) { nextPuff = Mathf.Lerp(1.7f, 0.7f, urgentLevel); if (Random.value < 0.5f) Fx.Steam(Head - new Vector2(0f, 0.25f)); else Fx.Anger(Head - new Vector2(0f, 0.12f)); }
                else if (!urgent && Type.id == "bardo" && (nextPuff -= dt) <= 0f) { nextPuff = Random.Range(2.5f, 5f); Fx.Note(Head + new Vector2(Random.Range(-0.2f, 0.2f), -0.05f)); }
                return;
            }
            if (cheer <= 0f && (nextStep -= dt) <= 0f) { nextStep = State == CustomerState.Leaving ? 0.24f : 0.34f; Fx.Dust((Vector2)transform.position + new Vector2(0f, -0.4f)); }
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
            var w = CanvasSpace.ToWorld(Pos.x, Pos.y);
            transform.position = new Vector3(w.x, w.y, -Pos.y * 0.0005f);              // a igual orden, delante el que esta mas abajo

            var label = Loc.Label(Type);
            SetText(initialLabel, hasArt && !salon.HighContrast || label.Length == 0 ? "" : label.Substring(0, 1));

            bool seated = State == CustomerState.Seated;
            bool hints = GameSession.Settings.alwaysHints;      // los ingredientes solo salen si el jugador activa la opcion (en todas las noches)
            float ratio = MaxPatience > 0f ? Mathf.Clamp01(Patience / MaxPatience) : 0f;
            // Los que se sientan por debajo de la mesa llevan el globo a sus pies: asi no tapa ni la mesa ni a los de enfrente.
            // Junto a la pared no cabe encima: va al lado de la cara.
            var spot = (Vector2)w + rig.Offset;
            var side = Table != null && Chair.pos.y > Table.pos.y + 25f && Pos.y < 500f ? OrderBubble.Side.Below
                : Pos.y < 160f ? OrderBubble.Side.Right : OrderBubble.Side.Above;
            var at = spot + (side == OrderBubble.Side.Below ? new Vector2(0f, -0.42f) : side == OrderBubble.Side.Right ? new Vector2(0.24f, rig.Top - 0.34f) : new Vector2(0f, rig.Top));
            Bubble.Set(seated ? OrderBubble.TwoLines(Loc.Name(Recipe)) + (hints ? "\n" + salon.IngredientText(Recipe) : "") : "",
                ratio, GameRules.IsUrgent(Patience, MaxPatience), at, side);
        }
    }
}
