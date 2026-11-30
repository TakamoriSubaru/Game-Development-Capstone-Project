using System;
using System.Collections.Generic;
using Oddyseus.Data;

namespace Oddyseus.Core
{
    public class BattleEvent
    {
        public Unit Target;
        public int Amount;
        public BattleEventKind Kind;
        public string Text;
        public bool Crit;
        public bool Killed;
    }

    // Battle-wide effects from Synergies.
    public class BattleRules
    {
        public float Round1AtkBonus;        // Hidden in the Belly: +ATK for the whole party in round 1
        public float LowHpDamageCut;        // Under the Rams: damage taken cut while party HP < 50%
        public bool DearestCompanion;       // Polites +ATK while Odysseus HP < 50%
    }

    // Pure battle logic (no UnityEngine), so it can be tested outside Unity.
    // Flow: Begin() -> loop { NextActor() -> UseSkill / UseBlessing / PerformEnemyTurn } until Outcome != Ongoing.
    // Speed: every round each unit rolls between SpeedMin and SpeedMax. Highest acts first (GDD 5).
    public class BattleSystem
    {
        public readonly List<Unit> Allies = new List<Unit>();
        public readonly List<Unit> Enemies = new List<Unit>();
        public readonly List<Unit> All = new List<Unit>();
        public readonly List<string> ActiveSynergies = new List<string>();
        public readonly List<BattleEvent> TurnStartEvents = new List<BattleEvent>();
        // Heroes that received a Blessing this battle (their Stamina is drained afterwards).
        public readonly List<Unit> BlessedHeroes = new List<Unit>();
        public readonly List<string> UsedBlessings = new List<string>();
        public BattleRules Rules = new BattleRules();

        public BattleOutcome Outcome { get; private set; }
        public Unit Current { get; private set; }
        public int Round { get; private set; }
        public event Action<string> OnLog;

        readonly Random rng;
        List<Unit> order = new List<Unit>();
        int pos = -1;

        public BattleSystem(IEnumerable<Unit> allies, IEnumerable<Unit> enemies, int seed)
        {
            Allies.AddRange(allies);
            Enemies.AddRange(enemies);
            All.AddRange(Allies);
            All.AddRange(Enemies);
            for (int i = 0; i < Allies.Count; i++) Allies[i].Slot = i;
            for (int i = 0; i < Enemies.Count; i++) Enemies[i].Slot = i;
            rng = new Random(seed);
            Outcome = BattleOutcome.Ongoing;
        }

        void Log(string s)
        {
            if (OnLog != null) OnLog(s);
        }

        public void Begin()
        {
            Round = 0;
            pos = -1;
            order = new List<Unit>();
            Current = null;
            for (int i = 0; i < ActiveSynergies.Count; i++) Log("Synergy: " + ActiveSynergies[i] + ".");
            CheckOutcome();
            if (Outcome == BattleOutcome.Ongoing) StartRound();
        }

        void StartRound()
        {
            Round++;
            var roll = new Dictionary<Unit, float>();
            var list = new List<Unit>();
            for (int i = 0; i < All.Count; i++)
            {
                Unit u = All[i];
                if (!u.Alive) continue;
                roll[u] = u.RollSpeed(rng) + (float)rng.NextDouble() * 0.5f;   // fraction breaks ties randomly
                list.Add(u);
            }
            list.Sort((a, b) => roll[b].CompareTo(roll[a]));
            order = list;
            pos = -1;
            Log("Round " + Round + ".");
        }

        // Units still to act this round, the current one first. For the turn-order display.
        public List<Unit> TurnOrder
        {
            get
            {
                var r = new List<Unit>();
                for (int i = Math.Max(0, pos); i < order.Count; i++)
                    if (order[i].Alive) r.Add(order[i]);
                return r;
            }
        }

        // Next unit to act. Starts a new round when needed. Returns null when the battle is over.
        public Unit NextActor()
        {
            TurnStartEvents.Clear();
            int guard = 0;
            while (Outcome == BattleOutcome.Ongoing && guard++ < 1000)
            {
                pos++;
                if (pos >= order.Count)
                {
                    StartRound();
                    pos = 0;
                    if (order.Count == 0) { CheckOutcome(); break; }
                }
                Unit next = order[pos];
                if (!next.Alive) continue;

                Current = next;
                StartTurn(next);
                CheckOutcome();
                if (Outcome != BattleOutcome.Ongoing) { Current = null; return null; }
                if (next.Alive) return next;
            }
            Current = null;
            return null;
        }

