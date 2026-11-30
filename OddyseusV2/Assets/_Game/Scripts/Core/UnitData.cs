using System.Collections.Generic;

namespace Oddyseus.Core
{
    // How an enemy picks its action. Weight 0 = never.
    public class EnemyAI
    {
        public float Attack = 4f;
        public float Defend = 1f;
        public float Buff = 0f;
        public float Debuff = 0f;
        public float Heal = 0f;
    }

    // Static data for one hero or enemy.
    public class UnitData
    {
        public string Id;
        public string Name;
        public string Title;           // short subtitle, e.g. "King of Ithaca"
        public string Bio;
        public Role Role;
        public int MaxHp;
        public int Atk;
        public int Def;
        // Each round a unit rolls a number between SpeedMin and SpeedMax. Highest acts first.
        public int SpeedMin = 3;
        public int SpeedMax = 5;
        public List<Skill> Skills = new List<Skill>();
        public EnemyAI AI;             // null for heroes
        public bool IsBoss;

        public string SpeedLabel { get { return SpeedMin == SpeedMax ? SpeedMin.ToString() : SpeedMin + "-" + SpeedMax; } }

        public UnitData Clone()
        {
            var c = (UnitData)MemberwiseClone();
            c.Skills = new List<Skill>(Skills);
            return c;
        }

        public static string RoleLabel(Role r)
        {
            switch (r)
            {
                case Role.DoTApplier: return "DoT Applier";
                case Role.BufferDebuffer: return "Buffer / Debuffer";
            }
            return r.ToString();
        }
    }
}
