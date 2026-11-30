using System;

namespace Oddyseus.Core
{
    // Stats that Synergies and Equipment can change.
    //   Atk, Def, Heal, Crit, MaxHp : percent (0.15 = +15%)
    //   Speed                       : flat (+1 = +1 to both speed min and max)
    public enum StatKey { Atk, Def, Heal, Speed, Crit, MaxHp }

    public class StatMod
    {
        public StatKey Stat;
        public float Value;

        public StatMod(StatKey stat, float value)
        {
            Stat = stat;
            Value = value;
        }

        public string Label
        {
            get
            {
                string sign = Value >= 0f ? "+" : "-";
                float v = Math.Abs(Value);
                switch (Stat)
                {
                    case StatKey.Atk: return sign + Math.Round(v * 100f) + "% ATK";
                    case StatKey.Def: return sign + Math.Round(v * 100f) + "% DEF";
                    case StatKey.Heal: return sign + Math.Round(v * 100f) + "% Healing";
                    case StatKey.Crit: return sign + Math.Round(v * 100f) + "% Crit";
                    case StatKey.MaxHp: return sign + Math.Round(v * 100f) + "% Max HP";
                    default: return sign + Math.Round(v) + " SPD";
                }
            }
        }
    }
}
