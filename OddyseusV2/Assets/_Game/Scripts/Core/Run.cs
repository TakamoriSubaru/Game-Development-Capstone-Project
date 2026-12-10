using System;
using System.Collections.Generic;
using Oddyseus.Data;

namespace Oddyseus.Core
{
    [Serializable]
    public class HeroState
    {
        public string Id;
        public int Hp;
        public bool Alive = true;
        public int Stamina;
        public List<int> Loadout = new List<int>();   // indices into UnitData.Skills, max 4
    }

    // Everything about one Dungeon run. Plain fields only, so Unity's JsonUtility can save it.
    // The rules live in the other "partial class Run" files: RunBattle, RunNodes, RunEnd.
    [Serializable]
    public partial class Run
    {
        public int Seed;
        public int Floor = 1;
        public int Men;
        public int StartMen;
        public int Food;
        public int Gold;
        public int TimeAtSea;
        public int BattlesWon;

        public List<HeroState> Heroes = new List<HeroState>();
        public List<int> LastParty = new List<int>();          // hero indices fielded last battle

        public List<int> PackOffer = new List<int>();          // 3 Pack ids to choose from
        public int PackId;                                     // 0 = no Pack chosen yet
        public List<int> ClearedPacks = new List<int>();
        public MapGraph Map = new MapGraph();
        public int CurrentNode = -1;                           // -1 = at the start of the map
        public bool NodeResolved = true;
        public bool RevealUnknown;                             // Athena: "?" nodes show their type

        public List<string> Equipment = new List<string>();
        public List<string> Blessings = new List<string>();
        public List<int> SoldShopSlots = new List<int>();

        // what this run has met, copied into MetaProgress (Armory / Maps discovery)
        public List<string> SeenEnemies = new List<string>();
        public List<string> SeenBlessings = new List<string>();

        public RunStatus Status = RunStatus.Active;
        public string EndingId = "";
        public string Notice = "";                             // message the Map screen shows once

        // ---------- setup ----------

        // heroIds = the heroes the player has unlocked (null = every hero, used by the simulator).
        public static Run Create(int seed, IList<string> heroIds = null)
        {
            var r = new Run { Seed = seed };
            r.Men = r.StartMen = Balance.StartMen;
            r.Food = Balance.StartFood;
            r.Gold = Balance.StartGold;
            foreach (var d in HeroCatalog.All)
            {
                if (heroIds != null && !heroIds.Contains(d.Id)) continue;
                var h = new HeroState { Id = d.Id, Hp = d.MaxHp, Stamina = Balance.MaxStamina };
                for (int i = 0; i < Math.Min(Balance.LoadoutSize, d.Skills.Count); i++) h.Loadout.Add(i);
                r.Heroes.Add(h);
            }
            for (int i = 0; i < Math.Min(Balance.PartySize, r.Heroes.Count); i++) r.LastParty.Add(i);
            r.OfferPacks();
            return r;
        }

        // A seeded random for one purpose. The same salt always gives the same result for this run,
        // so reloading a save cannot reroll an event or a shop.
        public Random Rng(int salt)
        {
            unchecked { return new Random(Seed * 486187739 + Floor * 7919 + PackId * 104729 + salt); }
        }

        public UnitData HeroData(int index) { return HeroCatalog.Get(Heroes[index].Id); }

        public int HeroMaxHp(int index) { return HeroData(index).MaxHp; }

        public int IndexOfHero(string id)
        {
            for (int i = 0; i < Heroes.Count; i++) if (Heroes[i].Id == id) return i;
            return -1;
        }

        public List<Skill> EquippedSkills(int heroIndex)
        {
            var d = HeroData(heroIndex);
            var list = new List<Skill>();
            foreach (int k in Heroes[heroIndex].Loadout)
                if (k >= 0 && k < d.Skills.Count) list.Add(d.Skills[k]);
            return list;
        }

