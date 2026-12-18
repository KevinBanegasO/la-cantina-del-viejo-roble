using System;
using System.Collections.Generic;
using System.Linq;
using Cantina.Data;

namespace Cantina.Rules
{
    /// <summary>
    /// Estado de una partida entre noches (equivale a state.money, state.modifiers, state.player.speedMult... de la web).
    /// Se copia con Clone() al empezar cada noche para poder reintentarla con las mismas mejoras.
    /// </summary>
    [Serializable]
    public class RunState
    {
        public const int MaxHandsCap = 4;
        public const int StartingHands = 2;

        public int Night = 1;
        public int Money;                       // oro total acumulado en la partida
        public int TotalServed;
        public int BellCharges;
        public int MaxHands = StartingHands;
        public float SpeedMult = 1f;
        public float PatienceDecayMult = 1f;
        public float TipMult = 1f;
        public bool CanCrossCounter;

        public RunState Clone() => (RunState)MemberwiseClone();
    }

    /// <summary>
    /// Efectos de las mejoras roguelike (web/src/js/data/upgrades.js). El JSON solo trae los textos:
    /// la logica de cada mejora vive aqui, indexada por id.
    /// </summary>
    public static class UpgradeEffects
    {
        public static bool CanAppear(string id, RunState s)
        {
            switch (id)
            {
                case "extra_tray": return s.MaxHands < RunState.MaxHandsCap;
                case "swing_bar": return !s.CanCrossCounter;
                default: return true;
            }
        }

        public static void Apply(string id, RunState s)
        {
            switch (id)
            {
                case "fast_boots": s.SpeedMult *= 1.25f; break;
                case "extra_tray": s.MaxHands = Math.Min(RunState.MaxHandsCap, s.MaxHands + 1); break;
                case "eternal_ice": s.PatienceDecayMult *= 0.8f; break;
                case "swing_bar": s.CanCrossCounter = true; break;
                case "generous_tips": s.TipMult *= 1.3f; break;
                case "calm_bell": s.BellCharges += 1; break;
                default: throw new ArgumentException($"Mejora desconocida: {id}", nameof(id));
            }
        }

        /// <summary>Elige al azar hasta 'count' mejoras distintas entre las que pueden aparecer ahora.</summary>
        public static List<UpgradeDef> PickChoices(RunState s, Random rng, int count = 3)
        {
            var pool = GameDatabase.Upgrades.Where(u => CanAppear(u.id, s)).ToList();
            for (int i = pool.Count - 1; i > 0; i--)       // Fisher-Yates
            {
                int j = rng.Next(i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }
            return pool.Take(count).ToList();
        }
    }
}
