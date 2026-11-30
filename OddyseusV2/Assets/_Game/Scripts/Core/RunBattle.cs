using System;
using System.Collections.Generic;
using Oddyseus.Data;

namespace Oddyseus.Core
{
    public class Encounter
    {
        public string Title;
        public BattleEnv Env;
        public List<UnitData> Enemies = new List<UnitData>();
        public int Gold;
    }

    public class BattleReport
    {
        public bool Victory;
        public bool CanRetry;                         // lost a Boss fight but the run goes on
        public List<string> Lines = new List<string>();
        public string Text { get { return string.Join("\n", Lines.ToArray()); } }
    }

    public partial class Run
    {
        // The enemies on the current node. Same result every time for the same node.
        public Encounter PlanEncounter()
        {
            var node = CurrentMapNode;
            var pack = CurrentPack;
            if (node == null || pack == null) return null;
            return EnemyCatalog.BuildEncounter(pack, Floor, node.Type, Rng(2000 + node.Id));
        }

        // Heroes that may go into battle: alive with Stamina left (GDD 5.3).
        // If nobody has Stamina, every living hero may fight but is Exhausted (weaker).
        public List<int> FieldableHeroes(out bool exhausted)
        {
            var list = new List<int>();
            for (int i = 0; i < Heroes.Count; i++)
                if (Heroes[i].Alive && Heroes[i].Stamina > 0) list.Add(i);
            exhausted = list.Count == 0;
            if (exhausted)
                for (int i = 0; i < Heroes.Count; i++) if (Heroes[i].Alive) list.Add(i);
            return list;
        }

        // Suggested party: last party first, then fill up to 4.
        public List<int> DefaultParty()
        {
            bool exhausted;
            var ok = FieldableHeroes(out exhausted);
            var party = new List<int>();
            foreach (int i in LastParty) if (ok.Contains(i) && party.Count < Balance.PartySize) party.Add(i);
            foreach (int i in ok) if (!party.Contains(i) && party.Count < Balance.PartySize) party.Add(i);
            return party;
        }

        // Pays Food and Stamina, then builds the battle. notes = lines to show the player (hunger, exhaustion...).
        public BattleSystem StartBattle(List<int> fielded, Encounter enc, out List<string> notes)
        {
            notes = new List<string>();
            bool exhausted;
            var ok = FieldableHeroes(out exhausted);
            var party = new List<int>();
            foreach (int i in fielded) if (ok.Contains(i) && !party.Contains(i) && party.Count < Balance.PartySize) party.Add(i);
            if (party.Count == 0) party = DefaultParty();
            LastParty = new List<int>(party);

            // Food: 1 per battle. Without Food the fielded heroes go hungry (GDD 6.1).
            bool hungry = Food <= 0;
            if (!hungry) Food--;
            else notes.Add("No Food! The party fights hungry (-" + Pct(Balance.HungerHpLoss) + " HP).");

            var synergies = SynergyCatalog.Resolve(HeroIds(party));
            bool doubt = false;
            foreach (var s in synergies) if (s.ExtraStaminaCost > 0) doubt = true;

            // Stamina: fielded heroes pay 1, benched heroes recover 1.
            for (int i = 0; i < Heroes.Count; i++)
            {
                var h = Heroes[i];
                if (!h.Alive) continue;
                if (party.Contains(i))
                {
                    int cost = 1;
                    foreach (var s in synergies)
                        if (s.ExtraStaminaCost > 0 && Array.IndexOf(s.Requires, h.Id) >= 0) cost += s.ExtraStaminaCost;
                    h.Stamina = Math.Max(0, h.Stamina - cost);
                }
                else h.Stamina = Math.Min(Balance.MaxStamina, h.Stamina + 1);
            }
            if (doubt) notes.Add("Doubt in the Ranks: Odysseus and Eurylochus use extra Stamina.");
            if (exhausted) notes.Add("Everyone is exhausted. The party fights at " + Pct(1f - Balance.ExhaustedPenalty) + " strength.");

            var allies = new List<Unit>();
            foreach (int i in party)
            {
                var d = HeroData(i).Clone();
                d.Skills = EquippedSkills(i);
                var u = new Unit(d, false, Heroes[i].Hp, d.MaxHp) { HeroIndex = i };
                if (hungry) u.Hp = Math.Max(1, u.Hp - (int)Math.Ceiling(u.MaxHp * Balance.HungerHpLoss));
                if (exhausted)
                {
                    u.AddMod(new StatMod(StatKey.Atk, -Balance.ExhaustedPenalty));
                    u.AddMod(new StatMod(StatKey.Def, -Balance.ExhaustedPenalty));
                }
                foreach (var eqId in Equipment)
                {
                    var eq = ItemCatalog.GetEquipment(eqId);
                    if (eq != null) foreach (var m in eq.Mods) u.AddMod(m);
                }
                allies.Add(u);
            }

            var enemies = new List<Unit>();
            foreach (var d in enc.Enemies) enemies.Add(new Unit(d, true, d.MaxHp, d.MaxHp));

            var b = new BattleSystem(allies, enemies, Rng(3000 + CurrentNode + TimeAtSea * 31).Next());
            SynergyCatalog.Apply(b, synergies);
            return b;
        }

