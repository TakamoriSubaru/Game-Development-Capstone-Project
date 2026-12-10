using System;
using Oddyseus.Data;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // The character view inside the Lobby scene: the chosen hero stands here and talks when tapped.
    // Heroes = choose who stands here. Back = return to the room. Opened by LobbyScreen.
    public class CharacterRoom : Panel
    {
        [Header("Character")]
        [Tooltip("Big full-body image of the chosen hero")]
        [SerializeField] Image characterImage;
        [Tooltip("Invisible button on top of the character: tap to hear a line")]
        [SerializeField] Button characterButton;
        [SerializeField] TMP_Text characterNameText;
        [Tooltip("Speech bubble text")]
        [SerializeField] TMP_Text dialogueText;

        [Header("Buttons")]
        [SerializeField] Button heroesButton;
        [SerializeField] Button settingsButton;
        [SerializeField] Button backButton;
        [Tooltip("Optional: voyages completed, best floor, endings found")]
        [SerializeField] TMP_Text statsText;

        [Header("Panels")]
        [SerializeField] HeroArchivePanel heroArchivePanel;
        [SerializeField] SettingsPanel settingsPanel;

        readonly System.Random rng = new System.Random();
        Action onBack;
        bool wired;

        public void Show(Action back)
        {
            onBack = back;
            if (!wired)
            {
                wired = true;
                if (characterButton != null) characterButton.onClick.AddListener(Talk);
                if (heroesButton != null) heroesButton.onClick.AddListener(() => { UIUtil.Click(); heroArchivePanel.Show(ShowCharacter); });
                if (settingsButton != null) settingsButton.onClick.AddListener(() => { UIUtil.Click(); settingsPanel.Open(); });
                backButton.onClick.AddListener(() => { UIUtil.Click(); if (onBack != null) onBack(); });
            }
            if (heroArchivePanel != null) heroArchivePanel.Hide();
            if (statsText != null)
                statsText.text = "Voyages completed: " + SaveSystem.RunsWon +
                                 "\nBest floor: " + SaveSystem.BestFloor +
                                 "\nEndings found: " + SaveSystem.EndingsFound + "/" + EndingCatalog.Collectable.Count;
            ShowCharacter();
            Open();
        }

        void ShowCharacter()
        {
            var hero = HeroCatalog.Get(SaveSystem.LobbyHero) ?? HeroCatalog.All[0];
            UIUtil.SetSprite(characterImage, GameManager.Instance.Config.LobbyArt(hero.Id));
            UIUtil.SetText(characterNameText, hero.Name);
            UIUtil.SetText(dialogueText, LobbyLines.Random(hero.Id, rng));
        }

        void Talk()
        {
            var hero = HeroCatalog.Get(SaveSystem.LobbyHero) ?? HeroCatalog.All[0];
            UIUtil.SetText(dialogueText, LobbyLines.Random(hero.Id, rng));
        }
    }
}
