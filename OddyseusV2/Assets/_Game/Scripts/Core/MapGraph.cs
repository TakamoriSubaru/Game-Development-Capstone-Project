using System;
using System.Collections.Generic;
using Oddyseus.Data;

namespace Oddyseus.Core
{
    [Serializable]
    public class MapNode
    {
        public int Id;
        public int Column;
        public int Lane;
        public NodeType Type;
        public bool Visited;
        public bool WasUnknown;           // was a "?" node before it was entered
        public List<int> Next = new List<int>();
    }

    // One Pack = one map of 9 islands from left to right (GDD 3):
    //   column 0       : Battle
    //   columns 1-2    : random (Battle / Event / Resource / ?)
    //   column 3       : Rest Stop
    //   columns 4-6    : random (can also be Elite or God Realm)
    //   column 7       : Rest Stop
    //   column 8       : Boss
    // Several paths run across lanes, Slay the Spire style, and all end at the Boss.
    [Serializable]
    public class MapGraph
    {
        public const int Columns = 9;
        public const int Lanes = 4;
        public const int Paths = 3;

        public List<MapNode> Nodes = new List<MapNode>();

        public MapNode Get(int id)
        {
            return id >= 0 && id < Nodes.Count ? Nodes[id] : null;
        }

        public List<MapNode> InColumn(int column)
        {
            var list = new List<MapNode>();
            for (int i = 0; i < Nodes.Count; i++) if (Nodes[i].Column == column) list.Add(Nodes[i]);
            return list;
        }

        public MapNode Boss
        {
            get
            {
                for (int i = 0; i < Nodes.Count; i++) if (Nodes[i].Type == NodeType.Boss) return Nodes[i];
                return null;
            }
        }

        public static bool IsRestColumn(int c) { return c == 3 || c == 7; }

        public static MapGraph Generate(int seed, float godRealmChance)
        {
            var rng = new Random(seed);
            var g = new MapGraph();
            var grid = new MapNode[Columns - 1, Lanes];   // last column is the single Boss node

            for (int p = 0; p < Paths; p++)
            {
                // spread the path starts over the lanes so the map does not collapse into one line
                int lane = Math.Min(Lanes - 1, p * Lanes / Paths + rng.Next(2));
                MapNode prev = null;
                for (int c = 0; c < Columns - 1; c++)
                {
                    if (c > 0)
                    {
                        int step = rng.Next(3) - 1;
                        lane = Math.Max(0, Math.Min(Lanes - 1, lane + step));
                    }
                    if (grid[c, lane] == null)
                    {
                        var n = new MapNode { Id = g.Nodes.Count, Column = c, Lane = lane, Type = PickType(c, rng) };
                        g.Nodes.Add(n);
                        grid[c, lane] = n;
                    }
                    var cur = grid[c, lane];
                    if (prev != null && !prev.Next.Contains(cur.Id)) prev.Next.Add(cur.Id);
                    prev = cur;
                }
            }

            var boss = new MapNode { Id = g.Nodes.Count, Column = Columns - 1, Lane = Lanes / 2, Type = NodeType.Boss };
            g.Nodes.Add(boss);
            foreach (var n in g.InColumn(Columns - 2)) n.Next.Add(boss.Id);

            // God Realm (GDD 4): some Packs place one God Realm island in the second half.
            if (rng.NextDouble() < godRealmChance)
            {
                var pool = new List<MapNode>();
                foreach (var n in g.Nodes) if (n.Column >= 4 && n.Column <= 6) pool.Add(n);
                if (pool.Count > 0) pool[rng.Next(pool.Count)].Type = NodeType.GodRealm;
            }
            return g;
        }

        static NodeType PickType(int column, Random rng)
        {
            if (column == 0) return NodeType.Battle;
            if (IsRestColumn(column)) return NodeType.RestStop;

            int battle = Balance.MapWeightBattle, ev = Balance.MapWeightEvent, res = Balance.MapWeightResource;
            int unknown = Balance.MapWeightUnknown, elite = column >= 4 ? Balance.MapWeightElite : 0;
            int r = rng.Next(battle + ev + res + unknown + elite);
            if ((r -= battle) < 0) return NodeType.Battle;
            if ((r -= ev) < 0) return NodeType.Event;
            if ((r -= res) < 0) return NodeType.Resource;
            if ((r -= unknown) < 0) return NodeType.Unknown;
            return NodeType.Elite;
        }

        // What a "?" node turns into when entered.
        public static NodeType ResolveUnknown(Random rng, int column)
        {
            int r = rng.Next(100);
            if (r < 40) return NodeType.Battle;
            if (r < 70) return NodeType.Event;
            if (r < 90 || column < 4) return NodeType.Resource;
            return NodeType.Elite;
        }

        public static string TypeName(NodeType t)
        {
            switch (t)
            {
                case NodeType.RestStop: return "Rest Stop";
                case NodeType.GodRealm: return "God Realm";
                case NodeType.Unknown: return "Unknown";
            }
            return t.ToString();
        }
    }
}
