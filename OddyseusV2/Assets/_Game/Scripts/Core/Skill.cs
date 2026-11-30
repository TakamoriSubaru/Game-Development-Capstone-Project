namespace Oddyseus.Core
{
    public class StatusEffect
    {
        public StatusType Type;
        public int TurnsLeft;     // counts down at the START of the owner's turn
        public float Potency;
    }

    // One skill. Heroes have a pool of 8 and equip 4 (GDD 5.2). Enemies use all of theirs.
    public class Skill
    {
        public string Name;
        public string Description;
        public SkillKind Kind;
        public TargetType Target;
        public float Power;           // multiplier of ATK for damage or heal
        public bool HasStatus;
        public StatusType Status;
        public int Duration;
        public float Potency;

        public bool NeedsTargetPick
        {
            get { return Target == TargetType.SingleEnemy || Target == TargetType.SingleAlly; }
        }

        public bool TargetsEnemies
        {
            get { return Target == TargetType.SingleEnemy || Target == TargetType.AllEnemies; }
        }

        public static Skill Dmg(string name, string desc, TargetType target, float power)
        {
            return new Skill { Name = name, Description = desc, Kind = SkillKind.Damage, Target = target, Power = power };
        }

        public static Skill DmgFx(string name, string desc, TargetType target, float power, StatusType st, int dur, float pot)
        {
            return new Skill
            {
                Name = name, Description = desc, Kind = SkillKind.Damage, Target = target, Power = power,
                HasStatus = true, Status = st, Duration = dur, Potency = pot
            };
        }

        public static Skill Heal(string name, string desc, TargetType target, float power)
        {
            return new Skill { Name = name, Description = desc, Kind = SkillKind.Heal, Target = target, Power = power };
        }

        public static Skill Fx(string name, string desc, TargetType target, StatusType st, int dur, float pot)
        {
            return new Skill
            {
                Name = name, Description = desc, Kind = SkillKind.Status, Target = target,
                HasStatus = true, Status = st, Duration = dur, Potency = pot
            };
        }
    }
}