        List<string> HeroIds(List<int> party)
        {
            var ids = new List<string>();
            foreach (int i in party) ids.Add(Heroes[i].Id);
            return ids;
        }

        // Writes the result back into the run: HP, deaths, rewards, Blessings used.
        public BattleReport FinishBattle(BattleSystem b, Encounter enc)
        {
            var rep = new BattleReport { Victory = b.Outcome == BattleOutcome.Victory };
            var node = CurrentMapNode;

            foreach (var u in b.Allies)
            {
                var h = Heroes[u.HeroIndex];
                h.Hp = Math.Max(0, Math.Min(u.Hp, HeroMaxHp(u.HeroIndex)));
                if (h.Hp <= 0 && h.Alive)
                {
                    h.Alive = false;
                    h.Stamina = 0;
                    Men = Math.Max(0, Men - Balance.MenLostPerHeroDeath);
                    rep.Lines.Add(u.Name + " has fallen. (Men -" + Balance.MenLostPerHeroDeath + ")");
                }
            }

            foreach (var id in b.UsedBlessings) Blessings.Remove(id);
            if (b.UsedBlessings.Contains("athena")) RevealUnknown = true;
            foreach (var u in b.BlessedHeroes)
            {
                var h = Heroes[u.HeroIndex];
                if (h.Alive && h.Stamina > 0)
                {
                    h.Stamina = 0;
                    rep.Lines.Add(u.Name + " is drained by the Blessing (Stamina 0).");
                }
            }

            if (rep.Victory)
            {
                BattlesWon++;
                float bonus = 0f, heal = 0f;
                foreach (var eqId in Equipment)
                {
                    var eq = ItemCatalog.GetEquipment(eqId);
                    if (eq == null) continue;
                    bonus += eq.GoldBonus;
                    heal += eq.AfterBattleHeal;
                }
                int gold = (int)Math.Round(enc.Gold * (1f + bonus));
                Gold += gold;
                rep.Lines.Insert(0, "Victory! Gold +" + gold + ".");

                if (heal > 0f) HealFielded(b, heal);

                if (node.Type == NodeType.Elite)
                {
                    var eq = ItemCatalog.RandomBoon(Rng(4000 + node.Id), Equipment);
                    if (eq != null) { Equipment.Add(eq.Id); rep.Lines.Add("Found equipment: " + eq.Name + " - " + eq.Description); }
                }
                if (node.Type == NodeType.GodRealm)
                {
                    var bl = ItemCatalog.RandomBlessing(Rng(4100 + node.Id));
                    if (GiveBlessing(bl.Id)) rep.Lines.Add("The gods favor you: Blessing of " + bl.God + ".");
                    else rep.Lines.Add("A Blessing of " + bl.God + " was offered, but you cannot carry more.");
                }
                if (node.Type == NodeType.Boss)
                {
                    var eq = ItemCatalog.ForPack(PackId);
                    if (eq != null && !Equipment.Contains(eq.Id)) { Equipment.Add(eq.Id); rep.Lines.Add("Boss trophy: " + eq.Name + " - " + eq.Description); }
                }
                NodeResolved = true;
            }
            else
            {
                Men = Math.Max(0, Men - Balance.MenLostOnDefeat);
                rep.Lines.Insert(0, "Defeat. The crew retreats to the ship. (Men -" + Balance.MenLostOnDefeat + ")");
                // GDD 5.3: losing one battle does not end the run. A Boss must still be beaten to go on.
                if (node.Type == NodeType.Boss) rep.CanRetry = true;
                else NodeResolved = true;
            }

            if (CheckLoss()) { rep.CanRetry = false; rep.Lines.Add(Notice); return rep; }
            if (NodeResolved) Advance();
            return rep;
        }

        void HealFielded(BattleSystem b, float pct)
        {
            foreach (var u in b.Allies)
            {
                var h = Heroes[u.HeroIndex];
                if (!h.Alive) continue;
                int max = HeroMaxHp(u.HeroIndex);
                h.Hp = Math.Min(max, h.Hp + (int)Math.Ceiling(max * pct));
            }
        }

        public bool GiveBlessing(string id)
        {
            if (Blessings.Count >= Balance.MaxBlessings) return false;
            Blessings.Add(id);
            return true;
        }

        static string Pct(float f) { return Math.Round(f * 100f) + "%"; }
    }
}
