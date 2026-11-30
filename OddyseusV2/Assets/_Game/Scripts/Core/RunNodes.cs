using System;
using System.Collections.Generic;
using Oddyseus.Data;

namespace Oddyseus.Core
{
    public enum ShopKind { Food, Equipment, Blessing }

    public class ShopItem
    {
        public int Slot;
        public ShopKind Kind;
        public string Name;
        public string Description;
        public int Price;
        public int FoodAmount;
        public string RefId;          // equipment or blessing id
        public bool Sold;
    }

    // Event, Resource, Rest Stop and Shop rules.
    public partial class Run
    {
        // ---------- Event and Resource ----------

        // The event on the current node (Event or Resource). Same event every time for the same node.
        public EventDef CurrentEvent()
        {
            var n = CurrentMapNode;
            if (n == null) return null;
            var rng = Rng(5000 + n.Id);
            if (n.Type == NodeType.Resource) return EventCatalog.Resource(rng);
            if (n.Type == NodeType.Event) return EventCatalog.Random(rng, Floor);
            return null;
        }

        // Pick a choice. Returns the result text. The node is finished afterwards.
        public string ChooseEvent(int choiceIndex)
        {
            var ev = CurrentEvent();
            if (ev == null || NodeResolved || choiceIndex < 0 || choiceIndex >= ev.Choices.Count) return "";
            var choice = ev.Choices[choiceIndex];

            var rng = Rng(6000 + CurrentNode * 10 + choiceIndex);
            int total = 0;
            foreach (var o in choice.Outcomes) total += Math.Max(0, o.Weight);
            int r = rng.Next(Math.Max(1, total));
            EventOutcome pick = choice.Outcomes[choice.Outcomes.Count - 1];
            foreach (var o in choice.Outcomes)
            {
                r -= Math.Max(0, o.Weight);
                if (r < 0) { pick = o; break; }
            }

            string text = ApplyOutcome(pick, rng);
            NodeResolved = true;
            if (CheckLoss()) return text + "\n\n" + Notice;
            Advance();
            return text;
        }

        // Applies one outcome and returns its text plus a summary of what changed.
        public string ApplyOutcome(EventOutcome o, Random rng)
        {
            var lines = new List<string>();
            if (!string.IsNullOrEmpty(o.Text)) lines.Add(o.Text);
            var changes = new List<string>();

            if (o.Food != 0)
            {
                int before = Food;
                Food = Math.Max(0, Math.Min(Balance.FoodCap, Food + o.Food));
                changes.Add("Food " + Signed(Food - before));
            }
            if (o.Gold != 0)
            {
                int before = Gold;
                Gold = Math.Max(0, Gold + o.Gold);
                changes.Add("Gold " + Signed(Gold - before));
            }
            if (o.Men != 0)
            {
                int before = Men;
                Men = Math.Max(0, Men + o.Men);
                changes.Add("Men " + Signed(Men - before));
            }
            if (o.HpPercent != 0f)
            {
                for (int i = 0; i < Heroes.Count; i++)
                {
                    var h = Heroes[i];
                    if (!h.Alive) continue;
                    int max = HeroMaxHp(i);
                    int delta = (int)Math.Ceiling(max * Math.Abs(o.HpPercent));
                    h.Hp = o.HpPercent > 0 ? Math.Min(max, h.Hp + delta) : Math.Max(1, h.Hp - delta);
                }
                changes.Add("HP " + (o.HpPercent > 0 ? "+" : "-") + Math.Round(Math.Abs(o.HpPercent) * 100f) + "% for everyone");
            }
            if (o.Stamina != 0)
            {
                foreach (var h in Heroes)
                    if (h.Alive) h.Stamina = Math.Max(0, Math.Min(Balance.MaxStamina, h.Stamina + o.Stamina));
                changes.Add("Stamina " + Signed(o.Stamina) + " for everyone");
            }
            if (o.ReviveOne)
            {
                var dead = new List<int>();
                for (int i = 0; i < Heroes.Count; i++) if (!Heroes[i].Alive) dead.Add(i);
                if (dead.Count > 0)
                {
                    int i = dead[rng.Next(dead.Count)];
                    Heroes[i].Alive = true;
                    Heroes[i].Hp = Math.Max(1, (int)Math.Ceiling(HeroMaxHp(i) * 0.3f));
                    Heroes[i].Stamina = 1;
                    changes.Add(HeroData(i).Name + " returns to the crew!");
                }
                else changes.Add("No one needed to be brought back.");
            }
            if (!string.IsNullOrEmpty(o.EquipmentId))
            {
                var eq = o.EquipmentId == "random" ? ItemCatalog.RandomBoon(rng, Equipment) : ItemCatalog.GetEquipment(o.EquipmentId);
                if (eq != null && !Equipment.Contains(eq.Id)) { Equipment.Add(eq.Id); changes.Add("Equipment: " + eq.Name); }
            }
            if (!string.IsNullOrEmpty(o.BlessingId))
            {
                var bl = o.BlessingId == "random" ? ItemCatalog.RandomBlessing(rng) : ItemCatalog.GetBlessing(o.BlessingId);
                if (bl != null) changes.Add(GiveBlessing(bl.Id) ? "Blessing of " + bl.God : "No room for another Blessing");
            }
            if (o.TimeAtSea != 0) TimeAtSea += o.TimeAtSea;

            if (changes.Count > 0) lines.Add(string.Join("\n", changes.ToArray()));
            return string.Join("\n\n", lines.ToArray());
        }