        // Start of a turn: Bleed ticks, then every status loses 1 turn.
        void StartTurn(Unit u)
        {
            var bleed = u.Get(StatusType.Bleed);
            if (bleed != null)
            {
                int dmg = Math.Max(1, (int)Math.Round(u.MaxHp * bleed.Potency));
                ApplyDamage(u, dmg, false, TurnStartEvents, BattleEventKind.Bleed);
                Log(u.Name + " bleeds for " + dmg + ".");
            }
            for (int i = u.Statuses.Count - 1; i >= 0; i--)
            {
                u.Statuses[i].TurnsLeft--;
                if (u.Statuses[i].TurnsLeft <= 0) u.Statuses.RemoveAt(i);
            }
            if (!u.Alive) u.Statuses.Clear();
        }

        List<Unit> Opponents(Unit actor) { return actor.IsEnemy ? Allies : Enemies; }
        List<Unit> Friends(Unit actor) { return actor.IsEnemy ? Enemies : Allies; }

        public bool IsValidTarget(Skill skill, Unit actor, Unit target)
        {
            if (target == null || !target.Alive) return false;
            switch (skill.Target)
            {
                case TargetType.SingleEnemy: return target.IsEnemy != actor.IsEnemy;
                case TargetType.SingleAlly: return target.IsEnemy == actor.IsEnemy;
                case TargetType.Self: return target == actor;
            }
            return false;
        }

        public List<Unit> ValidTargets(Skill skill, Unit actor)
        {
            var list = new List<Unit>();
            for (int i = 0; i < All.Count; i++)
                if (IsValidTarget(skill, actor, All[i])) list.Add(All[i]);
            return list;
        }

        List<Unit> ResolveTargets(TargetType type, Unit actor, Unit chosen)
        {
            var list = new List<Unit>();
            switch (type)
            {
                case TargetType.AllEnemies:
                    foreach (var u in Opponents(actor)) if (u.Alive) list.Add(u);
                    break;
                case TargetType.AllAllies:
                    foreach (var u in Friends(actor)) if (u.Alive) list.Add(u);
                    break;
                case TargetType.Self:
                    list.Add(actor);
                    break;
                default:
                    if (chosen != null && chosen.Alive) list.Add(chosen);
                    break;
            }
            return list;
        }

        // The current unit uses a skill. Returns events for the UI (numbers, statuses).
        public List<BattleEvent> UseSkill(Skill skill, Unit chosenTarget)
        {
            var events = new List<BattleEvent>();
            if (Current == null || skill == null || Outcome != BattleOutcome.Ongoing) return events;
            Unit actor = Current;

            if (skill.NeedsTargetPick && !IsValidTarget(skill, actor, chosenTarget))
            {
                Log("Invalid target.");
                return events;
            }

            Log(actor.Name + " uses " + skill.Name + ".");
            var targets = ResolveTargets(skill.Target, actor, chosenTarget);
            for (int i = 0; i < targets.Count; i++)
            {
                Unit t = targets[i];
                if (skill.Kind == SkillKind.Damage)
                {
                    bool crit;
                    int dmg = CalcDamage(actor, t, skill.Power, out crit);
                    ApplyDamage(t, dmg, crit, events, BattleEventKind.Damage);
                    if (skill.HasStatus && t.Alive) ApplyStatus(actor, t, skill, events);
                }
                else if (skill.Kind == SkillKind.Heal)
                {
                    int heal = Math.Max(1, (int)Math.Round(actor.Data.Atk * actor.AtkMult * skill.Power * (1f + actor.HealBonus)));
                    HealUnit(t, heal, events);
                }
                else
                {
                    ApplyStatus(actor, t, skill, events);
                }
            }
            CheckOutcome();
            return events;
        }

        void HealUnit(Unit t, int amount, List<BattleEvent> events)
        {
            int before = t.Hp;
            t.Hp = Math.Min(t.MaxHp, t.Hp + amount);
            int real = t.Hp - before;
            events.Add(new BattleEvent { Target = t, Amount = real, Kind = BattleEventKind.Heal });
            Log("  " + t.Name + " recovers " + real + " HP.");
        }

        void ApplyStatus(Unit actor, Unit t, Skill skill, List<BattleEvent> events)
        {
            int turns = skill.Duration + actor.ExtraStatusTurns;
            float potency = skill.Potency;
            if (skill.Status == StatusType.Bleed) potency *= 1f + actor.BleedBonus;
            t.AddStatus(skill.Status, turns, potency);
            events.Add(new BattleEvent { Target = t, Kind = BattleEventKind.Status, Text = Unit.StatusShort(skill.Status) });
            Log("  " + t.Name + ": " + Unit.StatusShort(skill.Status) + ".");
        }

