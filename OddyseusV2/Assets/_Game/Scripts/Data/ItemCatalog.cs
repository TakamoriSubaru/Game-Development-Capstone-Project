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
            Trophy(1, "cicone_spearhead", "Cicone Spearhead", "+10% ATK, +5% Crit.", Atk(0.10f), Crit(0.05f)),
            Trophy(2, "lotus_garland", "Lotus Garland", "+20% Healing.", Heal(0.20f)),
            Trophy(3, "club_splinter", "Club Splinter", "+20% ATK, -1 SPD.", Atk(0.20f), Spd(-1)),
            Trophy(4, "tritons_conch", "Triton's Conch", "+15% DEF.", Def(0.15f)),
            Trophy(5, "bag_of_winds", "Bag of Winds", "+1 SPD.", Spd(1)),
            Trophy(6, "boulder_sling", "Boulder Sling", "+15% ATK.", Atk(0.15f)),
            Trophy(7, "moly_herb", "Moly Herb", "+10% Max HP, +10% DEF.", Hp(0.10f), Def(0.10f)),
            Trophy(8, "wax_earplugs", "Wax Earplugs", "+15% DEF, +5% Max HP.", Def(0.15f), Hp(0.05f)),
            new EquipmentDef { Id = "cattle_bell", Name = "Cattle Bell", Description = "+25% Gold from battles.", PackId = 9, GoldBonus = 0.25f },
            Trophy(10, "rock_plate", "Rock Plate", "+25% DEF, -1 SPD.", Def(0.25f), Spd(-1)),
            Trophy(11, "ajax_shield_shard", "Ajax's Shield Shard", "+20% DEF.", Def(0.20f)),
            Trophy(12, "boulder_chip", "Boulder Chip", "+15% Max HP.", Hp(0.15f)),
            Trophy(13, "gorgons_eye", "Gorgon's Eye", "+10% Crit.", Crit(0.10f)),
            Trophy(14, "scyllas_fang", "Scylla's Fang", "+20% ATK.", Atk(0.20f)),
            new EquipmentDef { Id = "whirlpool_vial", Name = "Whirlpool Vial", Description = "Heal 10% HP after every won battle.", PackId = 15, AfterBattleHeal = 0.10f },
            Trophy(16, "lock_of_calypso", "Lock of Calypso", "+20% Max HP.", Hp(0.20f)),
            Trophy(17, "trident_prong", "Trident Prong", "+25% ATK.", Atk(0.25f)),
            Trophy(18, "owls_insight", "Owl's Insight", "+1 SPD, +10% Crit.", Spd(1), Crit(0.10f)),
            Trophy(19, "suitors_bow", "Suitor's Bow", "+15% Crit.", Crit(0.15f)),
            Trophy(20, "great_bow", "Great Bow", "+20% ATK, +10% Crit.", Atk(0.20f), Crit(0.10f)),

            // Shop boons (also Elite rewards).
            Boon("bronze_greaves", "Bronze Greaves", "+10% DEF.", 60, Def(0.10f)),
            Boon("sailors_knife", "Sailor's Knife", "+10% ATK.", 60, Atk(0.10f)),
            Boon("oiled_oars", "Oiled Oars", "+1 SPD.", 75, Spd(1)),
            new EquipmentDef { Id = "salt_charm", Name = "Salt Charm", Description = "Heal 5% HP after every won battle.", Price = 65, AfterBattleHeal = 0.05f },
            new EquipmentDef { Id = "lucky_coin", Name = "Lucky Coin", Description = "+20% Gold from battles.", Price = 55, GoldBonus = 0.20f },
            Boon("leather_cuirass", "Leather Cuirass", "+10% Max HP.", 60, Hp(0.10f)),
            Boon("hunters_eye", "Hunter's Eye", "+8% Crit.", 55, Crit(0.08f)),
            Boon("healers_pouch", "Healer's Pouch", "+20% Healing.", 50, Heal(0.20f)),
        };

        public static readonly List<BlessingDef> Blessings = new List<BlessingDef>
        {
            new BlessingDef { Id = "apollo", God = "Apollo", Description = "Heal one hero by 60% of max HP.", Target = TargetType.SingleAlly, Price = 80, Effect = BlessingEffect.Heal, Power = 0.6f },
            new BlessingDef { Id = "athena", God = "Athena", Description = "Whole party SPD +3 for 3 turns. Reveals every ? island on this map.", Target = TargetType.AllAllies, Price = 100, Effect = BlessingEffect.PartySpeed, Power = 3f },
            new BlessingDef { Id = "ares", God = "Ares", Description = "One hero ATK +60% for 3 turns.", Target = TargetType.SingleAlly, Price = 90, Effect = BlessingEffect.AtkUp, Power = 0.6f },
            new BlessingDef { Id = "hephaestus", God = "Hephaestus", Description = "One hero DEF +60% for 3 turns.", Target = TargetType.SingleAlly, Price = 90, Effect = BlessingEffect.DefUp, Power = 0.6f },
            new BlessingDef { Id = "artemis", God = "Artemis", Description = "One hero lands only critical hits for 3 turns.", Target = TargetType.SingleAlly, Price = 80, Effect = BlessingEffect.Focus, Power = 1f },
            new BlessingDef { Id = "demeter", God = "Demeter", Description = "Heal the whole party by 25% of max HP.", Target = TargetType.AllAllies, Price = 70, Effect = BlessingEffect.FoodAndRegen, Power = 0.25f },
            new BlessingDef { Id = "hermes", God = "Hermes", Description = "One hero acts first for 3 turns (SPD +10).", Target = TargetType.SingleAlly, Price = 60, Effect = BlessingEffect.ActFirst, Power = 10f },
            new BlessingDef { Id = "zeus", God = "Zeus", Description = "Lightning hits every enemy hard.", Target = TargetType.AllEnemies, Price = 150, Effect = BlessingEffect.Lightning, Power = 2.5f },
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
