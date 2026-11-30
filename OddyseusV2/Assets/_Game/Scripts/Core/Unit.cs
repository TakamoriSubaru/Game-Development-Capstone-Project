using System;
using System.Collections.Generic;

namespace Oddyseus.Core
{
    // A unit inside a battle (runtime copy). Heroes write their HP back to the Run after the battle.
    public class Unit
    {
        public UnitData Data;
        public bool IsEnemy;
        public int Hp;
        public int MaxHp;
        public int HeroIndex = -1;       // index in Run.Heroes (heroes only)
        public int Slot;                 // position on screen (0..3 heroes, 0..4 enemies)
        public List<StatusEffect> Statuses = new List<StatusEffect>();

        // Bonuses from Equipment. Percent values: 0.15 = +15%.
        public float AtkBonus, DefBonus, HealBonus, CritBonus;
        public int SpeedBonus;
        public int Speed;                // this round's roll
        public bool InStandoff;          // an enemy holding a cornered sailor

        public bool Alive { get { return Hp > 0; } }
        public string Name { get { return Data.Name; } }
        public string Id { get { return Data.Id; } }

        public Unit(UnitData data, bool isEnemy, int hp, int maxHp)
        {
            Data = data;
            IsEnemy = isEnemy;
            MaxHp = Math.Max(1, maxHp);
            Hp = Math.Max(0, Math.Min(hp, MaxHp));
        }

        public int SpeedMin { get { return Math.Max(1, Data.SpeedMin + SpeedBonus); } }
        public int SpeedMax { get { return Math.Max(SpeedMin, Data.SpeedMax + SpeedBonus); } }

        public int RollSpeed(Random rng)
        {
            int bonus = 0;
            var s = Get(StatusType.SpdUp);
            if (s != null) bonus = (int)Math.Round(s.Potency);
            Speed = rng.Next(SpeedMin, SpeedMax + 1) + bonus;
            return Speed;
        }

        public void AddMod(StatMod m)
        {
            switch (m.Stat)
            {
                case StatKey.Atk: AtkBonus += m.Value; break;
                case StatKey.Def: DefBonus += m.Value; break;
                case StatKey.Heal: HealBonus += m.Value; break;
                case StatKey.Crit: CritBonus += m.Value; break;
                case StatKey.Speed: SpeedBonus += (int)Math.Round(m.Value); break;
                case StatKey.MaxHp:
                    int add = (int)Math.Round(Data.MaxHp * m.Value);
                    MaxHp = Math.Max(1, MaxHp + add);
                    if (add > 0) Hp += add; else Hp = Math.Min(Hp, MaxHp);
                    break;
            }
        }

        public float AtkMult { get { return Mult(StatusType.AtkUp, StatusType.AtkDown) * Math.Max(0.2f, 1f + AtkBonus); } }
        public float DefMult { get { return Mult(StatusType.DefUp, StatusType.DefDown) * Math.Max(0.2f, 1f + DefBonus); } }

        float Mult(StatusType up, StatusType down)
        {
            float m = 1f;
            for (int i = 0; i < Statuses.Count; i++)
            {
                if (Statuses[i].Type == up) m += Statuses[i].Potency;
                else if (Statuses[i].Type == down) m -= Statuses[i].Potency;
            }
            return Math.Max(0.2f, m);
        }

        public StatusEffect Get(StatusType t)
        {
            for (int i = 0; i < Statuses.Count; i++)
                if (Statuses[i].Type == t) return Statuses[i];
            return null;
        }

        public void AddStatus(StatusType t, int turns, float potency)
        {
            var existing = Get(t);
            if (existing != null)
            {
                existing.TurnsLeft = Math.Max(existing.TurnsLeft, turns);
                existing.Potency = Math.Max(existing.Potency, potency);
                return;
            }
            Statuses.Add(new StatusEffect { Type = t, TurnsLeft = turns, Potency = potency });
        }

        // Short text for the UI, e.g. "ATK+  Bleed".
        public string StatusLine
        {
            get
            {
                var parts = new List<string>();
                for (int i = 0; i < Statuses.Count; i++)
                    parts.Add(StatusShort(Statuses[i].Type));   // no turn counts: the player learns how long things last
                if (InStandoff) parts.Insert(0, "STANDOFF");
                return string.Join("  ", parts.ToArray());
            }
        }

        // Enemy health in words instead of numbers.
        public string Condition
        {
            get
            {
                if (!Alive) return "Fallen";
                float f = (float)Hp / MaxHp;
                if (f > 0.75f) return "Healthy";
                if (f > 0.4f) return "Wounded";
                if (f > 0.15f) return "Bloodied";
                return "Near death";
            }
        }

        public static string StatusShort(StatusType t)
        {
            switch (t)
            {
                case StatusType.AtkUp: return "ATK+";
                case StatusType.AtkDown: return "ATK-";
                case StatusType.DefUp: return "DEF+";
                case StatusType.DefDown: return "DEF-";
                case StatusType.SpdUp: return "SPD+";
            }
            return t.ToString();
        }
    }
}
