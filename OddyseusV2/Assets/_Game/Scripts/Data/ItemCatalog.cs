using System;
using System.Collections.Generic;
using Oddyseus.Core;

namespace Oddyseus.Data
{
    // Equipment (boss trophies + Shop boons) and Blessings (GDD 6.2).
    // Every effect written in a description is really applied in battle.
    public static class ItemCatalog
    {
        static StatMod Atk(float v) { return new StatMod(StatKey.Atk, v); }
        static StatMod Def(float v) { return new StatMod(StatKey.Def, v); }
        static StatMod Spd(float v) { return new StatMod(StatKey.Speed, v); }
        static StatMod Crit(float v) { return new StatMod(StatKey.Crit, v); }
        static StatMod Hp(float v) { return new StatMod(StatKey.MaxHp, v); }
        static StatMod Heal(float v) { return new StatMod(StatKey.Heal, v); }

        static EquipmentDef Trophy(int pack, string id, string name, string desc, params StatMod[] mods)
        {
            return new EquipmentDef { Id = id, Name = name, Description = desc, PackId = pack, Mods = mods };
        }

        static EquipmentDef Boon(string id, string name, string desc, int price, params StatMod[] mods)
        {
            return new EquipmentDef { Id = id, Name = name, Description = desc, Price = price, Mods = mods };
        }

        public static readonly List<EquipmentDef> Equipment = new List<EquipmentDef>
        {
            // Boss trophies: one per Pack, always dropped by that Pack's boss.
            Trophy(1, "cicone_spearhead", "Cicone Spearhead", "Still sharp. Still hungry.", Atk(0.10f), Crit(0.05f)),
            Trophy(2, "lotus_garland", "Lotus Garland", "Its scent soothes wounds.", Heal(0.20f)),
            Trophy(3, "club_splinter", "Club Splinter", "A giant's weight. Hard to swing, harder to stop.", Atk(0.20f), Spd(-1)),
            Trophy(4, "tritons_conch", "Triton's Conch", "The sea's voice shields those who carry it.", Def(0.15f)),
            Trophy(5, "bag_of_winds", "Bag of Winds", "A little wind for the oars.", Spd(1)),
            Trophy(6, "boulder_sling", "Boulder Sling", "Made for throwing things that should not fly.", Atk(0.15f)),
            Trophy(7, "moly_herb", "Moly Herb", "A god's herb. Witchcraft slides off it.", Hp(0.10f), Def(0.10f)),
            Trophy(8, "wax_earplugs", "Wax Earplugs", "Some voices are better left unheard.", Def(0.15f), Hp(0.05f)),
            new EquipmentDef { Id = "cattle_bell", Name = "Cattle Bell", Description = "Wealth seems to follow its ringing.", PackId = 9, GoldBonus = 0.25f },
            Trophy(10, "rock_plate", "Rock Plate", "Heavy as the cliffs it came from.", Def(0.25f), Spd(-1)),
            Trophy(11, "ajax_shield_shard", "Ajax's Shield Shard", "A piece of the greatest shield of Troy.", Def(0.20f)),
            Trophy(12, "boulder_chip", "Boulder Chip", "Endless toil made into endurance.", Hp(0.15f)),
            Trophy(13, "gorgons_eye", "Gorgon's Eye", "It sees where to strike.", Crit(0.10f)),
            Trophy(14, "scyllas_fang", "Scylla's Fang", "Six heads, and this was the sharpest tooth.", Atk(0.20f)),
            new EquipmentDef { Id = "whirlpool_vial", Name = "Whirlpool Vial", Description = "The sea gives back a little after each victory.", PackId = 15, AfterBattleHeal = 0.10f },
            Trophy(16, "lock_of_calypso", "Lock of Calypso", "A nymph's gift. It keeps the body strong.", Hp(0.20f)),
            Trophy(17, "trident_prong", "Trident Prong", "Broken from the Earth-Shaker's own weapon.", Atk(0.25f)),
            Trophy(18, "owls_insight", "Owl's Insight", "Athena's wisdom, quick and precise.", Spd(1), Crit(0.10f)),
            Trophy(19, "suitors_bow", "Suitor's Bow", "None of them could string it.", Crit(0.15f)),
            Trophy(20, "great_bow", "Great Bow", "The bow of the king of Ithaca.", Atk(0.20f), Crit(0.10f)),

            // Shop boons (also Elite rewards).
            Boon("bronze_greaves", "Bronze Greaves", "Solid bronze for the shins.", 60, Def(0.10f)),
            Boon("sailors_knife", "Sailor's Knife", "Good for rope, better for fighting.", 60, Atk(0.10f)),
            Boon("oiled_oars", "Oiled Oars", "The ship cuts the water more smoothly.", 75, Spd(1)),
            new EquipmentDef { Id = "salt_charm", Name = "Salt Charm", Description = "Salt on the wind. The crew recovers a little after a win.", Price = 65, AfterBattleHeal = 0.05f },
            new EquipmentDef { Id = "lucky_coin", Name = "Lucky Coin", Description = "Someone always seems to find more coins.", Price = 55, GoldBonus = 0.20f },
            Boon("leather_cuirass", "Leather Cuirass", "Thick hide. It takes a beating.", 60, Hp(0.10f)),
            Boon("hunters_eye", "Hunter's Eye", "Shows the weak spot.", 55, Crit(0.08f)),
            Boon("healers_pouch", "Healer's Pouch", "Herbs and bandages, neatly packed.", 50, Heal(0.20f)),
        };

