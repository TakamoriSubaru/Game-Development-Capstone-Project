using System;
using Oddyseus.Core;
using Oddyseus.Data;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // The Almanac (Lobby): every hero, met or not. Read about a hero, pick a skin,
    // and choose who stands in the Lobby. Heroes not met yet are dark silhouettes with a hint.
    // Rows come from the ArchiveHeroButton prefab.
    public class HeroArchivePanel : Panel
    {
        [SerializeField] Transform listParent;
        [SerializeField] ArchiveHeroButton heroButtonPrefab;

        [Header("Selected hero")]
        [SerializeField] Image artImage;
        [SerializeField] TMP_Text nameText;
        [SerializeField] TMP_Text infoText;
        [Tooltip("Makes the selected hero the Lobby character")]
        [SerializeField] Button setLobbyButton;
        [Tooltip("Optional: switches between the hero's unlocked skins")]
        [SerializeField] Button skinButton;
        [SerializeField] Button closeButton;

        string selectedId;
        Action onChanged;
        bool wired;

        MetaProgress Meta { get { return SaveSystem.Meta; } }

        public void Show(Action changed)
        {
            onChanged = changed;
            if (!wired)
            {
                wired = true;
                closeButton.onClick.AddListener(() => { UIUtil.Click(); Hide(); });
                if (setLobbyButton != null) setLobbyButton.onClick.AddListener(SetLobby);
                if (skinButton != null) skinButton.onClick.AddListener(NextSkin);
            }
            selectedId = SaveSystem.LobbyHero;
            Rebuild();
            Open();
        }

        void Rebuild()
        {
            UIUtil.ClearChildren(listParent);
            foreach (var h in HeroCatalog.All)
            {
                // the secret hero is not listed at all until he is met
                if (h.Id == UnlockCatalog.SecretHero && !Meta.HasHero(h.Id)) continue;
                var b = Instantiate(heroButtonPrefab, listParent);
                string id = h.Id;
                b.Bind(h, id == selectedId, !Meta.HasHero(id), () => { selectedId = id; Rebuild(); });
            }

            var d = HeroCatalog.Get(selectedId);
            bool locked = !Meta.HasHero(d.Id);
            UIUtil.SetSprite(artImage, GameManager.Instance.Config.LobbyArt(d.Id));
            if (artImage != null) artImage.color = locked ? Color.black : Color.white;

            if (locked)
            {
                UIUtil.SetText(nameText, "???");
                UIUtil.SetText(infoText, "Not yet met.\n\n" + UnlockHint(d.Id));
            }
            else
            {
                UIUtil.SetText(nameText, d.Name + "\n<size=60%>" + d.Title + "</size>");
                UIUtil.SetText(infoText, UnitData.RoleLabel(d.Role) + "\n\n" + d.Bio);
            }

            if (setLobbyButton != null) setLobbyButton.interactable = !locked && selectedId != SaveSystem.LobbyHero;
            if (skinButton != null)
            {
                bool hasSkins = !locked && Meta.SkinsFor(d.Id).Count > 0;
                skinButton.gameObject.SetActive(hasSkins);
                if (hasSkins) UIUtil.SetButtonText(skinButton, "Skin: " + SkinLabel(Meta.SkinOf(d.Id)));
            }
        }

        // How a hero joins: a Story chapter and/or a Dungeon achievement.
        static string UnlockHint(string heroId)
        {
            string hint = "";
            for (int c = 1; c <= 4; c++)
                if (Array.IndexOf(UnlockCatalog.HeroesForChapter(c), heroId) >= 0) hint = "Joins in Story chapter " + c + ".";
            foreach (var a in AchievementCatalog.All)
                if (a.Reward != null && a.Reward.Kind == RewardKind.Hero && a.Reward.Id == heroId)
                    hint += (hint.Length > 0 ? "\nOr in the Dungeon: " : "Dungeon: ") + (a.Hidden ? "???" : a.Goal);
            return hint;
        }

        static string SkinLabel(string skinId)
        {
            if (string.IsNullOrEmpty(skinId)) return "Default";
            foreach (var a in AchievementCatalog.All)
                if (a.Reward != null && a.Reward.Id == skinId)
                {
                    string l = a.Reward.Label;
                    int comma = l.IndexOf(", ");
                    return comma >= 0 ? l.Substring(comma + 2) : l;
                }
            return skinId;
        }

        void NextSkin()
        {
            UIUtil.Click();
            var skins = Meta.SkinsFor(selectedId);
            skins.Insert(0, "");
            int i = skins.IndexOf(Meta.SkinOf(selectedId));
            Meta.SetSkin(selectedId, skins[(i + 1) % skins.Count]);
            SaveSystem.SaveMeta();
            Rebuild();
            if (onChanged != null) onChanged();
        }

        void SetLobby()
        {
            UIUtil.Click();
            SaveSystem.LobbyHero = selectedId;
            Rebuild();
            if (onChanged != null) onChanged();
        }
    }
}
