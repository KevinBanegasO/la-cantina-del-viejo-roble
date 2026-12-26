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

        // Economia (solo Unity): oro gastable y mejoras por niveles del taller
        public int Wallet;                      // oro disponible para la tienda (lo ganado por encima de la cuota menos lo gastado)
        public float PenaltyMult = 1f;          // multiplica la reputacion que se pierde (peleas, clientes que se van)
        public int PatienceLevel, SpeedLevel, TipLevel, SteadyLevel;
        public List<string> Owned = new List<string>();          // ids de ingredientes y recetas comprados (los de la noche 1 ya vienen incluidos)
        public int BootsCount, IceCount, TipsCount, BellOwned;   // veces compradas las mejoras grandes que se apilan (con tope)

        /// <summary>Partida nueva a partir de las mejoras conservadas: noche 1, sin oro y con las campanas compradas.</summary>
        public static RunState FreshRun(RunState meta)
        {
            var r = meta != null ? meta.Clone() : new RunState();
            r.Night = 1;
            r.Money = 0;
            r.TotalServed = 0;
            r.Wallet = 0;
            r.BellCharges = r.BellOwned;
            return r;
        }

        public RunState Clone()
        {
            var c = (RunState)MemberwiseClone();
            c.Owned = new List<string>(Owned ?? new List<string>());   // la lista no se comparte entre copias
            return c;
        }
    }

    /// <summary>
    /// Efectos de las mejoras roguelike (web/src/js/data/upgrades.js). El JSON solo trae los textos:
    /// la logica de cada mejora vive aqui, indexada por id.
    /// </summary>
    public static class UpgradeEffects
    {
        public const int MaxStack = 3;      // las mejoras grandes que se apilan se pueden comprar 3 veces como mucho

        public static bool CanAppear(string id, RunState s)
        {
            switch (id)
            {
                case "fast_boots": return s.BootsCount < MaxStack;
                case "eternal_ice": return s.IceCount < MaxStack;
                case "generous_tips": return s.TipsCount < MaxStack;
                case "calm_bell": return s.BellOwned < MaxStack;
                case "extra_tray": return s.MaxHands < RunState.MaxHandsCap;
                case "swing_bar": return !s.CanCrossCounter;
                default: return true;
            }
        }

        public static void Apply(string id, RunState s)
        {
            switch (id)
            {
                case "fast_boots": s.SpeedMult *= 1.25f; s.BootsCount++; break;
                case "extra_tray": s.MaxHands = Math.Min(RunState.MaxHandsCap, s.MaxHands + 1); break;
                case "eternal_ice": s.PatienceDecayMult *= 0.8f; s.IceCount++; break;
                case "swing_bar": s.CanCrossCounter = true; break;
                case "generous_tips": s.TipMult *= 1.3f; s.TipsCount++; break;
                case "calm_bell": s.BellCharges += 1; s.BellOwned++; break;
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
