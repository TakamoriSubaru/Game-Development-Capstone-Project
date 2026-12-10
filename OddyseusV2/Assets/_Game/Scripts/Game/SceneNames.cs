namespace Oddyseus.Game
{
    // Scene names. They must match the scene files exactly and be in File > Build Profiles > Scene List.
    // Flow: Title -> Lobby (room, then the map table) -> DungeonHub -> Map <-> Battle, or -> Story.
    public static class SceneNames
    {
        public const string Title = "Title";
        public const string Lobby = "Lobby";
        public const string DungeonHub = "DungeonHub";   // Achievements / Armory / Maps / Enter
        public const string Map = "Map";
        public const string Battle = "Battle";
        public const string Story = "Story";     // Campaign scene made by Steven and Ben
    }
}
