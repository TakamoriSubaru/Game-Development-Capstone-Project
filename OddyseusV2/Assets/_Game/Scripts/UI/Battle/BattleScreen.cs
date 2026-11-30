using System.Collections;
using System.Collections.Generic;
using Oddyseus.Core;
using Oddyseus.Data;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // The Battle scene controller.
    // 1) Prep: pick up to 4 heroes (Stamina matters).  2) Fight: turn-based, speed decides the order.
    // 3) Result pop-up, then back to the Map scene.
    public class BattleScreen : MonoBehaviour
    {
        [Header("Scene")]
        [SerializeField] Image background;
        [SerializeField] TMP_Text titleText;

        [Header("Prep panel (choose the party)")]
        [SerializeField] GameObject prepPanel;
        [SerializeField] Transform prepListParent;
        [SerializeField] HeroCard heroCardPrefab;
        [SerializeField] TMP_Text prepInfoText;
        [SerializeField] Button fightButton;

        [Header("Battle")]
        [Tooltip("4 slots, left side")]
        [SerializeField] UnitSlot[] heroSlots;
        [Tooltip("5 slots, right side")]
        [SerializeField] UnitSlot[] enemySlots;
        [Tooltip("4 buttons")]
        [SerializeField] SkillButton[] skillButtons;
        [SerializeField] Button blessingButton;
        [SerializeField] TMP_Text turnText;
        [SerializeField] TMP_Text turnOrderText;
        [SerializeField] TMP_Text logText;
        [SerializeField] int logLines = 6;

        [Header("Blessing list")]
        [SerializeField] GameObject blessingPanel;
        [SerializeField] Transform blessingListParent;
        [SerializeField] BlessingButton blessingButtonPrefab;
        [SerializeField] Button blessingCancelButton;

        [Header("Other")]
        [SerializeField] MessagePanel messagePanel;
        [Tooltip("Seconds between enemy actions")]
        [SerializeField] float enemyDelay = 0.8f;

        [Header("Number colors")]
        [SerializeField] Color damageColor = new Color(1f, 0.35f, 0.3f);
        [SerializeField] Color healColor = new Color(0.4f, 1f, 0.5f);
        [SerializeField] Color statusColor = new Color(1f, 0.85f, 0.4f);

        Run run;
        Encounter encounter;
        BattleSystem battle;
        readonly List<int> chosen = new List<int>();
        readonly List<string> log = new List<string>();

        bool waitingForPlayer;
        Skill pickedSkill;
        BlessingDef pickedBlessing;

        void Start()
        {
            var gm = GameManager.Instance;
            run = gm.EnsureRun();
            if (!run.PendingBattle)
            {
                // Nothing to fight (e.g. Play pressed in this scene by accident): go back to the map.
                gm.LoadScene(SceneNames.Map);
                return;
            }

            encounter = run.PlanEncounter();
            var node = run.CurrentMapNode;
            gm.Audio.PlayMusic(node.Type == NodeType.Boss ? gm.Config.bossMusic : gm.Config.battleMusic);
            UIUtil.SetSprite(background, gm.Config.Background(encounter.Env.ToString()));
            UIUtil.SetText(titleText, encounter.Title);

            fightButton.onClick.AddListener(StartFight);
            blessingButton.onClick.AddListener(OpenBlessings);
            if (blessingCancelButton != null) blessingCancelButton.onClick.AddListener(() => { UIUtil.Click(); blessingPanel.SetActive(false); });
            UIUtil.SetActive(blessingPanel, false);

            foreach (var s in heroSlots) s.Bind(null, null);
            for (int i = 0; i < enemySlots.Length; i++)
            {
                var u = i < encounter.Enemies.Count ? new Unit(encounter.Enemies[i], true, encounter.Enemies[i].MaxHp, encounter.Enemies[i].MaxHp) : null;
                enemySlots[i].Bind(u, null);   // preview of the enemies while choosing the party
            }
            ShowSkills(null);
            blessingButton.gameObject.SetActive(false);
            UIUtil.SetText(turnText, "");
            UIUtil.SetText(turnOrderText, "");
            UIUtil.SetText(logText, "");

            chosen.Clear();
            chosen.AddRange(run.DefaultParty());
            ShowPrep();
        }

        // ---------- prep ----------

        void ShowPrep()
        {
            prepPanel.SetActive(true);
            bool exhausted;
            var ok = run.FieldableHeroes(out exhausted);

            UIUtil.ClearChildren(prepListParent);
            for (int i = 0; i < run.Heroes.Count; i++)
            {
                if (!run.Heroes[i].Alive) continue;
                var card = Instantiate(heroCardPrefab, prepListParent);
                int k = i;
                bool usable = ok.Contains(i);
                card.Bind(run, i, chosen.Contains(i), usable, usable ? (System.Action)(() => TogglePrep(k)) : null);
            }

            string info = "Choose up to " + Balance.PartySize + " heroes (" + chosen.Count + " chosen).\n" +
                          "Fighting costs 1 Stamina. Heroes who stay on the ship recover 1.\n" +
                          "Food: " + run.Food + (run.Food <= 0 ? "  (none left: the party will fight hungry)" : "  (1 will be eaten)");
            if (exhausted) info += "\nEveryone is out of Stamina: the party fights exhausted.";
            var synergies = SynergyCatalog.Resolve(ChosenIds());
            if (synergies.Count > 0)
            {
                var names = new List<string>();
                foreach (var s in synergies) names.Add(s.Name);
                info += "\nSynergy: " + string.Join(", ", names.ToArray());
            }
            UIUtil.SetText(prepInfoText, info);
            fightButton.interactable = chosen.Count > 0;
        }

        List<string> ChosenIds()
        {
            var ids = new List<string>();
            foreach (int i in chosen) ids.Add(run.Heroes[i].Id);
            return ids;
        }

        void TogglePrep(int heroIndex)
        {
            if (chosen.Contains(heroIndex)) chosen.Remove(heroIndex);
            else if (chosen.Count < Balance.PartySize) chosen.Add(heroIndex);
            ShowPrep();
        }

        void StartFight()
        {
            UIUtil.Click();
            if (chosen.Count == 0) return;
            prepPanel.SetActive(false);

            List<string> notes;
            battle = run.StartBattle(chosen, encounter, out notes);
            battle.OnLog += AddLog;
            foreach (var n in notes) AddLog(n);

            for (int i = 0; i < heroSlots.Length; i++)
                heroSlots[i].Bind(i < battle.Allies.Count ? battle.Allies[i] : null, OnSlotClicked);
            for (int i = 0; i < enemySlots.Length; i++)
                enemySlots[i].Bind(i < battle.Enemies.Count ? battle.Enemies[i] : null, OnSlotClicked);

            battle.Begin();
            StartCoroutine(BattleLoop());
        }

        // ---------- battle loop ----------

        IEnumerator BattleLoop()
        {
            while (battle.Outcome == BattleOutcome.Ongoing)
            {
                Unit actor = battle.NextActor();
                ShowEvents(battle.TurnStartEvents);
                RefreshAll();
                if (actor == null) break;

                HighlightTurn(actor);
                if (actor.IsEnemy)
                {
                    UIUtil.SetText(turnText, actor.Name + " is acting...");
                    yield return new WaitForSeconds(enemyDelay);
                    ShowEvents(battle.PerformEnemyTurn());
                    RefreshAll();
                    yield return new WaitForSeconds(enemyDelay * 0.6f);
                }
                else
                {
                    waitingForPlayer = true;
                    pickedSkill = null;
                    pickedBlessing = null;
                    UIUtil.SetText(turnText, actor.Name + "'s turn: choose a skill.");
                    ShowSkills(actor);
                    while (waitingForPlayer) yield return null;
                    ShowSkills(null);
                    RefreshAll();
                    yield return new WaitForSeconds(0.35f);
                }
            }
            HighlightTurn(null);
            ClearTargets();
            ShowSkills(null);
            Finish();
        }

        void ShowSkills(Unit actor)
        {
            List<Skill> skills = actor != null ? actor.Data.Skills : null;
            for (int i = 0; i < skillButtons.Length; i++)
            {
                Skill s = skills != null && i < skills.Count ? skills[i] : null;
                skillButtons[i].Bind(s, s != null ? (System.Action)(() => PickSkill(s)) : null);
            }
            bool canBless = actor != null && AvailableBlessings().Count > 0;
            blessingButton.gameObject.SetActive(actor != null);
            blessingButton.interactable = canBless;
            UIUtil.SetText(turnOrderText, actor != null ? TurnOrderLine() : "");
        }

        string TurnOrderLine()
        {
            var names = new List<string>();
            foreach (var u in battle.TurnOrder) names.Add(u.IsEnemy ? "<color=#ff8a80>" + u.Name + "</color>" : u.Name);
            return "Round " + battle.Round + ": " + string.Join(" > ", names.ToArray());
        }

        void PickSkill(Skill s)
        {
            if (!waitingForPlayer) return;
            pickedBlessing = null;
            UIUtil.SetActive(blessingPanel, false);

            if (!s.NeedsTargetPick)
            {
                Act(battle.UseSkill(s, null));
                return;
            }
            // Clicking the same skill again cancels the target choice.
            if (pickedSkill == s) { pickedSkill = null; ClearTargets(); MarkSkill(null); UIUtil.SetText(turnText, battle.Current.Name + "'s turn: choose a skill."); return; }

            pickedSkill = s;
            MarkSkill(s);
            var valid = battle.ValidTargets(s, battle.Current);
            SetTargets(valid);
            UIUtil.SetText(turnText, s.Name + ": choose a target (click the skill again to cancel).");
        }

        void MarkSkill(Skill s)
        {
            var skills = battle.Current != null ? battle.Current.Data.Skills : null;
            for (int i = 0; i < skillButtons.Length; i++)
                skillButtons[i].SetSelected(s != null && skills != null && i < skills.Count && skills[i] == s);
        }

        void OnSlotClicked(UnitSlot slot)
        {
            if (!waitingForPlayer || slot.Unit == null) return;
            UIUtil.Click();
            if (pickedBlessing != null)
            {
                var b = pickedBlessing;
                pickedBlessing = null;
                Act(battle.UseBlessing(b, slot.Unit));
                return;
            }
            if (pickedSkill != null)
            {
                var s = pickedSkill;
                pickedSkill = null;
                Act(battle.UseSkill(s, slot.Unit));
            }
        }

        void Act(List<BattleEvent> events)
        {
            ClearTargets();
            MarkSkill(null);
            ShowEvents(events);
            waitingForPlayer = false;
        }

        // ---------- blessings ----------

        List<BlessingDef> AvailableBlessings()
        {
            var list = new List<BlessingDef>();
            foreach (var id in run.Blessings)
            {
                var b = ItemCatalog.GetBlessing(id);
                // Each owned copy can be used once.
                int owned = 0, used = 0;
                foreach (var x in run.Blessings) if (x == id) owned++;
                foreach (var x in battle.UsedBlessings) if (x == id) used++;
                if (b != null && used < owned && !list.Contains(b)) list.Add(b);
            }
            return list;
        }

        void OpenBlessings()
        {
            UIUtil.Click();
            if (!waitingForPlayer) return;
            UIUtil.ClearChildren(blessingListParent);
            foreach (var b in AvailableBlessings())
            {
                var btn = Instantiate(blessingButtonPrefab, blessingListParent);
                var def = b;
                btn.Bind(def, () => PickBlessing(def));
            }
            blessingPanel.SetActive(true);
            blessingPanel.transform.SetAsLastSibling();
        }

        void PickBlessing(BlessingDef b)
        {
            blessingPanel.SetActive(false);
            pickedSkill = null;
            MarkSkill(null);
            if (!battle.BlessingNeedsTarget(b))
            {
                Act(battle.UseBlessing(b, null));
                return;
            }
            pickedBlessing = b;
            var heroes = new List<Unit>();
            foreach (var u in battle.Allies) if (u.Alive) heroes.Add(u);
            SetTargets(heroes);
            UIUtil.SetText(turnText, "Blessing of " + b.God + ": choose a hero.");
        }

        // ---------- display ----------

        void SetTargets(List<Unit> valid)
        {
            foreach (var s in heroSlots) s.SetTargetable(s.Unit != null && valid.Contains(s.Unit));
            foreach (var s in enemySlots) s.SetTargetable(s.Unit != null && valid.Contains(s.Unit));
        }

        void ClearTargets()
        {
            foreach (var s in heroSlots) s.SetTargetable(false);
            foreach (var s in enemySlots) s.SetTargetable(false);
        }

        void HighlightTurn(Unit actor)
        {
            foreach (var s in heroSlots) s.SetTurn(actor != null && s.Unit == actor);
            foreach (var s in enemySlots) s.SetTurn(actor != null && s.Unit == actor);
        }

        void RefreshAll()
        {
            foreach (var s in heroSlots) s.Refresh();
            foreach (var s in enemySlots) s.Refresh();
            if (battle != null && battle.Outcome == BattleOutcome.Ongoing) UIUtil.SetText(turnOrderText, TurnOrderLine());
        }

        UnitSlot SlotOf(Unit u)
        {
            foreach (var s in heroSlots) if (s.Unit == u) return s;
            foreach (var s in enemySlots) if (s.Unit == u) return s;
            return null;
        }

        void ShowEvents(List<BattleEvent> events)
        {
            if (events == null || events.Count == 0) return;
            var cfg = GameManager.Instance.Config;
            bool hit = false, heal = false, status = false;
            foreach (var e in events)
            {
                var slot = SlotOf(e.Target);
                if (slot == null) continue;
                switch (e.Kind)
                {
                    case BattleEventKind.Damage:
                    case BattleEventKind.Bleed:
                        slot.Popup("-" + e.Amount + (e.Crit ? "!" : ""), damageColor);
                        hit = true;
                        break;
                    case BattleEventKind.Heal:
                        slot.Popup("+" + e.Amount, healColor);
                        heal = true;
                        break;
                    default:
                        slot.Popup(e.Text, statusColor);
                        status = true;
                        break;
                }
                slot.Refresh();
            }
            var audio = GameManager.Instance.Audio;
            if (hit) audio.PlaySfx(cfg.hitSfx);
            else if (heal) audio.PlaySfx(cfg.healSfx);
            else if (status) audio.PlaySfx(cfg.statusSfx);
        }

        void AddLog(string line)
        {
            log.Add(line);
            while (log.Count > logLines) log.RemoveAt(0);
            UIUtil.SetText(logText, string.Join("\n", log.ToArray()));
        }

        // ---------- end ----------

        void Finish()
        {
            var gm = GameManager.Instance;
            var report = run.FinishBattle(battle, encounter);
            gm.Save();
            gm.Audio.PlaySfx(report.Victory ? gm.Config.victorySfx : gm.Config.defeatSfx);

            string title = report.Victory ? "Victory" : "Defeat";
            if (report.CanRetry)
            {
                messagePanel.Show(title, report.Text + "\n\nThe Boss still blocks the way. Choose a new party and try again.",
                    new[] { "Try again" }, new System.Action[] { () => gm.LoadScene(SceneNames.Battle) });
                return;
            }
            messagePanel.Show(title, report.Text, () => gm.LoadScene(SceneNames.Map));
        }
    }
}
