using System;
using System.Collections.Generic;
using Oddyseus.Data;

namespace Oddyseus.Core
{
    // Everything that stays between runs: what the player has discovered (Armory, Maps),
    // achievements, unlocked heroes / skins / titles, Story chapters cleared, records.
    // Plain fields only, so Unity's JsonUtility can save it (SaveSystem does that).
    [Serializable]
    public class MetaProgress
    {
        // discovery (Armory + Maps). Undiscovered entries show as dark silhouettes.
        public List<string> SeenEnemies = new List<string>();   // enemy ids and boss ids (boss_1...)
        public List<string> SeenItems = new List<string>();     // equipment / relic ids
        public List<string> SeenBlessings = new List<string>(); // blessing ids
        public List<int> SeenPacks = new List<int>();
        public List<int> BeatenPacks = new List<int>();         // that Pack's boss was defeated

        // unlocks
        public List<int> ChaptersCleared = new List<int>();     // Story chapters (1..4)
        public List<string> Heroes = new List<string>();        // heroes unlocked beyond the starting ones
        public List<string> Skins = new List<string>();         // skin ids, e.g. "odysseus_beggar"
        public List<string> Titles = new List<string>();
        public List<string> Achievements = new List<string>();
        public List<string> Endings = new List<string>();
        public List<string> HeroSkins = new List<string>();     // "heroId=skinId" chosen skin per hero
        public string Title = "";                               // title shown in the Dungeon Hub

        // records
        public int RunsStarted;
        public int RunsWon;
        public int RunsLost;
        public int BestFloor;
        public int BattlesWon;

        // achievements finished since the player last looked (the Dungeon Hub shows them once)
        public List<string> NewAchievements = new List<string>();

        // counts battles of the run in progress only once, even though it is saved many times
        public int TrackedSeed;
        public int TrackedBattles;

        // ---------------------------------------------------------------- heroes

        public bool HasHero(string id)
        {
            return UnlockCatalog.StartHeroes.Contains(id) || Heroes.Contains(id);
        }

        // The heroes a new run starts with, in catalog order.
        public List<string> UnlockedHeroes()
        {
            var list = new List<string>();
            foreach (var h in HeroCatalog.All) if (HasHero(h.Id)) list.Add(h.Id);
            return list;
        }

        public void UnlockHero(string id)
        {
            if (!string.IsNullOrEmpty(id) && !HasHero(id)) Heroes.Add(id);
        }

        // ---------------------------------------------------------------- Story

        // Called by the Story mode when a chapter is cleared. Unlocks that chapter's heroes and its trinket.
        public void CompleteChapter(int chapter)
        {
            if (!ChaptersCleared.Contains(chapter)) ChaptersCleared.Add(chapter);
            foreach (var id in UnlockCatalog.HeroesForChapter(chapter)) UnlockHero(id);
            CheckAchievements();
        }

        public bool HasTrinket(int chapter) { return ChaptersCleared.Contains(chapter); }

        // ---------------------------------------------------------------- skins

        public string SkinOf(string heroId)
        {
            string key = heroId + "=";
            foreach (var s in HeroSkins) if (s.StartsWith(key)) return s.Substring(key.Length);
            return "";
        }

        // skinId "" = the normal look
        public void SetSkin(string heroId, string skinId)
        {
            string key = heroId + "=";
            HeroSkins.RemoveAll(s => s.StartsWith(key));
            if (!string.IsNullOrEmpty(skinId)) HeroSkins.Add(key + skinId);
        }

        // Skins this hero can wear (unlocked ones only). Skin ids start with the hero id: "odysseus_beggar".
        public List<string> SkinsFor(string heroId)
        {
            var list = new List<string>();
            foreach (var s in Skins) if (s.StartsWith(heroId + "_")) list.Add(s);
            return list;
        }

        // ---------------------------------------------------------------- runs

        public void RunStarted()
        {
            RunsStarted++;
            CheckAchievements();
        }

        // Copies what this run has seen into the permanent records. Safe to call after every save.
        public void Absorb(Run run)
        {
            if (run == null) return;
            foreach (var id in run.SeenEnemies) AddOnce(SeenEnemies, id);
            foreach (var id in run.Equipment) AddOnce(SeenItems, id);
            foreach (var id in run.Blessings) AddOnce(SeenBlessings, id);
            foreach (var id in run.SeenBlessings) AddOnce(SeenBlessings, id);
            if (run.PackId > 0 && !SeenPacks.Contains(run.PackId)) SeenPacks.Add(run.PackId);
            foreach (int p in run.ClearedPacks)
            {
                if (!SeenPacks.Contains(p)) SeenPacks.Add(p);
                if (!BeatenPacks.Contains(p)) BeatenPacks.Add(p);
            }
            if (run.Floor > BestFloor) BestFloor = run.Floor;

            if (TrackedSeed != run.Seed) { TrackedSeed = run.Seed; TrackedBattles = 0; }
            if (run.BattlesWon > TrackedBattles)
            {
                BattlesWon += run.BattlesWon - TrackedBattles;
                TrackedBattles = run.BattlesWon;
            }
            CheckAchievements();
        }

        // Called once when the run is over (won or lost).
        public void RunEnded(Run run)
        {
            if (run == null) return;
            Absorb(run);
            if (run.Status == RunStatus.Won)
            {
                RunsWon++;
                if (!string.IsNullOrEmpty(run.EndingId) && run.EndingId != "lost") AddOnce(Endings, run.EndingId);
            }
            else RunsLost++;
            TrackedSeed = 0;
            TrackedBattles = 0;
            CheckAchievements();
        }

        // ---------------------------------------------------------------- achievements

        public bool HasAchievement(string id) { return Achievements.Contains(id); }

        // Finishes every achievement whose goal is met and hands out its reward.
        public void CheckAchievements()
        {
            foreach (var a in AchievementCatalog.All)
            {
                if (Achievements.Contains(a.Id) || !a.Done(this)) continue;
                Achievements.Add(a.Id);
                NewAchievements.Add(a.Id);
                Give(a.Reward);
            }
        }

        public void Give(Reward r)
        {
            if (r == null) return;
            switch (r.Kind)
            {
                case RewardKind.Hero: UnlockHero(r.Id); break;
                case RewardKind.Skin: AddOnce(Skins, r.Id); break;
                case RewardKind.Title:
                    AddOnce(Titles, r.Id);
                    if (string.IsNullOrEmpty(Title)) Title = r.Id;
                    break;
            }
        }

        // ---------------------------------------------------------------- counts for the screens

        public int CountSeen(List<string> ids, List<string> seen)
        {
            int n = 0;
            foreach (var id in ids) if (seen.Contains(id)) n++;
            return n;
        }

        static void AddOnce(List<string> list, string id)
        {
            if (!string.IsNullOrEmpty(id) && !list.Contains(id)) list.Add(id);
        }
    }
}