        // Equip or unequip a skill (GDD 5.2: 4 of 8). Returns false if the loadout is full or would be empty.
        public bool ToggleSkill(int heroIndex, int skillIndex)
        {
            var lo = Heroes[heroIndex].Loadout;
            if (lo.Contains(skillIndex))
            {
                if (lo.Count <= 1) return false;
                lo.Remove(skillIndex);
                return true;
            }
            if (lo.Count >= Balance.LoadoutSize) return false;
            lo.Add(skillIndex);
            lo.Sort();
            return true;
        }

        public int AliveHeroCount
        {
            get
            {
                int n = 0;
                foreach (var h in Heroes) if (h.Alive) n++;
                return n;
            }
        }

        // ---------- Packs ----------

        public bool NeedsPackChoice { get { return Status == RunStatus.Active && PackId == 0; } }

        public PackDef CurrentPack { get { return PackCatalog.Get(PackId); } }

        public void OfferPacks()
        {
            PackOffer.Clear();
            var pool = PackCatalog.ForFloor(Floor);
            var rng = Rng(11);
            while (PackOffer.Count < Balance.PackChoices && pool.Count > 0)
            {
                int k = rng.Next(pool.Count);
                PackOffer.Add(pool[k].Id);
                pool.RemoveAt(k);
            }
        }

        public void ChoosePack(int packId)
        {
            var p = PackCatalog.Get(packId);
            if (p == null || !PackOffer.Contains(packId)) return;
            PackId = packId;
            PackOffer.Clear();
            Map = MapGraph.Generate(Rng(23).Next(), p.GodRealmChance);
            CurrentNode = -1;
            NodeResolved = true;
            RevealUnknown = false;
            SoldShopSlots.Clear();
        }

        // ---------- map movement ----------

        public MapNode CurrentMapNode { get { return Map.Get(CurrentNode); } }

        public List<int> Reachable()
        {
            var list = new List<int>();
            if (Status != RunStatus.Active || PackId == 0 || !NodeResolved) return list;
            if (CurrentNode < 0)
            {
                foreach (var n in Map.InColumn(0)) list.Add(n.Id);
                return list;
            }
            var cur = CurrentMapNode;
            if (cur != null) list.AddRange(cur.Next);
            return list;
        }

        public bool CanEnter(int nodeId) { return Reachable().Contains(nodeId); }

        // Move onto a node. "?" nodes become their real type here. Returns null if not allowed.
        public MapNode Enter(int nodeId)
        {
            if (!CanEnter(nodeId)) return null;
            var n = Map.Get(nodeId);
            if (n.Type == NodeType.Unknown)
            {
                n.WasUnknown = true;
                n.Type = MapGraph.ResolveUnknown(Rng(1000 + nodeId), n.Column);
            }
            n.Visited = true;
            CurrentNode = nodeId;
            NodeResolved = false;
            SoldShopSlots.Clear();
            TimeAtSea++;
            return n;
        }

        // The type the map shows. The crew can only scout a few islands ahead (Balance.ScoutRange);
        // everything further away shows as "?". The Boss is always known. Athena reveals the whole map.
        public NodeType ShownType(MapNode n)
        {
            if (n.Visited || n.Type == NodeType.Boss) return n.Type;
            if (RevealUnknown)
                return n.Type == NodeType.Unknown ? MapGraph.ResolveUnknown(Rng(1000 + n.Id), n.Column) : n.Type;
            int here = CurrentMapNode != null ? CurrentMapNode.Column : -1;
            if (n.Column > here + Balance.ScoutRange) return NodeType.Unknown;
            return n.Type;
        }

        public static bool IsBattleNode(NodeType t)
        {
            return t == NodeType.Battle || t == NodeType.Elite || t == NodeType.Boss || t == NodeType.GodRealm;
        }

        // True while the player stands on a battle node that is not finished (e.g. after Continue).
        public bool PendingBattle
        {
            get { var n = CurrentMapNode; return n != null && !NodeResolved && IsBattleNode(n.Type); }
        }
    }
}
