#if UNITY_EDITOR
using System;
using System.IO;
using Oddyseus.Game;
using Oddyseus.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Oddyseus.EditorTools
{
    // Menu: Oddyseus > Build Dungeon Scenes (Map + Battle)
    // Builds Map, Battle and every prefab with plain placeholder boxes, wires every script slot,
    // and fills the Scene List. Title and Lobby stay yours. After that you only change how things LOOK:
    // swap sprites, colors, fonts, sizes and positions. Do not rename objects that scripts point to;
    // moving and restyling them is always safe.
    // Running it again OVERWRITES Map, Battle and the prefabs in _Game/Prefabs (it asks first).
    public static class OddyseusSetup
    {
        const string Root = "Assets/_Game";
        const string ScenesDir = Root + "/Scenes";
        const string PrefabsDir = Root + "/Prefabs";

        // Placeholder colors (change freely later)
        static readonly Color Bg = new Color(0.09f, 0.10f, 0.12f);
        static readonly Color PanelCol = new Color(0.15f, 0.16f, 0.19f, 0.98f);
        static readonly Color Dim = new Color(0f, 0f, 0f, 0.65f);
        static readonly Color ButtonCol = new Color(0.85f, 0.84f, 0.80f);
        static readonly Color TextCol = new Color(0.93f, 0.92f, 0.88f);
        static readonly Color DarkText = new Color(0.10f, 0.10f, 0.12f);
        static readonly Color Accent = new Color(1f, 0.78f, 0.30f);
        static readonly Color Danger = new Color(0.90f, 0.25f, 0.20f);

        static Sprite uiSprite, knob, background;

        // Main tool: the Dungeon mode (Map + Battle) and every prefab. Title and Lobby are NOT touched:
        // you design those screens yourself.
        [MenuItem("Oddyseus/Build Dungeon Scenes (Map + Battle)")]
        public static void BuildDungeon()
        {
            if (!EditorUtility.DisplayDialog("Oddyseus setup",
                "This builds the scenes Map and Battle and the prefabs in _Game/Prefabs.\n" +
                "Title and Lobby are NOT touched.\n\nExisting Map, Battle and prefabs are OVERWRITTEN. Continue?", "Build", "Cancel")) return;
            if (!Prepare()) return;
            var p = BuildPrefabs();
            BuildMap(p);
            BuildBattle(p);
            Finish("Map");
        }

        // Optional example of the Title and Lobby screens, only to look at how the scripts are connected.
        [MenuItem("Oddyseus/Extra/Build Example Title + Lobby (overwrites them!)")]
        public static void BuildFrontExample()
        {
            if (!EditorUtility.DisplayDialog("Oddyseus setup",
                "This OVERWRITES your Title and Lobby scenes with a plain example. Continue?", "Overwrite", "Cancel")) return;
            if (!Prepare()) return;
            var p = BuildPrefabs();
            BuildTitle();
            BuildLobby(p);
            Finish("Title");
        }

        static bool Prepare()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
            uiSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
            Directory.CreateDirectory(ScenesDir);
            Directory.CreateDirectory(PrefabsDir);
            AssetDatabase.Refresh();
            SetupGameConfig();
            // prefabs are built inside an empty temporary scene
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            return true;
        }

        // Scene List = whichever of these scenes exist, in this order.
        static void Finish(string openScene)
        {
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>();
            foreach (var n in new[] { "Title", "Lobby", "Map", "Battle", "Story" })
            {
                string path = ScenesDir + "/" + n + ".unity";
                if (File.Exists(path)) list.Add(new EditorBuildSettingsScene(path, true));
            }
            EditorBuildSettings.scenes = list.ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(ScenesDir + "/" + openScene + ".unity");
            EditorUtility.DisplayDialog("Oddyseus setup", "Done!", "OK");
        }

        // ---------------------------------------------------------------- GameConfig

        static void SetupGameConfig()
        {
            Directory.CreateDirectory(Root + "/Resources");
            string path = Root + "/Resources/GameConfig.asset";
            var cfg = AssetDatabase.LoadAssetAtPath<GameConfig>(path);
            if (cfg == null)
            {
                cfg = ScriptableObject.CreateInstance<GameConfig>();
                AssetDatabase.CreateAsset(cfg, path);
            }
            var so = new SerializedObject(cfg);
            SetIfEmpty(so, "defaultPortrait", uiSprite);
            SetIfEmpty(so, "defaultIcon", knob);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(cfg);
        }

        static void SetIfEmpty(SerializedObject so, string field, Object value)
        {
            var prop = so.FindProperty(field);
            if (prop != null && prop.objectReferenceValue == null) prop.objectReferenceValue = value;
        }

        // ---------------------------------------------------------------- prefabs

        // Prefabs are loaded from disk every time they are used: Unity can unload asset objects
        // when a new scene is opened, which made the old references "destroyed".
        class Prefabs
        {
            static T Load<T>(string name) where T : Component
            {
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabsDir + "/" + name + ".prefab");
                return go != null ? go.GetComponent<T>() : null;
            }
            public MessagePanel Message { get { return Load<MessagePanel>("MessagePanel"); } }
            public SettingsPanel Settings { get { return Load<SettingsPanel>("SettingsPanel"); } }
            public HeroCard HeroCard { get { return Load<HeroCard>("HeroCard"); } }
            public MapNodeButton MapNode { get { return Load<MapNodeButton>("MapNode"); } }
            public Image MapLine { get { return Load<Image>("MapLine"); } }
            public ShopItemRow ShopRow { get { return Load<ShopItemRow>("ShopItemRow"); } }
            public SkillRow SkillRow { get { return Load<SkillRow>("SkillRow"); } }
            public BlessingButton Blessing { get { return Load<BlessingButton>("BlessingButton"); } }
            public ArchiveHeroButton ArchiveHero { get { return Load<ArchiveHeroButton>("ArchiveHeroButton"); } }
            public UnitSlot UnitSlot { get { return Load<UnitSlot>("UnitSlot"); } }
            public SkillButton SkillButton { get { return Load<SkillButton>("SkillButton"); } }
            public PackCard PackCard { get { return Load<PackCard>("PackCard"); } }
        }

        static Prefabs BuildPrefabs()
        {
            var p = new Prefabs();
            var canvas = NewCanvas("PrefabWorkbench");   // temporary parent so RectTransforms behave

            // MessagePanel
            {
                var root = Stretch(Img(UI("MessagePanel", canvas), Dim));
                var box = Place(Img(UI("Box", root), PanelCol), V(0.5f, 0.5f), V(0, 0), V(900, 520));
                var title = Txt(box, "TitleText", "Title", 44, TextAlignmentOptions.Center, V(0.5f, 0.5f), V(0, 185), V(820, 80));
                var body = Txt(box, "BodyText", "Body", 30, TextAlignmentOptions.Center, V(0.5f, 0.5f), V(0, 30), V(820, 240));
                var b1 = Btn(box, "Button1", "OK", V(-280, -190), V(250, 70));
                var b2 = Btn(box, "Button2", "Cancel", V(0, -190), V(250, 70));
                var b3 = Btn(box, "Button3", "Other", V(280, -190), V(250, 70));
                var c = root.gameObject.AddComponent<MessagePanel>();
                Set(c, "titleText", title); Set(c, "bodyText", body);
                SetArray(c, "buttons", b1, b2, b3);
                Save(root, "MessagePanel");
            }
            // SettingsPanel
            {
                var root = Stretch(Img(UI("SettingsPanel", canvas), Dim));
                var box = Place(Img(UI("Box", root), PanelCol), V(0.5f, 0.5f), V(0, 0), V(720, 460));
                Txt(box, "Header", "Settings", 44, TextAlignmentOptions.Center, V(0.5f, 0.5f), V(0, 170), V(600, 70));
                Txt(box, "MusicLabel", "Music", 30, TextAlignmentOptions.Left, V(0.5f, 0.5f), V(-180, 60), V(200, 50));
                var music = MakeSlider(box, "MusicSlider", V(110, 60));
                Txt(box, "SfxLabel", "Sound effects", 30, TextAlignmentOptions.Left, V(0.5f, 0.5f), V(-180, -30), V(240, 50));
                var sfx = MakeSlider(box, "SfxSlider", V(110, -30));
                var close = Btn(box, "CloseButton", "Close", V(0, -160), V(240, 70));
                var c = root.gameObject.AddComponent<SettingsPanel>();
                Set(c, "musicSlider", music); Set(c, "sfxSlider", sfx); Set(c, "closeButton", close);
                Save(root, "SettingsPanel");
            }
            // HeroCard
            {
                var root = Place(Img(UI("HeroCard", canvas), PanelCol), V(0.5f, 0.5f), V(0, 0), V(300, 120));
                var button = root.gameObject.AddComponent<Button>();
                var selected = Stretch(Img(UI("SelectedMark", root), new Color(Accent.r, Accent.g, Accent.b, 0.35f)));
                var portrait = Place(Img(UI("Portrait", root), Color.white), V(0, 0.5f), V(60, 0), V(100, 100));
                var name = Txt(root, "NameText", "Name", 24, TextAlignmentOptions.Left, V(0, 0.5f), V(195, 35), V(170, 34));
                var role = Txt(root, "RoleText", "Role", 16, TextAlignmentOptions.Left, V(0, 0.5f), V(195, 10), V(170, 24));
                var bar = Bar(root, "HpBar", V(0, 0.5f), V(195, -15), V(170, 14));
                var hp = Txt(root, "HpText", "100/100", 16, TextAlignmentOptions.Left, V(0, 0.5f), V(195, -36), V(170, 22));
                var stam = Txt(root, "StaminaText", "Stamina", 16, TextAlignmentOptions.Right, V(0, 0.5f), V(195, -36), V(170, 22));
                var disabled = Stretch(Img(UI("DisabledMark", root), new Color(0, 0, 0, 0.6f)));
                NoRaycast(selected); NoRaycast(portrait); NoRaycast(disabled);
                var c = root.gameObject.AddComponent<HeroCard>();
                Set(c, "button", button); Set(c, "portrait", portrait.GetComponent<Image>());
                Set(c, "nameText", name); Set(c, "roleText", role); Set(c, "hpText", hp);
                Set(c, "hpFill", bar); Set(c, "staminaText", stam);
                Set(c, "selectedMark", selected.gameObject); Set(c, "disabledMark", disabled.gameObject);
                Save(root, "HeroCard");
            }
            // MapNode
            {
                var root = Place(Img(UI("MapNode", canvas), new Color(1, 1, 1, 0.001f)), V(0.5f, 0.5f), V(0, 0), V(90, 90));
                var button = root.gameObject.AddComponent<Button>();
                var reach = Place(Img(UI("ReachableMark", root), new Color(1, 1, 1, 0.25f), knob), V(0.5f, 0.5f), V(0, 0), V(124, 124));
                var current = Place(Img(UI("CurrentMark", root), Accent, knob), V(0.5f, 0.5f), V(0, 0), V(110, 110));
                var icon = Place(Img(UI("Icon", root), Color.white, knob), V(0.5f, 0.5f), V(0, 0), V(76, 76));
                var label = Txt(root, "Label", "Battle", 18, TextAlignmentOptions.Center, V(0.5f, 0.5f), V(0, -62), V(140, 26));
                NoRaycast(reach); NoRaycast(current); NoRaycast(icon);
                var c = root.gameObject.AddComponent<MapNodeButton>();
                Set(c, "button", button); Set(c, "icon", icon.GetComponent<Image>()); Set(c, "label", label);
                Set(c, "currentMark", current.gameObject); Set(c, "reachableMark", reach.gameObject);
                Save(root, "MapNode");
            }
            // MapLine
            {
                var root = Place(Img(UI("MapLine", canvas), Color.white), V(0.5f, 0.5f), V(0, 0), V(10, 6));
                NoRaycast(root);
                Save(root, "MapLine");
            }
            // ShopItemRow
            {
                var root = Place(Img(UI("ShopItemRow", canvas), PanelCol), V(0.5f, 0.5f), V(0, 0), V(980, 100));
                var icon = Place(Img(UI("Icon", root), Color.white, knob), V(0, 0.5f), V(55, 0), V(76, 76));
                var name = Txt(root, "NameText", "Item", 26, TextAlignmentOptions.Left, V(0, 0.5f), V(370, 22), V(600, 36));
                var desc = Txt(root, "DescriptionText", "Description", 18, TextAlignmentOptions.Left, V(0, 0.5f), V(370, -18), V(600, 44));
                var price = Txt(root, "PriceText", "10 Gold", 22, TextAlignmentOptions.Right, V(1, 0.5f), V(-250, 0), V(140, 40));
                var buy = Btn(root, "BuyButton", "Buy", V(0, 0), V(140, 64), V(1, 0.5f), V(-95, 0));
                var sold = Stretch(Img(UI("SoldMark", root), new Color(0, 0, 0, 0.55f)));
                Txt(sold, "SoldText", "SOLD", 34, TextAlignmentOptions.Center, V(0.5f, 0.5f), V(0, 0), V(300, 60));
                NoRaycast(icon); NoRaycast(sold);
                var c = root.gameObject.AddComponent<ShopItemRow>();
                Set(c, "icon", icon.GetComponent<Image>()); Set(c, "nameText", name); Set(c, "descriptionText", desc);
                Set(c, "priceText", price); Set(c, "buyButton", buy); Set(c, "soldMark", sold.gameObject);
                Save(root, "ShopItemRow");
            }
            // SkillRow
            {
                var root = Place(Img(UI("SkillRow", canvas), PanelCol), V(0.5f, 0.5f), V(0, 0), V(720, 76));
                var button = root.gameObject.AddComponent<Button>();
                var mark = Place(Img(UI("EquippedMark", root), Accent), V(0, 0.5f), V(18, 0), V(16, 60));
                var name = Txt(root, "NameText", "Skill", 24, TextAlignmentOptions.Left, V(0, 0.5f), V(250, 16), V(440, 32));
                var desc = Txt(root, "DescriptionText", "Description", 17, TextAlignmentOptions.Left, V(0, 0.5f), V(390, -16), V(720, 30));
                NoRaycast(mark);
                var c = root.gameObject.AddComponent<SkillRow>();
                Set(c, "button", button); Set(c, "nameText", name); Set(c, "descriptionText", desc); Set(c, "equippedMark", mark.gameObject);
                Save(root, "SkillRow");
            }
            // BlessingButton
            {
                var root = Place(Img(UI("BlessingButton", canvas), PanelCol), V(0.5f, 0.5f), V(0, 0), V(640, 110));
                var button = root.gameObject.AddComponent<Button>();
                var icon = Place(Img(UI("Icon", root), Color.white, knob), V(0, 0.5f), V(60, 0), V(84, 84));
                var name = Txt(root, "NameText", "God", 26, TextAlignmentOptions.Left, V(0, 0.5f), V(370, 24), V(500, 36));
                var desc = Txt(root, "DescriptionText", "Description", 18, TextAlignmentOptions.Left, V(0, 0.5f), V(370, -18), V(500, 50));
                NoRaycast(icon);
                var c = root.gameObject.AddComponent<BlessingButton>();
                Set(c, "button", button); Set(c, "icon", icon.GetComponent<Image>()); Set(c, "nameText", name); Set(c, "descriptionText", desc);
                Save(root, "BlessingButton");
            }
            // ArchiveHeroButton
            {
                var root = Place(Img(UI("ArchiveHeroButton", canvas), PanelCol), V(0.5f, 0.5f), V(0, 0), V(300, 84));
                var button = root.gameObject.AddComponent<Button>();
                var sel = Stretch(Img(UI("SelectedMark", root), new Color(Accent.r, Accent.g, Accent.b, 0.35f)));
                var portrait = Place(Img(UI("Portrait", root), Color.white), V(0, 0.5f), V(45, 0), V(70, 70));
                var name = Txt(root, "NameText", "Hero", 24, TextAlignmentOptions.Left, V(0, 0.5f), V(185, 0), V(190, 40));
                NoRaycast(sel); NoRaycast(portrait);
                var c = root.gameObject.AddComponent<ArchiveHeroButton>();
                Set(c, "button", button); Set(c, "portrait", portrait.GetComponent<Image>()); Set(c, "nameText", name); Set(c, "selectedMark", sel.gameObject);
                Save(root, "ArchiveHeroButton");
            }
            // UnitSlot
            {
                var root = Place(Img(UI("UnitSlot", canvas), new Color(1, 1, 1, 0.001f)), V(0.5f, 0.5f), V(0, 0), V(180, 320));
                var button = root.gameObject.AddComponent<Button>();
                var group = root.gameObject.AddComponent<CanvasGroup>();
                var target = Stretch(Img(UI("TargetMark", root), new Color(Danger.r, Danger.g, Danger.b, 0.35f)));
                var turn = Place(Img(UI("TurnMark", root), Accent), V(0.5f, 1), V(0, 10), V(120, 10));
                var portrait = Place(Img(UI("Portrait", root), Color.white), V(0.5f, 1), V(0, -90), V(160, 160));
                var name = Txt(root, "NameText", "Name", 22, TextAlignmentOptions.Center, V(0.5f, 0), V(0, 130), V(176, 30));
                var bar = Bar(root, "HpBar", V(0.5f, 0), V(0, 105), V(160, 14));
                var hp = Txt(root, "HpText", "100/100", 18, TextAlignmentOptions.Center, V(0.5f, 0), V(0, 80), V(176, 26));
                var status = Txt(root, "StatusText", "", 16, TextAlignmentOptions.Center, V(0.5f, 0), V(0, 35), V(176, 50));
                var standoff = Place(Img(UI("StandoffMark", root), new Color(1f, 0.5f, 0.1f)), V(0.5f, 1), V(0, -20), V(160, 32));
                Txt(standoff, "Label", "STANDOFF", 18, TextAlignmentOptions.Center, V(0.5f, 0.5f), V(0, 0), V(160, 32)).color = DarkText;
                var popup = Txt(root, "PopupText", "-10", 44, TextAlignmentOptions.Center, V(0.5f, 1), V(0, -90), V(176, 60));
                NoRaycast(target); NoRaycast(turn); NoRaycast(portrait); NoRaycast(standoff);
                var c = root.gameObject.AddComponent<UnitSlot>();
                Set(c, "button", button); Set(c, "portrait", portrait.GetComponent<Image>()); Set(c, "nameText", name);
                Set(c, "hpText", hp); Set(c, "hpFill", bar); Set(c, "statusText", status); Set(c, "popupText", popup);
                Set(c, "turnMark", turn.gameObject); Set(c, "targetMark", target.gameObject);
                Set(c, "standoffMark", standoff.gameObject); Set(c, "canvasGroup", group);
                Save(root, "UnitSlot");
            }
            // SkillButton
            {
                var root = Place(Img(UI("SkillButton", canvas), ButtonCol), V(0.5f, 0.5f), V(0, 0), V(340, 120));
                var button = root.gameObject.AddComponent<Button>();
                var sel = Place(Img(UI("SelectedMark", root), Accent), V(0.5f, 1), V(0, 6), V(340, 10));
                var name = Txt(root, "NameText", "Skill", 26, TextAlignmentOptions.Center, V(0.5f, 0.5f), V(0, 30), V(320, 36));
                var desc = Txt(root, "DescriptionText", "Description", 17, TextAlignmentOptions.Center, V(0.5f, 0.5f), V(0, -18), V(320, 60));
                name.color = DarkText; desc.color = DarkText;
                NoRaycast(sel);
                var c = root.gameObject.AddComponent<SkillButton>();
                Set(c, "button", button); Set(c, "nameText", name); Set(c, "descriptionText", desc); Set(c, "selectedMark", sel.gameObject);
                Save(root, "SkillButton");
            }
            // PackCard
            {
                var root = Place(Img(UI("PackCard", canvas), PanelCol), V(0.5f, 0.5f), V(0, 0), V(440, 600));
                var button = root.gameObject.AddComponent<Button>();
                var art = Place(Img(UI("Art", root), Color.white), V(0.5f, 1), V(0, -175), V(400, 310));
                var name = Txt(root, "NameText", "Pack", 34, TextAlignmentOptions.Center, V(0.5f, 0), V(0, 230), V(400, 50));
                var boss = Txt(root, "BossText", "Boss", 22, TextAlignmentOptions.Center, V(0.5f, 0), V(0, 185), V(400, 34));
                var desc = Txt(root, "DescriptionText", "Description", 20, TextAlignmentOptions.Center, V(0.5f, 0), V(0, 95), V(400, 130));
                NoRaycast(art);
                var c = root.gameObject.AddComponent<PackCard>();
                Set(c, "button", button); Set(c, "art", art.GetComponent<Image>());
                Set(c, "nameText", name); Set(c, "bossText", boss); Set(c, "descriptionText", desc);
                Save(root, "PackCard");
            }

            Object.DestroyImmediate(canvas.gameObject);
            return p;
        }

        // ---------------------------------------------------------------- scenes

        static void BuildTitle()
        {
            var canvas = NewScene("Title");
            Stretch(Img(UI("Background", canvas), Bg));
            Txt(canvas, "Logo", "ODDYSEUS\n<size=50%>JOURNEY'S END</size>", 110, TextAlignmentOptions.Center, V(0.5f, 0.5f), V(0, 140), V(1400, 360));
            var start = Stretch(Img(UI("StartButton", canvas), new Color(0, 0, 0, 0.001f)));
            var sb = start.gameObject.AddComponent<Button>();
            Txt(start, "Text", "Click anywhere to start", 34, TextAlignmentOptions.Center, V(0.5f, 0), V(0, 180), V(900, 60));
            var quit = Btn(canvas, "QuitButton", "Quit", V(0, 0), V(160, 60), V(1, 1), V(-110, -60));
            var c = Controller<TitleScreen>("TitleScreen");
            Set(c, "startButton", sb); Set(c, "quitButton", quit);
            SaveScene("Title");
        }

        // Lobby = one room with 4 objects (Limbus Company style) + the Character Room inside the same scene.
        static void BuildLobby(Prefabs p)
        {
            var canvas = NewScene("Lobby");
            Stretch(Img(UI("RoomBackground", canvas), new Color(0.16f, 0.13f, 0.11f)));

            // Character -> Character Room
            var character = Place(Img(UI("Character", canvas), new Color(0.55f, 0.55f, 0.6f)), V(0.5f, 0.5f), V(-600, -60), V(380, 700));
            Label(character, "LOBBY");
            var ho = character.gameObject.AddComponent<HubObject>();
            SetEnum(ho, "destination", (int)HubDestination.Lobby); Set(ho, "image", character.GetComponent<Image>());

            // Story: the window with a bird
            var window = Place(Img(UI("Window", canvas), new Color(0.45f, 0.65f, 0.85f)), V(0.5f, 0.5f), V(-40, 230), V(420, 420));
            Label(window, "STORY");
            var bird = Place(Img(UI("Bird", window), new Color(0.15f, 0.15f, 0.15f), knob), V(0.5f, 0), V(0, 40), V(90, 60));
            NoRaycast(bird);
            var fly = Place(UI("BirdFlyTarget", canvas), V(0.5f, 0.5f), V(760, 520), V(10, 10));
            var hw = window.gameObject.AddComponent<HubWindow>();
            SetEnum(hw, "destination", (int)HubDestination.Story); Set(hw, "image", window.GetComponent<Image>());
            Set(hw, "bird", bird.GetComponent<Image>()); Set(hw, "flyTarget", fly);

            // Dungeon: the map on the table
            var map = Place(Img(UI("MapOnTable", canvas), new Color(0.62f, 0.48f, 0.30f)), V(0.5f, 0.5f), V(120, -320), V(640, 340));
            Label(map, "DUNGEON");
            var circle = Place(Img(UI("RedCircle", map), new Color(Danger.r, Danger.g, Danger.b, 0.85f), knob), V(0.5f, 0.5f), V(110, 30), V(150, 150));
            var ci = circle.GetComponent<Image>();
            ci.type = Image.Type.Filled; ci.fillMethod = Image.FillMethod.Radial360; ci.fillAmount = 0f;
            var knife = Place(Img(UI("Knife", map), new Color(0.8f, 0.8f, 0.85f)), V(0.5f, 0.5f), V(110, 30), V(30, 150));
            var knifeStart = Place(UI("KnifeStart", canvas), V(0.5f, 0.5f), V(1100, 700), V(10, 10));
            NoRaycast(circle); NoRaycast(knife);
            var hm = map.gameObject.AddComponent<HubMap>();
            SetEnum(hm, "destination", (int)HubDestination.Dungeon); Set(hm, "image", map.GetComponent<Image>());
            Set(hm, "circle", ci); Set(hm, "knife", knife); Set(hm, "knifeStart", knifeStart);

            // Exit: the door (light first so it is drawn behind the door)
            var light = Place(Img(UI("DoorLight", canvas), new Color(1f, 0.92f, 0.6f)), V(0.5f, 0.5f), V(740, -100), V(300, 620));
            NoRaycast(light);
            var door = Place(Img(UI("Door", canvas), new Color(0.32f, 0.20f, 0.12f)), V(0.5f, 0.5f), V(740, -100), V(300, 620));
            Label(door, "EXIT");
            var hd = door.gameObject.AddComponent<HubDoor>();
            SetEnum(hd, "destination", (int)HubDestination.Exit); Set(hd, "image", door.GetComponent<Image>());
            Set(hd, "lightBehind", light.gameObject);

            // ---- Character Room (a full-screen panel in the same scene)
            var room = Stretch(Img(UI("CharacterRoom", canvas), new Color(0.12f, 0.14f, 0.18f)));
            var ch = Place(Img(UI("CharacterImage", room), Color.white), V(0.5f, 0.5f), V(-300, -60), V(600, 900));
            var chButton = ch.gameObject.AddComponent<Button>();
            var chName = Txt(room, "CharacterNameText", "Odysseus", 40, TextAlignmentOptions.Center, V(0.5f, 0), V(-300, 50), V(600, 60));
            var bubble = Place(Img(UI("SpeechBubble", room), new Color(0.95f, 0.94f, 0.9f)), V(0.5f, 0.5f), V(420, 220), V(720, 230));
            NoRaycast(bubble);
            var dialogue = Txt(bubble, "DialogueText", "...", 30, TextAlignmentOptions.Center, V(0.5f, 0.5f), V(0, 0), V(660, 190));
            dialogue.color = DarkText;
            var heroes = Btn(room, "HeroesButton", "Heroes", V(580, -120), V(300, 80));
            var settings = Btn(room, "SettingsButton", "Settings", V(580, -230), V(300, 80));
            var back = Btn(room, "BackButton", "Back", V(0, 0), V(200, 70), V(0, 1), V(130, -60));
            var stats = Txt(room, "StatsText", "", 24, TextAlignmentOptions.Right, V(1, 0), V(-260, 110), V(460, 140));

            var arch = Stretch(Img(UI("HeroArchivePanel", room), PanelCol));
            var list = Place(UI("HeroList", arch), V(0, 0.5f), V(220, 0), V(320, 900));
            VList(list, 10);
            var art = Place(Img(UI("ArtImage", arch), Color.white), V(0.5f, 0.5f), V(-80, 0), V(520, 800));
            NoRaycast(art);
            var aname = Txt(arch, "NameText", "Name", 48, TextAlignmentOptions.Left, V(0.5f, 0.5f), V(520, 300), V(560, 140));
            var info = Txt(arch, "InfoText", "Info", 26, TextAlignmentOptions.TopLeft, V(0.5f, 0.5f), V(520, 20), V(560, 380));
            var setLobby = Btn(arch, "SetLobbyButton", "Set as Lobby hero", V(520, -280), V(380, 80));
            var closeA = Btn(arch, "CloseButton", "Close", V(0, 0), V(200, 70), V(1, 1), V(-130, -60));
            var ha = arch.gameObject.AddComponent<HeroArchivePanel>();
            Set(ha, "listParent", list); Set(ha, "heroButtonPrefab", p.ArchiveHero);
            Set(ha, "artImage", art.GetComponent<Image>()); Set(ha, "nameText", aname); Set(ha, "infoText", info);
            Set(ha, "setLobbyButton", setLobby); Set(ha, "closeButton", closeA);

            var settingsPanel = Panel(p.Settings, room);
            var cr = room.gameObject.AddComponent<CharacterRoom>();
            Set(cr, "characterImage", ch.GetComponent<Image>()); Set(cr, "characterButton", chButton);
            Set(cr, "characterNameText", chName); Set(cr, "dialogueText", dialogue);
            Set(cr, "heroesButton", heroes); Set(cr, "settingsButton", settings); Set(cr, "backButton", back);
            Set(cr, "statsText", stats); Set(cr, "heroArchivePanel", ha); Set(cr, "settingsPanel", settingsPanel);

            var message = Panel(p.Message, canvas);
            var fade = Stretch(Img(UI("Fade", canvas), Color.black));
            var fg = fade.gameObject.AddComponent<CanvasGroup>();
            fg.alpha = 0f; fg.blocksRaycasts = false;

            var c = Controller<LobbyScreen>("LobbyScreen");
            Set(c, "fade", fg); Set(c, "characterRoom", cr); Set(c, "messagePanel", message);
            SaveScene("Lobby");
        }

        static void BuildMap(Prefabs p)
        {
            var canvas = NewScene("Map");
            Stretch(Img(UI("Background", canvas), new Color(0.08f, 0.16f, 0.24f)));

            // top bar
            var bar = Img(UI("TopBar", canvas), new Color(0, 0, 0, 0.5f));
            bar.anchorMin = V(0, 1); bar.anchorMax = V(1, 1); bar.pivot = V(0.5f, 1);
            bar.sizeDelta = V(0, 90); bar.anchoredPosition = V(0, 0);
            var texts = new TextMeshProUGUI[6];
            string[] names = { "FloorText", "PackText", "MenText", "FoodText", "GoldText", "BlessingText" };
            for (int i = 0; i < 6; i++)
                texts[i] = Txt(bar, names[i], names[i].Replace("Text", ""), 26, TextAlignmentOptions.Left, V(0, 0.5f), V(110 + i * 210, 0), V(200, 60));
            var tb = bar.gameObject.AddComponent<TopBar>();
            Set(tb, "floorText", texts[0]); Set(tb, "packText", texts[1]); Set(tb, "menText", texts[2]);
            Set(tb, "foodText", texts[3]); Set(tb, "goldText", texts[4]); Set(tb, "blessingText", texts[5]);
            var crew = Btn(bar, "CrewButton", "Crew", V(0, 0), V(150, 60), V(1, 0.5f), V(-450, 0));
            var settingsB = Btn(bar, "SettingsButton", "Settings", V(0, 0), V(150, 60), V(1, 0.5f), V(-285, 0));
            var menu = Btn(bar, "MenuButton", "Leave", V(0, 0), V(150, 60), V(1, 0.5f), V(-110, 0));

            // map area
            var area = UI("MapArea", canvas);
            area.anchorMin = V(0, 0); area.anchorMax = V(1, 1);
            area.offsetMin = V(60, 60); area.offsetMax = V(-60, -140);
            var mv = area.gameObject.AddComponent<MapView>();
            Set(mv, "content", area); Set(mv, "nodePrefab", p.MapNode); Set(mv, "linePrefab", p.MapLine);

            // pack select
            var pack = Stretch(Img(UI("PackSelectPanel", canvas), Dim));
            var header = Txt(pack, "HeaderText", "Choose where to sail", 48, TextAlignmentOptions.Center, V(0.5f, 0.5f), V(0, 400), V(1400, 80));
            var cards = new PackCard[3];
            for (int i = 0; i < 3; i++)
            {
                var card = (GameObject)PrefabUtility.InstantiatePrefab(p.PackCard.gameObject, pack);
                ((RectTransform)card.transform).anchoredPosition = V(-500 + i * 500, -30);
                cards[i] = card.GetComponent<PackCard>();
            }
            var psp = pack.gameObject.AddComponent<PackSelectPanel>();
            Set(psp, "headerText", header); SetArray(psp, "cards", cards);

            // event
            var ev = Stretch(Img(UI("EventPanel", canvas), Dim));
            var evBox = Place(Img(UI("Box", ev), PanelCol), V(0.5f, 0.5f), V(0, 0), V(1100, 760));
            var evTitle = Txt(evBox, "TitleText", "Event", 46, TextAlignmentOptions.Center, V(0.5f, 1), V(0, -60), V(1000, 70));
            var evBody = Txt(evBox, "BodyText", "Body", 28, TextAlignmentOptions.Center, V(0.5f, 1), V(0, -230), V(1000, 260));
            var c1 = Btn(evBox, "Choice1", "Choice", V(0, -80), V(800, 70));
            var c2 = Btn(evBox, "Choice2", "Choice", V(0, -170), V(800, 70));
            var c3 = Btn(evBox, "Choice3", "Choice", V(0, -260), V(800, 70));
            var ep = ev.gameObject.AddComponent<EventPanel>();
            Set(ep, "titleText", evTitle); Set(ep, "bodyText", evBody); SetArray(ep, "choiceButtons", c1, c2, c3);

            // shop
            var shop = Stretch(Img(UI("ShopPanel", canvas), Dim));
            var shopBox = Place(Img(UI("Box", shop), PanelCol), V(0.5f, 0.5f), V(0, 0), V(1100, 960));
            Txt(shopBox, "Header", "Shop", 46, TextAlignmentOptions.Center, V(0.5f, 1), V(0, -50), V(600, 70));
            var gold = Txt(shopBox, "GoldText", "Gold", 28, TextAlignmentOptions.Left, V(0, 1), V(200, -50), V(320, 50));
            var shopInfo = Txt(shopBox, "InfoText", "", 24, TextAlignmentOptions.Center, V(0.5f, 0), V(0, 140), V(1000, 50));
            var shopList = Place(UI("List", shopBox), V(0.5f, 1), V(0, -120 - 330), V(1000, 660));
            VList(shopList, 8);
            var leave = Btn(shopBox, "LeaveButton", "Leave", V(0, 0), V(240, 70), V(0.5f, 0), V(0, 60));
            var sp = shop.gameObject.AddComponent<ShopPanel>();
            Set(sp, "goldText", gold); Set(sp, "infoText", shopInfo); Set(sp, "listParent", shopList);
            Set(sp, "rowPrefab", p.ShopRow); Set(sp, "leaveButton", leave);

            // crew
            var crewP = Stretch(Img(UI("CrewPanel", canvas), PanelCol));
            var heroList = Place(UI("HeroList", crewP), V(0, 0.5f), V(200, -20), V(300, 1000));
            VList(heroList, 8);
            var hName = Txt(crewP, "HeroNameText", "Hero", 40, TextAlignmentOptions.Left, V(0.5f, 1), V(-140, -70), V(760, 60));
            var hInfo = Txt(crewP, "HeroInfoText", "Info", 22, TextAlignmentOptions.TopLeft, V(0.5f, 1), V(-140, -190), V(760, 170));
            var lo = Txt(crewP, "LoadoutText", "Skills", 22, TextAlignmentOptions.Left, V(0.5f, 1), V(-140, -300), V(760, 36));
            var skillList = Place(UI("SkillList", crewP), V(0.5f, 1), V(-140, -330 - 320), V(760, 640));
            VList(skillList, 6);
            var eqText = Txt(crewP, "EquipmentText", "Equipment", 20, TextAlignmentOptions.TopLeft, V(1, 1), V(-260, -330), V(460, 420));
            var blText = Txt(crewP, "BlessingText", "Blessings", 20, TextAlignmentOptions.TopLeft, V(1, 0), V(-260, 230), V(460, 300));
            var closeC = Btn(crewP, "CloseButton", "Close", V(0, 0), V(200, 70), V(1, 1), V(-130, -60));
            var cp = crewP.gameObject.AddComponent<CrewPanel>();
            Set(cp, "heroListParent", heroList); Set(cp, "heroCardPrefab", p.HeroCard);
            Set(cp, "heroNameText", hName); Set(cp, "heroInfoText", hInfo); Set(cp, "loadoutText", lo);
            Set(cp, "skillListParent", skillList); Set(cp, "skillRowPrefab", p.SkillRow);
            Set(cp, "equipmentText", eqText); Set(cp, "blessingText", blText); Set(cp, "closeButton", closeC);

            // run end
            var end = Stretch(Img(UI("RunEndPanel", canvas), new Color(0, 0, 0, 0.92f)));
            var eTitle = Txt(end, "TitleText", "Ending", 60, TextAlignmentOptions.Center, V(0.5f, 1), V(0, -110), V(1600, 90));
            var newMark = Place(Img(UI("NewEndingMark", end), Accent), V(0.5f, 1), V(0, -40), V(200, 44));
            Txt(newMark, "Label", "NEW!", 28, TextAlignmentOptions.Center, V(0.5f, 0.5f), V(0, 0), V(200, 44)).color = DarkText;
            var eBody = Txt(end, "BodyText", "Body", 28, TextAlignmentOptions.Center, V(0.5f, 1), V(0, -280), V(1400, 200));
            var epi = Txt(end, "EpilogueText", "Epilogue", 22, TextAlignmentOptions.TopLeft, V(0.5f, 0.5f), V(-300, -120), V(900, 420));
            var eStats = Txt(end, "StatsText", "Stats", 24, TextAlignmentOptions.TopLeft, V(0.5f, 0.5f), V(520, -120), V(500, 300));
            var found = Txt(end, "EndingsFoundText", "", 24, TextAlignmentOptions.Center, V(0.5f, 0), V(0, 170), V(600, 40));
            var eMenu = Btn(end, "MenuButton", "Return", V(0, 0), V(260, 70), V(0.5f, 0), V(0, 90));
            var rp = end.gameObject.AddComponent<RunEndPanel>();
            Set(rp, "titleText", eTitle); Set(rp, "bodyText", eBody); Set(rp, "statsText", eStats);
            Set(rp, "epilogueText", epi); Set(rp, "newEndingMark", newMark.gameObject);
            Set(rp, "endingsFoundText", found); Set(rp, "menuButton", eMenu);

            var settingsPanel = Panel(p.Settings, canvas);
            var message = Panel(p.Message, canvas);

            var c = Controller<MapScreen>("MapScreen");
            Set(c, "topBar", tb); Set(c, "mapView", mv); Set(c, "crewButton", crew); Set(c, "settingsButton", settingsB);
            Set(c, "menuButton", menu); Set(c, "packSelectPanel", psp); Set(c, "eventPanel", ep); Set(c, "shopPanel", sp);
            Set(c, "crewPanel", cp); Set(c, "runEndPanel", rp); Set(c, "settingsPanel", settingsPanel); Set(c, "messagePanel", message);
            SaveScene("Map");
        }

        static void BuildBattle(Prefabs p)
        {
            var canvas = NewScene("Battle");
            var bg = Stretch(Img(UI("Background", canvas), new Color(0.25f, 0.27f, 0.30f)));
            var title = Txt(canvas, "TitleText", "Battle", 40, TextAlignmentOptions.Center, V(0.5f, 1), V(0, -45), V(1000, 60));

            var heroes = new UnitSlot[4];
            for (int i = 0; i < 4; i++) heroes[i] = Slot(p.UnitSlot, canvas, "HeroSlot" + (i + 1), V(-860 + i * 190, 90));
            var enemies = new UnitSlot[5];
            for (int i = 0; i < 5; i++) enemies[i] = Slot(p.UnitSlot, canvas, "EnemySlot" + (i + 1), V(100 + i * 190, 90));

            var skills = new SkillButton[4];
            for (int i = 0; i < 4; i++)
            {
                var sb = (GameObject)PrefabUtility.InstantiatePrefab(p.SkillButton.gameObject, canvas);
                sb.name = "SkillButton" + (i + 1);
                ((RectTransform)sb.transform).anchoredPosition = V(-640 + i * 360, -420);
                skills[i] = sb.GetComponent<SkillButton>();
            }
            var blessB = Btn(canvas, "BlessingButton", "Blessing", V(800, -420), V(200, 120));
            var turn = Txt(canvas, "TurnText", "", 32, TextAlignmentOptions.Center, V(0.5f, 0.5f), V(0, -290), V(1400, 50));
            var order = Txt(canvas, "TurnOrderText", "", 24, TextAlignmentOptions.Right, V(1, 1), V(-260, -45), V(460, 40));
            var log = Txt(canvas, "LogText", "", 20, TextAlignmentOptions.TopLeft, V(0, 1), V(380, -200), V(700, 200));

            // blessing list
            var bp = Stretch(Img(UI("BlessingPanel", canvas), Dim));
            var bBox = Place(Img(UI("Box", bp), PanelCol), V(0.5f, 0.5f), V(0, 0), V(760, 760));
            Txt(bBox, "Header", "Call on a god", 40, TextAlignmentOptions.Center, V(0.5f, 1), V(0, -50), V(600, 60));
            var bList = Place(UI("List", bBox), V(0.5f, 1), V(0, -110 - 260), V(660, 520));
            VList(bList, 8);
            var bCancel = Btn(bBox, "CancelButton", "Cancel", V(0, 0), V(220, 70), V(0.5f, 0), V(0, 60));

            // prep (choose the party)
            var prep = Stretch(Img(UI("PrepPanel", canvas), new Color(0, 0, 0, 0.85f)));
            Txt(prep, "Header", "Choose your party", 48, TextAlignmentOptions.Center, V(0.5f, 1), V(0, -90), V(1200, 70));
            var prepList = Place(UI("List", prep), V(0.5f, 0.5f), V(0, 40), V(1300, 300));
            var grid = prepList.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = V(300, 120); grid.spacing = V(20, 20);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 4;
            grid.childAlignment = TextAnchor.UpperCenter;
            var prepInfo = Txt(prep, "PrepInfoText", "", 26, TextAlignmentOptions.Center, V(0.5f, 0), V(0, 280), V(1400, 120));
            var fight = Btn(prep, "FightButton", "Fight", V(0, 0), V(300, 90), V(0.5f, 0), V(0, 130));

            var message = Panel(p.Message, canvas);

            var c = Controller<BattleScreen>("BattleScreen");
            Set(c, "background", bg.GetComponent<Image>()); Set(c, "titleText", title);
            Set(c, "prepPanel", prep.gameObject); Set(c, "prepListParent", prepList); Set(c, "heroCardPrefab", p.HeroCard);
            Set(c, "prepInfoText", prepInfo); Set(c, "fightButton", fight);
            SetArray(c, "heroSlots", heroes); SetArray(c, "enemySlots", enemies); SetArray(c, "skillButtons", skills);
            Set(c, "blessingButton", blessB); Set(c, "turnText", turn); Set(c, "turnOrderText", order); Set(c, "logText", log);
            Set(c, "blessingPanel", bp.gameObject); Set(c, "blessingListParent", bList);
            Set(c, "blessingButtonPrefab", p.Blessing); Set(c, "blessingCancelButton", bCancel);
            Set(c, "messagePanel", message);
            SaveScene("Battle");
        }

        // ---------------------------------------------------------------- helpers

        static Vector2 V(float x, float y) { return new Vector2(x, y); }

        static RectTransform NewScene(string name)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = new GameObject("Main Camera");
            cam.tag = "MainCamera";
            var camera = cam.AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            cam.transform.position = new Vector3(0, 0, -10);

            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            // Unity 6 projects use the new Input System; fall back to the old module if it is missing.
            var module = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (module != null) es.AddComponent(module);
            else es.AddComponent<StandaloneInputModule>();

            return NewCanvas("Canvas");
        }

        static RectTransform NewCanvas(string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return (RectTransform)go.transform;
        }

        static void SaveScene(string name)
        {
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), ScenesDir + "/" + name + ".unity");
        }

        static T Controller<T>(string name) where T : Component
        {
            return new GameObject(name).AddComponent<T>();
        }

        static RectTransform UI(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.layer = LayerMask.NameToLayer("UI");
            return (RectTransform)go.transform;
        }

        static RectTransform Img(RectTransform rt, Color color, Sprite sprite = null)
        {
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite != null ? sprite : uiSprite;
            img.type = sprite == null || sprite == uiSprite ? Image.Type.Sliced : Image.Type.Simple;
            img.color = color;
            return rt;
        }

        static RectTransform Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return rt;
        }

        static RectTransform Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            return rt;
        }

        static void NoRaycast(RectTransform rt)
        {
            var g = rt.GetComponent<Graphic>();
            if (g != null) g.raycastTarget = false;
        }

        static TextMeshProUGUI Txt(RectTransform parent, string name, string text, float size, TextAlignmentOptions align,
                                   Vector2 anchor, Vector2 pos, Vector2 box)
        {
            var rt = Place(UI(name, parent), anchor, pos, box);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.text = text; t.fontSize = size; t.alignment = align; t.color = TextCol; t.raycastTarget = false;
            return t;
        }

        static void Label(RectTransform parent, string text)
        {
            Txt(parent, "Label", text, 36, TextAlignmentOptions.Center, V(0.5f, 0.5f), V(0, 0), V(400, 60)).color = DarkText;
        }

        static Button Btn(RectTransform parent, string name, string label, Vector2 pos, Vector2 size)
        {
            return Btn(parent, name, label, pos, size, V(0.5f, 0.5f), pos);
        }

        static Button Btn(RectTransform parent, string name, string label, Vector2 unused, Vector2 size, Vector2 anchor, Vector2 pos)
        {
            var rt = Place(Img(UI(name, parent), ButtonCol), anchor, pos, size);
            var b = rt.gameObject.AddComponent<Button>();
            var t = Txt(rt, "Text", label, Mathf.Min(30, size.y * 0.45f), TextAlignmentOptions.Center, V(0.5f, 0.5f), V(0, 0), size);
            t.color = DarkText;
            return b;
        }

        // HP bar: dark background + a Filled child. Returns the fill Image.
        static Image Bar(RectTransform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var bg = Place(Img(UI(name, parent), new Color(0, 0, 0, 0.6f)), anchor, pos, size);
            NoRaycast(bg);
            var fill = Stretch(Img(UI("Fill", bg), new Color(0.35f, 0.8f, 0.4f)));
            var img = fill.GetComponent<Image>();
            img.type = Image.Type.Filled; img.fillMethod = Image.FillMethod.Horizontal; img.fillAmount = 1f;
            img.raycastTarget = false;
            return img;
        }

        static Slider MakeSlider(RectTransform parent, string name, Vector2 pos)
        {
            var res = new DefaultControls.Resources { standard = uiSprite, background = background, knob = knob };
            var go = DefaultControls.CreateSlider(res);
            go.name = name;
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            Place(rt, V(0.5f, 0.5f), pos, V(320, 30));
            var s = go.GetComponent<Slider>();
            s.minValue = 0f; s.maxValue = 1f; s.value = 0.7f;
            return s;
        }

        static void VList(RectTransform rt, float spacing)
        {
            var v = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.childAlignment = TextAnchor.UpperCenter;
            v.childControlWidth = false; v.childControlHeight = false;
            v.childForceExpandWidth = false; v.childForceExpandHeight = false;
        }

        static GameObject Save(RectTransform root, string name)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(root.gameObject, PrefabsDir + "/" + name + ".prefab");
            Object.DestroyImmediate(root.gameObject);
            return prefab;
        }

        static T Panel<T>(T prefab, RectTransform parent) where T : Component
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab.gameObject, parent);
            return go.GetComponent<T>();
        }

        static UnitSlot Slot(UnitSlot prefab, RectTransform parent, string name, Vector2 pos)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab.gameObject, parent);
            go.name = name;
            ((RectTransform)go.transform).anchoredPosition = pos;
            return go.GetComponent<UnitSlot>();
        }

        static void Set(Component target, string field, Object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(field);
            if (prop == null) { Debug.LogWarning("Oddyseus setup: " + target.GetType().Name + " has no field '" + field + "'"); return; }
            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetEnum(Component target, string field, int index)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(field);
            if (prop == null) { Debug.LogWarning("Oddyseus setup: " + target.GetType().Name + " has no field '" + field + "'"); return; }
            prop.enumValueIndex = index;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetArray(Component target, string field, params Object[] values)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(field);
            if (prop == null) { Debug.LogWarning("Oddyseus setup: " + target.GetType().Name + " has no field '" + field + "'"); return; }
            prop.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
#endif