        public static readonly List<BlessingDef> Blessings = new List<BlessingDef>
        {
            new BlessingDef { Id = "apollo", God = "Apollo", Description = "The god of light mends a wounded hero.", Target = TargetType.SingleAlly, Price = 80, Effect = BlessingEffect.Heal, Power = 0.6f },
            new BlessingDef { Id = "athena", God = "Athena", Description = "Grey-eyed wisdom quickens the crew, and shows what lies ahead.", Target = TargetType.AllAllies, Price = 100, Effect = BlessingEffect.PartySpeed, Power = 3f },
            new BlessingDef { Id = "ares", God = "Ares", Description = "The war god fills one hero with fury.", Target = TargetType.SingleAlly, Price = 90, Effect = BlessingEffect.AtkUp, Power = 0.6f },
            new BlessingDef { Id = "hephaestus", God = "Hephaestus", Description = "The smith god hardens one hero like bronze.", Target = TargetType.SingleAlly, Price = 90, Effect = BlessingEffect.DefUp, Power = 0.6f },
            new BlessingDef { Id = "artemis", God = "Artemis", Description = "The huntress guides one hero's every strike.", Target = TargetType.SingleAlly, Price = 80, Effect = BlessingEffect.Focus, Power = 1f },
            new BlessingDef { Id = "demeter", God = "Demeter", Description = "The harvest goddess restores the whole party.", Target = TargetType.AllAllies, Price = 70, Effect = BlessingEffect.FoodAndRegen, Power = 0.25f },
            new BlessingDef { Id = "hermes", God = "Hermes", Description = "The messenger god lends one hero his speed.", Target = TargetType.SingleAlly, Price = 60, Effect = BlessingEffect.ActFirst, Power = 10f },
            new BlessingDef { Id = "zeus", God = "Zeus", Description = "The king of the gods strikes the enemy with lightning.", Target = TargetType.AllEnemies, Price = 150, Effect = BlessingEffect.Lightning, Power = 2.5f },
        };

        public static EquipmentDef GetEquipment(string id)
        {
            for (int i = 0; i < Equipment.Count; i++) if (Equipment[i].Id == id) return Equipment[i];
            return null;
        }

        public static EquipmentDef ForPack(int packId)
        {
            for (int i = 0; i < Equipment.Count; i++) if (Equipment[i].PackId == packId) return Equipment[i];
            return null;
        }

        public static BlessingDef GetBlessing(string id)
        {
            for (int i = 0; i < Blessings.Count; i++) if (Blessings[i].Id == id) return Blessings[i];
            return null;
        }

        // A random Shop boon the player does not own yet. Null if they own them all.
        public static EquipmentDef RandomBoon(Random rng, List<string> owned)
        {
            var pool = new List<EquipmentDef>();
            foreach (var e in Equipment) if (e.Price > 0 && !owned.Contains(e.Id)) pool.Add(e);
            return pool.Count == 0 ? null : pool[rng.Next(pool.Count)];
        }

        public static BlessingDef RandomBlessing(Random rng)
        {
            return Blessings[rng.Next(Blessings.Count)];
        }
    }
}
