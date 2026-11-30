using System;
using System.Collections.Generic;
using Oddyseus.Core;

namespace Oddyseus.Data
{
    // Event islands (GDD 4: story moments with choices) and Resource islands (3 hidden outcomes).
    // Adding an event = adding one Ev(...) to the list. Texts are drafts for the writers.
    public static class EventCatalog
    {
        static EventOutcome O(string text) { return new EventOutcome { Text = text }; }

        static EventChoice C(string text, params EventOutcome[] outcomes)
        {
            return new EventChoice { Text = text, Outcomes = new List<EventOutcome>(outcomes) };
        }

        static EventDef Ev(string id, string title, string body, params EventChoice[] choices)
        {
            return new EventDef { Id = id, Title = title, Body = body, Choices = new List<EventChoice>(choices) };
        }

        public static readonly List<EventDef> Events = new List<EventDef>
        {
            Ev("shrine", "A Forgotten Shrine",
               "Vines cover a small altar to the gods. A few coins still glint in the offering bowl.",
               C("Leave an offering (Gold -30)", new EventOutcome { Text = "The air grows warm. Someone up there is listening.", Gold = -30, BlessingId = "random" }),
               C("Take the coins", new EventOutcome { Weight = 2, Text = "Nobody stops you.", Gold = 35 },
                                   new EventOutcome { Weight = 1, Text = "Thunder rolls. A storm batters the ship that night.", Gold = 35, HpPercent = -0.15f }),
               C("Pray and move on", new EventOutcome { Text = "The crew feels lighter.", Stamina = 1 })),

            Ev("castaway", "The Castaway",
               "A thin man waves from a rock, begging to be taken aboard.",
               C("Take him aboard (Food -1)", new EventOutcome { Weight = 3, Text = "He rows hard to repay you.", Food = -1, Men = 1 },
                                              new EventOutcome { Weight = 1, Text = "He steals what he can and slips away at night.", Food = -2, Gold = -20 }),
               C("Sail past", O("His cries fade behind you."))),

            Ev("merchant", "Phoenician Trader",
               "A trading ship pulls alongside. The captain grins and shows his goods.",
               C("Buy supplies (Gold -25)", new EventOutcome { Text = "Barrels of grain and dried fish.", Gold = -25, Food = 3 }),
               C("Trade Food for gold (Food -2)", new EventOutcome { Text = "He pays well for fresh food.", Food = -2, Gold = 45 }),
               C("Wave him off", O("The trader shrugs and sails away."))),

            Ev("wine", "Cask of Strong Wine",
               "The crew finds a cask of dark, strong wine in a cave.",
               C("Drink and celebrate", new EventOutcome { Weight = 2, Text = "Songs and laughter. Everyone sleeps well.", HpPercent = 0.2f, Stamina = 1 },
                                        new EventOutcome { Weight = 1, Text = "Too much wine. A sailor falls overboard in the dark.", HpPercent = 0.1f, Men = -1 }),
               C("Save it for trade", new EventOutcome { Text = "It will fetch a good price.", Gold = 30 })),

            Ev("tiresias", "Whispers of a Seer",
               "An old blind man sits by the shore. He knows your name.",
               C("Listen to his prophecy", new EventOutcome { Text = "His words point the way. The crew trusts the course.", Stamina = 1, TimeAtSea = -2 }),
               C("Ask about the fallen", new EventOutcome { Weight = 1, Text = "He reaches into the dark and pulls back a lost friend.", ReviveOne = true, HpPercent = -0.1f },
                                        new EventOutcome { Weight = 1, Text = "\"Not yet,\" he says. The cold of the dead stays with you.", HpPercent = -0.1f })),

            Ev("storm", "Sudden Storm",
               "Black clouds race across the sky. The waves rise higher and higher.",
               C("Row through it", new EventOutcome { Weight = 1, Text = "You make it, but the oars took their toll.", HpPercent = -0.1f },
                                   new EventOutcome { Weight = 1, Text = "A wave sweeps a man away.", Men = -1 }),
               C("Wait it out on shore", new EventOutcome { Text = "Safe, but the days pass and the food goes.", Food = -2, TimeAtSea = 3 })),

            Ev("shipwreck", "Old Shipwreck",
               "A broken warship lies on the rocks. Its hold might still hold treasure.",
               C("Search the hold", new EventOutcome { Weight = 2, Text = "Bronze gear, still sharp.", EquipmentId = "random" },
                                    new EventOutcome { Weight = 1, Text = "Crabs, rot and a nasty cut.", HpPercent = -0.1f, Gold = 15 }),
               C("Salvage the wood", new EventOutcome { Text = "Good timber to sell.", Gold = 25 })),

            Ev("cattle", "Grazing Cattle",
               "Fat cattle graze by the shore with no herdsman in sight.",
               C("Feast on one", new EventOutcome { Weight = 2, Text = "The crew eats well tonight.", Food = 3, HpPercent = 0.1f },
                                 new EventOutcome { Weight = 1, Text = "They were sacred. The gods are angry.", Food = 3, Men = -2 }),
               C("Leave them be", O("Something about them felt wrong anyway."))),

            Ev("nymph", "The Spring Nymph",
               "A nymph rises from a clear spring and offers the crew a drink.",
               C("Drink", new EventOutcome { Text = "Cold, clean water. Wounds close.", HpPercent = 0.3f }),
               C("Fill the barrels", new EventOutcome { Text = "Fresh water for the journey.", Food = 2 })),

            Ev("arena", "Challenge of the Locals",
               "Island warriors challenge your best fighter to a friendly bout.",
               C("Accept the challenge", new EventOutcome { Weight = 2, Text = "Your champion wins! The locals pay up.", Gold = 50, HpPercent = -0.05f },
                                         new EventOutcome { Weight = 1, Text = "A hard loss. Bruised pride and bruised ribs.", HpPercent = -0.15f }),
               C("Decline politely", new EventOutcome { Text = "They share a meal anyway.", Food = 1 })),
        };

