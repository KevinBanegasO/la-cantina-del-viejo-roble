using System.Collections.Generic;
using UnityEngine;
using Cantina.Data;

namespace Cantina.Game
{
    /// <summary>
    /// Escenario del menu: la taberna crecida alrededor del roble con todos los personajes vivos (respiran, miran, saludan y brindan).
    /// Tapa el salon mientras se ve el menu; la interfaz va encima.
    /// </summary>
    public class MenuStage : MonoBehaviour
    {
        const int Base = 200;                  // por encima de todo el salon

        class Actor { public CharacterRig rig; public Transform t; public Vector2 pos; public float next; public bool barkeep, cat; }
        readonly List<Actor> actors = new List<Actor>();
        SpriteRenderer back;

        // Sitio de los pies (pixeles del canvas), escala y orden
        static readonly (string id, float x, float y, float scale)[] Cast =
        {
            ("cliente_abuela", 92f, 545f, 1.42f), ("cliente_lenador", 196f, 552f, 1.5f), ("cliente_bardo", 300f, 560f, 1.46f),
            ("cliente_enano", 700f, 560f, 1.46f), ("cliente_bruja", 806f, 552f, 1.44f), ("cliente_pirata", 910f, 545f, 1.46f),
            ("jugador", 414f, 582f, 1.6f), ("cliente_mercader", 592f, 582f, 1.46f),
        };

        public static MenuStage Create(Transform parent)
        {
            var s = new GameObject("EscenarioMenu").AddComponent<MenuStage>();
            s.transform.SetParent(parent, false);
            s.Build();
            return s;
        }

        void Build()
        {
            back = Greybox.Rect("Fondo", transform, Vector2.zero, new Vector2(10f, 6f), new Color(0.12f, 0.08f, 0.06f), Base);
            var art = Art.Get("menu_fondo");
            if (art != null) { back.sprite = art; back.color = Color.white; back.transform.localScale = Art.Stretch(art, new Vector2(10f, 6f)); }

            var amb = Ambience.Create(transform, Base + 40);
            amb.AddLight(CanvasSpace.ToWorld(285f, 158f), 2.6f, 0.34f, -36);
            amb.AddLight(CanvasSpace.ToWorld(715f, 158f), 2.6f, 0.34f, -36);
            amb.AddFire(CanvasSpace.ToWorld(875f, 393f), 0.5f, -35);
            amb.AddMotes(26, 60);

            for (int i = 0; i < Cast.Length; i++)
            {
                var c = Cast[i];
                var go = new GameObject(c.id);
                go.transform.SetParent(transform, false);
                go.transform.localPosition = CanvasSpace.ToWorld(c.x, c.y - 42f);
                var rig = new CharacterRig(go.transform, c.id, null, Base + 20 + i * 2, c.scale, 0.66f);
                rig.SetShadowOrder(Base + 12);
                actors.Add(new Actor { rig = rig, t = go.transform, next = 1.2f + i * 0.9f, barkeep = c.id == "jugador" });
            }
            var cat = new GameObject("gato");
            cat.transform.SetParent(transform, false);
            cat.transform.localPosition = CanvasSpace.ToWorld(505f, 590f - 42f);
            var catRig = new CharacterRig(cat.transform, "gato", null, Base + 40, 0.95f, 0.5f);
            catRig.SetShadowOrder(Base + 12);
            actors.Add(new Actor { rig = catRig, t = cat.transform, next = 3f, cat = true });
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            bool dark = GameSession.Settings.highContrast;
            back.color = dark ? new Color(0.22f, 0.22f, 0.22f) : Color.white;
            foreach (var a in actors)
            {
                a.next -= dt;
                if (a.next <= 0f && !GameSession.Settings.calm)
                {
                    a.next = Random.Range(4.5f, 11f);
                    if (a.cat) { a.rig.SetMood(Random.value < 0.5f ? Mood.Happy : Mood.Normal); a.next = Random.Range(1.5f, 5f); }
                    else
                    {
                        float r = Random.value;
                        if (r < 0.45f) a.rig.Play(Gesture.Wave, 1.5f);
                        else if (r < 0.7f) { a.rig.Play(Gesture.Hop, 0.4f); a.rig.Hop(0.4f, 22f); }
                        else a.rig.Play(Gesture.Shrug, 0.8f);
                    }
                }
                a.rig.TickIdle(dt);
            }
        }
    }
}
