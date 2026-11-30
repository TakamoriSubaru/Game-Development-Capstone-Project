using System;
using System.Collections.Generic;
using Oddyseus.Data;

namespace Oddyseus.Core
{
    // The crew (Men) fights on its own at the end of every round:
    //   attack  - a few sailors hit a random enemy
    //   buff    - sailors help a random hero (ATK or DEF up)
    //   blunder - a sailor gets cornered by a random enemy (Standoff).
    //             Kill that enemy before the end of the NEXT round, or the sailor dies.
    // Men never come back. Fewer Men = weaker crew. A hungry crew blunders more often.
    public partial class BattleSystem
    {
        public int CrewMen;                 // set by Run.StartBattle (Run.Men)
        public bool CrewHungry;
        public int MenLostInBattle;
        public Unit StandoffEnemy { get; private set; }
        int standoffDeadline;
        public int Floor = 1;

        // Called when a round ends (before the next one starts). Adds events to TurnStartEvents.
        void CrewPhase()
        {
            if (Outcome != BattleOutcome.Ongoing) return;

            // 1) the standoff from last round
            if (StandoffEnemy != null && Round >= standoffDeadline)
            {
                var e = StandoffEnemy;
                ClearStandoff();
                LoseSailor(e, "The cornered sailor is cut down by " + e.Name + ".");
            }

            int men = CrewMen - MenLostInBattle;
            if (men <= 0) return;

            var enemies = LivingOf(Enemies);
            var heroes = LivingOf(Allies);
            if (enemies.Count == 0) return;

            int attack = Balance.CrewAttackChance, buff = Balance.CrewBuffChance, blunder = Balance.CrewBlunderChance;
            if (CrewHungry) { blunder += Balance.CrewHungryBlunderBonus; attack -= Balance.CrewHungryBlunderBonus; }
            if (StandoffEnemy != null) { attack += blunder; blunder = 0; }   // only one standoff at a time

            int r = rng.Next(attack + buff + blunder);
            if (r < attack)
            {
                var t = enemies[rng.Next(enemies.Count)];
                int dmg = Math.Max(1, (int)Math.Round((Balance.CrewBaseDamage + men * Balance.CrewDamagePerMan) * (1f + 0.15f * (Floor - 1))));
                Log("The crew attacks!");
                ApplyDamage(t, dmg, false, TurnStartEvents, BattleEventKind.Damage);
            }
            else if (r < attack + buff && heroes.Count > 0)
            {
                var h = heroes[rng.Next(heroes.Count)];
                bool atk = rng.Next(2) == 0;
                var st = atk ? StatusType.AtkUp : StatusType.DefUp;
                h.AddStatus(st, 2, Balance.CrewBuffPotency);
                TurnStartEvents.Add(new BattleEvent { Target = h, Kind = BattleEventKind.Status, Text = "Crew: " + Unit.StatusShort(st) });
                Log("The crew rallies behind " + h.Name + ".");
            }
            else
            {
                var t = enemies[rng.Next(enemies.Count)];
                StandoffEnemy = t;
                t.InStandoff = true;
                standoffDeadline = Round + 1;
                TurnStartEvents.Add(new BattleEvent { Target = t, Kind = BattleEventKind.Status, Text = "Standoff!" });
                Log("A sailor stumbles and is cornered by " + t.Name + "! Kill it quickly.");
            }
            CheckOutcome();
        }

        void LoseSailor(Unit near, string text)
        {
            MenLostInBattle++;
            Log(text);
            if (near != null) TurnStartEvents.Add(new BattleEvent { Target = near, Kind = BattleEventKind.Info, Text = "Sailor lost" });
        }

        void ClearStandoff()
        {
            if (StandoffEnemy != null) StandoffEnemy.InStandoff = false;
            StandoffEnemy = null;
        }

        // Called whenever a unit takes damage.
        void CheckStandoffSaved(Unit t)
        {
            if (StandoffEnemy == t && !t.Alive)
            {
                ClearStandoff();
                Log("The cornered sailor is saved.");
            }
        }

        // Called once when the battle is over.
        public void EndCrew()
        {
            if (StandoffEnemy != null && Outcome == BattleOutcome.Defeat)
            {
                var e = StandoffEnemy;
                ClearStandoff();
                LoseSailor(e, "The cornered sailor is left behind.");
            }
            ClearStandoff();
        }

        static List<Unit> LivingOf(List<Unit> list)
        {
            var r = new List<Unit>();
            foreach (var u in list) if (u.Alive) r.Add(u);
            return r;
        }
    }
}
