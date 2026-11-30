using Oddyseus.Data;

namespace Oddyseus.Core
{
    // Floor progress, losing and endings.
    public partial class Run
    {
        // Called after a node is finished. Beating the Boss clears the Pack and moves to the next Floor.
        void Advance()
        {
            if (Status != RunStatus.Active) return;
            var n = CurrentMapNode;
            if (n == null || n.Type != NodeType.Boss || !NodeResolved) return;

            var pack = CurrentPack;
            if (pack != null && !ClearedPacks.Contains(pack.Id)) ClearedPacks.Add(pack.Id);

            if (Floor >= Balance.Floors)
            {
                Status = RunStatus.Won;
                EndingId = EndingCatalog.Decide(this).Id;
                return;
            }

            Floor++;
            PackId = 0;
            Map = new MapGraph();
            CurrentNode = -1;
            NodeResolved = true;
            RevealUnknown = false;
            OfferPacks();
            Notice = (pack != null ? pack.Name + " is behind you." : "Pack cleared.") + "\nFloor " + Floor + " begins. Choose your next Pack.";
            if (Floor == Balance.Floors)
                Notice += "\n\nThis is the last Floor before Ithaca.\n" + EndingCatalog.Forecast(this);
        }

        // GDD 6.1: the run is lost when Men reaches 0. Also lost when no hero is left,
        // or when Odysseus falls (the story cannot go on without him).
        public bool CheckLoss()
        {
            if (Status != RunStatus.Active) return Status == RunStatus.Lost;
            string why = null;
            if (Men <= 0) why = "There are no men left to row. The ship drifts away.";
            else if (AliveHeroCount == 0) why = "Every hero has fallen.";
            else if (Balance.OdysseusDeathEndsRun)
            {
                int o = IndexOfHero("odysseus");
                if (o >= 0 && !Heroes[o].Alive) why = "Odysseus has fallen. Ithaca will never see its king again.";
            }
            if (why == null) return false;
            Status = RunStatus.Lost;
            EndingId = "lost";
            Notice = why;
            return true;
        }

        public EndingDef Ending { get { return EndingCatalog.Get(EndingId); } }
    }
}
