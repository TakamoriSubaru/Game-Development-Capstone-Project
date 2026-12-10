// Plays many full runs with a simple bot, outside Unity, to catch crashes and check balance.
// Build and run (Linux, needs mono):
//   mcs -out:sim.exe Tools/Simulator/Simulator.cs $(find Assets/_Game/Scripts/Core Assets/_Game/Scripts/Data -name "*.cs")
//   mono sim.exe 500
using System;
using System.Collections.Generic;
using Oddyseus.Core;
using Oddyseus.Data;

public static class Simulator
{
    // A "decent player" bot: heal when someone is low, otherwise hit the weakest enemy hard.
    static Skill Pick(BattleSystem b, Unit u, Random bot, out Unit target)
    {
        target = null;
        var skills = u.Data.Skills;
        Unit low = null;
        foreach (var a in b.Allies) if (a.Alive && a.Hp < a.MaxHp * 0.45f && (low == null || a.Hp < low.Hp)) low = a;
        if (low != null)
            foreach (var s in skills)
                if (s.Kind == SkillKind.Heal && (s.Target != TargetType.Self || low == u)) { target = s.NeedsTargetPick ? low : null; return s; }

        int enemies = 0;
        Unit weakest = null;
        foreach (var e in b.Enemies) if (e.Alive) { enemies++; if (weakest == null || e.Hp < weakest.Hp) weakest = e; }

        if (b.Round == 1 && bot.Next(2) == 0)
            foreach (var s in skills)
                if (s.Kind == SkillKind.Status && (s.Target == TargetType.AllAllies || s.Target == TargetType.AllEnemies)) return s;

        Skill best = null;
        float bestScore = -1f;
        foreach (var s in skills)
        {
            if (s.Kind != SkillKind.Damage) continue;
            float score = s.Power * (s.Target == TargetType.AllEnemies ? enemies : 1);
            if (score > bestScore) { bestScore = score; best = s; }
        }
        if (best == null) best = skills[0];
        if (best.NeedsTargetPick) target = best.TargetsEnemies ? weakest : u;
        return best;
    }

    static int battles, wins, nodes, longBattles;

    // Plays one run to the end with the bot. afterStep runs after every battle and node (like a save).
    public static void PlayRun(Run run, Random bot, Action afterStep)
    {
        int guard = 0;
        while (run.Status == RunStatus.Active && guard++ < 500)
        {
            if (run.NeedsPackChoice) { run.ChoosePack(run.PackOffer[bot.Next(run.PackOffer.Count)]); continue; }

            if (run.PendingBattle)
            {
                var enc = run.PlanEncounter();
                List<string> notes;
                var b = run.StartBattle(run.DefaultParty(), enc, out notes);
                b.Begin();
                int turns = 0;
                while (b.Outcome == BattleOutcome.Ongoing && turns++ < 400)
                {
                    var u = b.NextActor();
                    if (u == null) break;
                    if (u.IsEnemy) { b.PerformEnemyTurn(); continue; }
                    if (run.Blessings.Count > 0 && bot.Next(6) == 0)
                    {
                        var bl = ItemCatalog.GetBlessing(run.Blessings[0]);
                        if (!b.UsedBlessings.Contains(bl.Id))
                        {
                            b.UseBlessing(bl, b.BlessingNeedsTarget(bl) ? u : null);
                            continue;
                        }
                    }
                    Unit t;
                    var s = Pick(b, u, bot, out t);
                    b.UseSkill(s, t);
                }
                if (turns >= 400) longBattles++;
                battles++;
                var rep = run.FinishBattle(b, enc);
                if (rep.Victory) wins++;
                if (afterStep != null) afterStep();
                continue;
            }

            var reach = run.Reachable();
            if (reach.Count == 0) throw new Exception("Stuck: no reachable node. Floor " + run.Floor + " node " + run.CurrentNode);
            var node = run.Enter(reach[bot.Next(reach.Count)]);
            nodes++;
            if (afterStep != null) afterStep();
            switch (node.Type)
            {
                case NodeType.Event:
                case NodeType.Resource:
                    var ev = run.CurrentEvent();
                    run.ChooseEvent(bot.Next(ev.Choices.Count));
                    break;
                case NodeType.RestStop:
                    bool hurt = false;
                    for (int i = 0; i < run.Heroes.Count; i++) if (run.Heroes[i].Alive && run.Heroes[i].Hp < run.HeroMaxHp(i) * 0.6f) hurt = true;
                    if (hurt) run.Rest();
                    else
                    {
                        var stock = run.ShopStock();
                        string msg;
                        for (int i = 0; i < stock.Count; i++) if (stock[i].Price <= run.Gold) run.Buy(i, out msg);
                        run.LeaveShop();
                    }
                    break;
            }
        }
        if (guard >= 500) throw new Exception("Run did not finish: seed " + run.Seed);
    }

    public static int Main(string[] args)
    {
        int runs = args.Length > 0 ? int.Parse(args[0]) : 300;
        var endings = new Dictionary<string, int>();
        var floors = new int[Balance.Floors + 2];
        var bot = new Random(12345);

        for (int r = 0; r < runs; r++)
        {
            var run = Run.Create(1000 + r);
            PlayRun(run, bot, null);
                        string key = run.EndingId == "lost" ? "lost: " + run.Notice : run.EndingId;
            endings[key] = endings.ContainsKey(key) ? endings[key] + 1 : 1;
            floors[run.Floor]++;
        }

        Console.WriteLine("Runs: " + runs + "  Nodes: " + nodes + "  Battles: " + battles + "  Battle win rate: " + (100 * wins / Math.Max(1, battles)) + "%  Stuck battles: " + longBattles);
        foreach (var kv in endings) Console.WriteLine("  Ending " + kv.Key + ": " + kv.Value);
        for (int f = 1; f < floors.Length; f++) Console.WriteLine("  Ended on floor " + f + ": " + floors[f]);
        return 0;
    }
}