        static string Signed(int v) { return v >= 0 ? "+" + v : v.ToString(); }

        // ---------- Rest Stop ----------
        // GDD 3: at a Rest Stop the player picks Rest OR Shop, not both.

        public string Rest()
        {
            var n = CurrentMapNode;
            if (n == null || n.Type != NodeType.RestStop || NodeResolved) return "";
            for (int i = 0; i < Heroes.Count; i++)
            {
                var h = Heroes[i];
                if (!h.Alive) continue;
                int max = HeroMaxHp(i);
                h.Hp = Math.Min(max, h.Hp + (int)Math.Ceiling(max * Balance.RestHeal));
                h.Stamina = Math.Min(Balance.MaxStamina, h.Stamina + Balance.RestStamina);
            }
            NodeResolved = true;
            Advance();
            return "The crew rests by the fire.\nHP +" + Math.Round(Balance.RestHeal * 100f) + "% and Stamina +" + Balance.RestStamina + " for every living hero.";
        }

        public List<ShopItem> ShopStock()
        {
            var items = new List<ShopItem>();
            var n = CurrentMapNode;
            if (n == null) return items;
            var rng = Rng(7000 + n.Id);

            items.Add(new ShopItem { Kind = ShopKind.Food, Name = "Food x1", Description = "Feeds the crew for one battle.", FoodAmount = 1, Price = Balance.FoodPrice });
            items.Add(new ShopItem { Kind = ShopKind.Food, Name = "Food x3", Description = "A full cask of supplies.", FoodAmount = 3, Price = Balance.FoodPrice * 3 - 5 });

            var owned = new List<string>(Equipment);
            for (int i = 0; i < Balance.ShopEquipmentCount; i++)
            {
                var eq = ItemCatalog.RandomBoon(rng, owned);
                if (eq == null) break;
                owned.Add(eq.Id);
                items.Add(new ShopItem { Kind = ShopKind.Equipment, Name = eq.Name, Description = eq.Description, Price = eq.Price, RefId = eq.Id });
            }

            var gods = new List<BlessingDef>(ItemCatalog.Blessings);
            for (int i = 0; i < Balance.ShopBlessingCount && gods.Count > 0; i++)
            {
                int k = rng.Next(gods.Count);
                var g = gods[k];
                gods.RemoveAt(k);
                items.Add(new ShopItem { Kind = ShopKind.Blessing, Name = "Blessing of " + g.God, Description = g.Description, Price = g.Price, RefId = g.Id });
            }

            for (int i = 0; i < items.Count; i++)
            {
                items[i].Slot = i;
                items[i].Sold = SoldShopSlots.Contains(i);
            }
            return items;
        }

        public bool Buy(int slot, out string message)
        {
            var stock = ShopStock();
            if (slot < 0 || slot >= stock.Count) { message = "Nothing to buy."; return false; }
            var it = stock[slot];
            if (it.Sold) { message = "Already sold."; return false; }
            if (Gold < it.Price) { message = "Not enough Gold (" + it.Price + " needed)."; return false; }

            switch (it.Kind)
            {
                case ShopKind.Food:
                    if (Food >= Balance.FoodCap) { message = "Food is already full (" + Balance.FoodCap + ")."; return false; }
                    Food = Math.Min(Balance.FoodCap, Food + it.FoodAmount);
                    break;
                case ShopKind.Equipment:
                    Equipment.Add(it.RefId);
                    break;
                case ShopKind.Blessing:
                    if (!GiveBlessing(it.RefId)) { message = "You can carry at most " + Balance.MaxBlessings + " Blessings."; return false; }
                    break;
            }
            Gold -= it.Price;
            SoldShopSlots.Add(slot);
            message = "Bought " + it.Name + ".";
            return true;
        }

        // Leaving the Shop finishes the Rest Stop (no Rest afterwards).
        public void LeaveShop()
        {
            var n = CurrentMapNode;
            if (n == null || n.Type != NodeType.RestStop || NodeResolved) return;
            NodeResolved = true;
            Advance();
        }
    }
}
