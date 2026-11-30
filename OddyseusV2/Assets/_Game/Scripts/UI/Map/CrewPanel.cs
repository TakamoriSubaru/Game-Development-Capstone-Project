using System.Collections.Generic;
using Oddyseus.Core;
using Oddyseus.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Crew screen: hero list, the selected hero's stats and skills (equip 4 of 8), equipment and blessings.
    public class CrewPanel : Panel
    {
        [Header("Hero list")]
        [SerializeField] Transform heroListParent;
        [SerializeField] HeroCard heroCardPrefab;

        [Header("Selected hero")]
        [SerializeField] TMP_Text heroNameText;
        [SerializeField] TMP_Text heroInfoText;
        [SerializeField] TMP_Text loadoutText;
        [SerializeField] Transform skillListParent;
        [SerializeField] SkillRow skillRowPrefab;

        [Header("Inventory")]
        [SerializeField] TMP_Text equipmentText;
        [SerializeField] TMP_Text blessingText;
        [SerializeField] TMP_Text synergyText;

        [SerializeField] Button closeButton;

        Run run;
        int selected;
        System.Action onClosed;

        void Awake()
        {
            closeButton.onClick.AddListener(() => { UIUtil.Click(); Hide(); if (onClosed != null) onClosed(); });
        }

        public void Show(Run r, System.Action closed)
        {
            run = r;
            onClosed = closed;
            selected = Mathf.Clamp(selected, 0, run.Heroes.Count - 1);
            Rebuild();
            Open();
        }

        void Rebuild()
        {
            UIUtil.ClearChildren(heroListParent);
            for (int i = 0; i < run.Heroes.Count; i++)
            {
                var card = Instantiate(heroCardPrefab, heroListParent);
                int k = i;
                card.Bind(run, i, i == selected, run.Heroes[i].Alive, () => { selected = k; Rebuild(); });
            }

            var d = run.HeroData(selected);
            var h = run.Heroes[selected];
            UIUtil.SetText(heroNameText, d.Name + " - " + d.Title);
            UIUtil.SetText(heroInfoText,
                UnitData.RoleLabel(d.Role) + "\n" +
                "HP " + (h.Alive ? h.Hp + "/" + d.MaxHp : "Fallen") + "   ATK " + d.Atk + "   DEF " + d.Def + "   SPD " + d.SpeedLabel + "\n" +
                "Stamina " + h.Stamina + "/" + Balance.MaxStamina + "\n\n" + d.Bio);
            UIUtil.SetText(loadoutText, "Skills equipped: " + h.Loadout.Count + "/" + Balance.LoadoutSize + " (click to change)");

            UIUtil.ClearChildren(skillListParent);
            for (int s = 0; s < d.Skills.Count; s++)
            {
                var row = Instantiate(skillRowPrefab, skillListParent);
                int k = s;
                row.Bind(d.Skills[s], h.Loadout.Contains(s), () => { run.ToggleSkill(selected, k); Rebuild(); });
            }

            var eq = new List<string>();
            foreach (var id in run.Equipment)
            {
                var e = ItemCatalog.GetEquipment(id);
                if (e != null) eq.Add(e.Name + ": " + e.Description);
            }
            UIUtil.SetText(equipmentText, eq.Count == 0 ? "No equipment yet." : string.Join("\n", eq.ToArray()));

            var bl = new List<string>();
            foreach (var id in run.Blessings)
            {
                var b = ItemCatalog.GetBlessing(id);
                if (b != null) bl.Add(b.God + ": " + b.Description);
            }
            UIUtil.SetText(blessingText, bl.Count == 0 ? "No Blessings." : string.Join("\n", bl.ToArray()));

            var syn = new List<string>();
            foreach (var s in SynergyCatalog.All) syn.Add(s.Name + ": " + s.Description);
            UIUtil.SetText(synergyText, string.Join("\n", syn.ToArray()));
        }
    }
}
