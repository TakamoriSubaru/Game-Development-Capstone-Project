using System;
using System.Collections.Generic;
using UnityEngine;

namespace Oddyseus.Game
{
    // ONE asset that holds all art and audio the code needs.
    // Create it with: Project window > right click > Create > Oddyseus > Game Config,
    // name it exactly "GameConfig" and put it in a folder named "Resources".
    // Only what you drag in here goes into the build, so the Web build stays small.
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Oddyseus/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Serializable]
        public class SpriteEntry
        {
            [Tooltip("Id from the code, e.g. odysseus, sea_raider, boss_3, Battle, OpenSea, apollo")]
            public string id;
            public Sprite sprite;
        }

        [Header("Fallbacks (used when an id has no sprite yet)")]
        public Sprite defaultPortrait;
        public Sprite defaultIcon;
        public Sprite defaultBackground;

        [Header("Portraits: hero ids (odysseus, polites...), enemy ids (sea_raider...), boss_1..boss_20")]
        public List<SpriteEntry> portraits = new List<SpriteEntry>();

        [Header("Lobby art: big full-body hero images by hero id (falls back to the portrait)")]
        public List<SpriteEntry> lobbyArt = new List<SpriteEntry>();

        [Header("Map node icons: Battle, Elite, Event, Resource, RestStop, Boss, GodRealm, Unknown")]
        public List<SpriteEntry> nodeIcons = new List<SpriteEntry>();

        [Header("Battle backgrounds: OpenSea, CoastalRaid, Cave, Underworld, OpenWilds, GodRealm")]
        public List<SpriteEntry> backgrounds = new List<SpriteEntry>();

        [Header("Pack art: 1..20")]
        public List<SpriteEntry> packArt = new List<SpriteEntry>();

        [Header("Item icons: equipment ids and blessing ids (apollo, zeus...)")]
        public List<SpriteEntry> itemIcons = new List<SpriteEntry>();

        [Header("Trinkets in the Lobby: 1..4 (Story chapter). Optional, the trinket objects can hold their own sprite")]
        public List<SpriteEntry> trinkets = new List<SpriteEntry>();

        [Header("Transition: petal / laurel leaf sprites (empty = simple petals drawn by code)")]
        public List<Sprite> transitionPetals = new List<Sprite>();
        public AudioClip transitionSfx;

        [Header("Music")]
        public AudioClip titleMusic;
        public AudioClip lobbyMusic;
        public AudioClip dungeonHubMusic;
        public AudioClip mapMusic;
        public AudioClip battleMusic;
        public AudioClip bossMusic;

        [Header("Sound effects")]
        public AudioClip clickSfx;
        public AudioClip hitSfx;
        public AudioClip healSfx;
        public AudioClip statusSfx;
        public AudioClip victorySfx;
        public AudioClip defeatSfx;

        // Skins: a skin is just another id in the same list, e.g. "odysseus_beggar".
        // If the hero wears a skin that has art, that art is used.
        public Sprite Portrait(string id) { return Find(portraits, Skinned(portraits, id), defaultPortrait); }
        public Sprite LobbyArt(string id) { return Find(lobbyArt, Skinned(lobbyArt, id), Portrait(id)); }
        public Sprite Trinket(int chapter) { return Find(trinkets, chapter.ToString(), null); }

        static string Skinned(List<SpriteEntry> list, string id)
        {
            string skin = SaveSystem.Meta.SkinOf(id);
            return skin.Length > 0 && Find(list, skin, null) != null ? skin : id;
        }
        public Sprite NodeIcon(string id) { return Find(nodeIcons, id, defaultIcon); }
        public Sprite Background(string id) { return Find(backgrounds, id, defaultBackground); }
        public Sprite PackArt(int packId) { return Find(packArt, packId.ToString(), defaultIcon); }
        public Sprite ItemIcon(string id) { return Find(itemIcons, id, defaultIcon); }

        static Sprite Find(List<SpriteEntry> list, string id, Sprite fallback)
        {
            if (list != null)
                for (int i = 0; i < list.Count; i++)
                    if (list[i] != null && list[i].sprite != null && list[i].id == id) return list[i].sprite;
            return fallback;
        }

        static GameConfig cached;

        public static GameConfig Instance
        {
            get
            {
                if (cached != null) return cached;
                cached = Resources.Load<GameConfig>("GameConfig");
                if (cached == null)
                {
                    Debug.LogWarning("Oddyseus: no Resources/GameConfig asset found. Using empty art and audio.");
                    cached = CreateInstance<GameConfig>();
                }
                return cached;
            }
        }
    }
}