        public int CalcDamage(Unit actor, Unit target, float power, out bool crit)
        {
            float atkMult = actor.AtkMult;
            if (!actor.IsEnemy && Round == 1 && Rules.Round1AtkBonus > 0f) atkMult += Rules.Round1AtkBonus;
            if (!actor.IsEnemy && Rules.DearestCompanion && actor.Id == "polites" && OdysseusLow()) atkMult += Balance.DearestCompanionAtk;

            float raw = actor.Data.Atk * atkMult * power;
            float def = target.Data.Def * target.DefMult;
            float dmg = raw * 100f / (100f + Math.Max(0f, def));

            crit = actor.Get(StatusType.Focus) != null || rng.NextDouble() < Balance.BaseCrit + actor.CritBonus;
            if (crit) dmg *= Balance.CritMultiplier;

            var guard = target.Get(StatusType.Guard);
            if (guard != null) dmg *= (1f - guard.Potency);
            if (!target.IsEnemy && Rules.LowHpDamageCut > 0f && PartyHpFraction() < 0.5f) dmg *= (1f - Rules.LowHpDamageCut);
            return Math.Max(1, (int)Math.Round(dmg));
        }

        bool OdysseusLow()
        {
            for (int i = 0; i < Allies.Count; i++)
                if (Allies[i].Id == "odysseus" && Allies[i].Alive) return Allies[i].Hp < Allies[i].MaxHp * 0.5f;
            return false;
        }

        float PartyHpFraction()
        {
            int hp = 0, max = 0;
            for (int i = 0; i < Allies.Count; i++) { hp += Allies[i].Hp; max += Allies[i].MaxHp; }
            return max == 0 ? 0f : (float)hp / max;
        }

        void ApplyDamage(Unit t, int dmg, bool crit, List<BattleEvent> events, BattleEventKind kind)
        {
            t.Hp = Math.Max(0, t.Hp - dmg);
            events.Add(new BattleEvent { Target = t, Amount = dmg, Kind = kind, Crit = crit, Killed = !t.Alive });
            Log("  " + t.Name + " takes " + dmg + (crit ? " (critical)" : "") + (t.Alive ? "." : " and falls."));
            if (!t.Alive) t.Statuses.Clear();
        }

        void CheckOutcome()
        {
            bool anyAlly = false, anyEnemy = false;
            for (int i = 0; i < Allies.Count; i++) if (Allies[i].Alive) anyAlly = true;
            for (int i = 0; i < Enemies.Count; i++) if (Enemies[i].Alive) anyEnemy = true;
            if (!anyEnemy) Outcome = BattleOutcome.Victory;
            else if (!anyAlly) Outcome = BattleOutcome.Defeat;
            else Outcome = BattleOutcome.Ongoing;
        }

        // ---------- Blessings ----------

        public bool BlessingNeedsTarget(BlessingDef b) { return b.Target == TargetType.SingleAlly; }

        // The current hero spends their turn calling on a god. For SingleAlly blessings, pass the target hero.
        public List<BattleEvent> UseBlessing(BlessingDef b, Unit target)
        {
            var events = new List<BattleEvent>();
            if (Current == null || Current.IsEnemy || b == null || Outcome != BattleOutcome.Ongoing) return events;
            if (BlessingNeedsTarget(b) && (target == null || target.IsEnemy || !target.Alive)) return events;

            Unit actor = Current;
            Log(actor.Name + " calls on " + b.God + "!");
            UsedBlessings.Add(b.Id);

            var heroes = b.Target == TargetType.SingleAlly ? new List<Unit> { target } : ResolveTargets(TargetType.AllAllies, actor, null);
            switch (b.Effect)
            {
                case BlessingEffect.Heal:
                    foreach (var h in heroes) HealUnit(h, (int)Math.Round(h.MaxHp * b.Power), events);
                    break;
                case BlessingEffect.FoodAndRegen:
                    foreach (var h in heroes) HealUnit(h, (int)Math.Round(h.MaxHp * b.Power), events);
                    break;
                case BlessingEffect.AtkUp:
                    foreach (var h in heroes) AddBlessStatus(h, StatusType.AtkUp, 3, b.Power, events);
                    break;
                case BlessingEffect.DefUp:
                    foreach (var h in heroes) AddBlessStatus(h, StatusType.DefUp, 3, b.Power, events);
                    break;
                case BlessingEffect.Focus:
                    foreach (var h in heroes) AddBlessStatus(h, StatusType.Focus, 3, 1f, events);
                    break;
                case BlessingEffect.PartySpeed:
                case BlessingEffect.ActFirst:
                    foreach (var h in heroes) AddBlessStatus(h, StatusType.SpdUp, 3, b.Power, events);
                    break;
                case BlessingEffect.Lightning:
                    foreach (var e in ResolveTargets(TargetType.AllEnemies, actor, null))
                    {
                        int dmg = Math.Max(1, (int)Math.Round(actor.Data.Atk * b.Power));
                        ApplyDamage(e, dmg, false, events, BattleEventKind.Damage);
                    }
                    break;
            }
            // Who pays the Stamina cost: the heroes who got the buff, or the caller for an attack on enemies.
            var payers = b.Target == TargetType.AllEnemies ? new List<Unit> { actor } : heroes;
            foreach (var h in payers)
                if (!BlessedHeroes.Contains(h)) BlessedHeroes.Add(h);

            CheckOutcome();
            return events;
        }

