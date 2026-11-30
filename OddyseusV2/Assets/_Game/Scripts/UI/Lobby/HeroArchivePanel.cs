using System;
using Oddyseus.Core;
using Oddyseus.Data;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Hero list in the Lobby (like Arknights' Operator screen): read about a hero and
    // choose who stands in the Lobby. Rows come from the ArchiveHeroButton prefab.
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
        [SerializeField] Button closeButton;

        string selectedId;
        Action onChanged;
        bool wired;

        public void Show(Action changed)
        {
            onChanged = changed;
            if (!wired)
            {
                wired = true;
                closeButton.onClick.AddListener(() => { UIUtil.Click(); Hide(); });
                if (setLobbyButton != null) setLobbyButton.onClick.AddListener(SetLobby);
            }
            selectedId = HeroCatalog.Get(SaveSystem.LobbyHero) != null ? SaveSystem.LobbyHero : HeroCatalog.All[0].Id;
            Rebuild();
            Open();
        }

        void Rebuild()
        {
            UIUtil.ClearChildren(listParent);
            foreach (var h in HeroCatalog.All)
            {
                var b = Instantiate(heroButtonPrefab, listParent);
                string id = h.Id;
                b.Bind(h, id == selectedId, () => { selectedId = id; Rebuild(); });
            }

            var d = HeroCatalog.Get(selectedId);
            UIUtil.SetSprite(artImage, GameManager.Instance.Config.LobbyArt(d.Id));
            UIUtil.SetText(nameText, d.Name + "\n<size=60%>" + d.Title + "</size>");
            UIUtil.SetText(infoText, UnitData.RoleLabel(d.Role) + "\n\n" + d.Bio);
            if (setLobbyButton != null) setLobbyButton.interactable = selectedId != SaveSystem.LobbyHero;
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