        public static EventDef Random(Random rng, int floor)
        {
            return Events[rng.Next(Events.Count)];
        }

        // ---------- Resource islands ----------
        // GDD 4: the 3 choices hide 3 outcomes: Food only (safe), more Food but HP lost,
        // the most Food but HP and Men lost. Which choice is which is shuffled per island.

        static readonly string[] Stories =
        {
            "A signal fire still burns on the shore, but no ship is in sight. Where should the crew search for supplies?",
            "Fresh tracks lead off the beach and into the trees. Something fed here not long ago.",
            "A wrecked ship lies half-sunk in the shallows, its hold still sealed.",
        };

        static readonly string[][] Places =
        {
            new[] { "Search the beach", "Climb the cliffs", "Explore the cove" },
            new[] { "Follow the tracks", "Check the stream", "Search the grove" },
            new[] { "Open the hold", "Search the deck", "Break into the cabin" },
        };

        public static EventDef Resource(Random rng)
        {
            int s = rng.Next(Stories.Length);
            var outcomes = new List<EventOutcome>
            {
                new EventOutcome { Text = "An easy find.", Food = 2 },
                new EventOutcome { Text = "A good haul, but the crew got hurt getting it.", Food = 4, HpPercent = -0.10f },
                new EventOutcome { Text = "A huge haul, but it cost blood and a man's life.", Food = 6, HpPercent = -0.15f, Men = -1 },
            };
            for (int i = outcomes.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                var t = outcomes[i]; outcomes[i] = outcomes[j]; outcomes[j] = t;
            }
            var ev = new EventDef { Id = "resource", Title = "Resource Island", Body = Stories[s] + "\n\nEach choice hides a different reward and cost." };
            for (int i = 0; i < 3; i++) ev.Choices.Add(C(Places[s][i], outcomes[i]));
            return ev;
        }
    }
}
