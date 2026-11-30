namespace Oddyseus.Data
{
    // ALL game numbers in one place. Change a number here and the whole game follows.
    // Values marked "GDD" come from GDD v0.7; the rest are first guesses for playtesting.
    public static class Balance
    {
        // Run structure
        public const int Floors = 4;                  // 4 Floors x 1 Pack each = reach Ithaca
        public const int PackChoices = 3;             // Packs offered per Floor
        public const int PartySize = 4;               // GDD 5
        public const int LoadoutSize = 4;             // GDD 5.2: 4 of 8 skills

        // Resources (GDD 6.1)
        public const int StartMen = 10;
        public const int StartFood = 4;
        public const int StartGold = 60;
        public const int FoodCap = 12;
        public const int MaxStamina = 2;              // GDD 5.3
        public const int MaxBlessings = 3;
        public const float HungerHpLoss = 0.10f;      // fighting without Food
        public const float ExhaustedPenalty = 0.30f;  // fighting with 0 Stamina (only when nobody has Stamina)
        public const int MenLostPerHeroDeath = 1;
        public const int MenLostOnDefeat = 2;
        public const bool OdysseusDeathEndsRun = true;

        // Rest Stop and Shop (GDD 3)
        public const float RestHeal = 0.30f;
        public const int RestStamina = 1;             // GDD 5.3
        public const int FoodPrice = 12;
        public const int ShopEquipmentCount = 3;
        public const int ShopBlessingCount = 2;

        // Battle
        public const float BaseCrit = 0.05f;
        public const float CritMultiplier = 1.5f;
        public const float FloorScaling = 0.25f;      // enemies get +25% HP and ATK per Floor after the first
        public const float EliteScaling = 1.35f;
        public const int GoldPerBattle = 25;
        public const int GoldPerElite = 45;
        public const int GoldPerBoss = 80;
        public const int GoldPerFloor = 8;

        // Map
        public const int ScoutRange = 2;              // how many columns ahead the island types are visible

        // Map: chance weights for the random islands
        public const int MapWeightBattle = 40;
        public const int MapWeightEvent = 25;
        public const int MapWeightResource = 20;
        public const int MapWeightUnknown = 15;
        public const int MapWeightElite = 12;

        // Endings
        public const bool SecretEndingEnabled = false; // GDD 7: idea still pending approval
        public const int SecretEndingTimeAtSea = 60;
    }
}