        void AddBlessStatus(Unit h, StatusType st, int turns, float potency, List<BattleEvent> events)
        {
            h.AddStatus(st, turns, potency);
            events.Add(new BattleEvent { Target = h, Kind = BattleEventKind.Status, Text = Unit.StatusShort(st) });
        }

        // ---------- Enemy AI ----------

        // Picks and performs one enemy turn for Current. Returns the events.
        public List<BattleEvent> PerformEnemyTurn()
        {
            if (Current == null || !Current.IsEnemy || Outcome != BattleOutcome.Ongoing) return new List<BattleEvent>();
            Unit actor = Current;
            Unit target;
            Skill s = ChooseEnemySkill(actor, out target);
            if (s == null)
            {
                actor.AddStatus(StatusType.Guard, 1, 0.5f);
                Log(actor.Name + " braces.");
                return new List<BattleEvent> { new BattleEvent { Target = actor, Kind = BattleEventKind.Status, Text = "Guard" } };
            }
            return UseSkill(s, target);
        }

        class Option { public Skill Skill; public Unit Target; public float Weight; }

        Skill ChooseEnemySkill(Unit actor, out Unit target)
        {
            EnemyAI ai = actor.Data.AI ?? new EnemyAI();
            var options = new List<Option>();
            for (int i = 0; i < actor.Data.Skills.Count; i++)
            {
                Skill s = actor.Data.Skills[i];
                float w;
                Unit pick = null;
                if (s.Kind == SkillKind.Damage)
                {
                    w = ai.Attack;
                    if (s.NeedsTargetPick) pick = RandomTarget(ValidTargets(s, actor));
                }
                else if (s.Kind == SkillKind.Heal)
                {
                    w = ai.Heal;
                    pick = LowestHp(Friends(actor), 0.6f);
                    if (pick == null) w = 0f;
                    if (s.Target == TargetType.Self && actor.Hp >= actor.MaxHp * 0.6f) w = 0f;
                }
                else if (s.Status == StatusType.Guard)
                {
                    w = actor.Get(StatusType.Guard) == null ? ai.Defend : 0f;
                }
                else if (s.TargetsEnemies)
                {
                    w = ai.Debuff;
                    var pool = s.NeedsTargetPick ? ValidTargets(s, actor) : ResolveTargets(s.Target, actor, null);
                    pick = FirstWithout(pool, s.Status);
                    if (pick == null) w = 0f;
                    if (!s.NeedsTargetPick) pick = null;
                }
                else
                {
                    w = ai.Buff;
                    var pool = s.NeedsTargetPick ? ValidTargets(s, actor) : ResolveTargets(s.Target, actor, null);
                    Unit lacking = FirstWithout(pool, s.Status);
                    if (lacking == null) w = 0f;
                    pick = s.NeedsTargetPick ? lacking : null;
                }
                if (s.NeedsTargetPick && pick == null) w = 0f;
                if (w > 0f) options.Add(new Option { Skill = s, Target = pick, Weight = w });
            }

            target = null;
            if (options.Count == 0) return null;
            float total = 0f;
            for (int i = 0; i < options.Count; i++) total += options[i].Weight;
            float r = (float)rng.NextDouble() * total;
            for (int i = 0; i < options.Count; i++)
            {
                r -= options[i].Weight;
                if (r <= 0f) { target = options[i].Target; return options[i].Skill; }
            }
            target = options[options.Count - 1].Target;
            return options[options.Count - 1].Skill;
        }

        Unit RandomTarget(List<Unit> pool)
        {
            return pool.Count == 0 ? null : pool[rng.Next(pool.Count)];
        }

        static Unit LowestHp(List<Unit> pool, float below)
        {
            Unit best = null;
            for (int i = 0; i < pool.Count; i++)
            {
                var u = pool[i];
                if (!u.Alive || u.Hp >= u.MaxHp * below) continue;
                if (best == null || (float)u.Hp / u.MaxHp < (float)best.Hp / best.MaxHp) best = u;
            }
            return best;
        }

        static Unit FirstWithout(List<Unit> pool, StatusType st)
        {
            for (int i = 0; i < pool.Count; i++)
                if (pool[i].Alive && pool[i].Get(st) == null) return pool[i];
            return null;
        }
    }
}
