using System;

namespace Oddyseus.Game
{
    public enum DayPeriod { Morning, Afternoon, Night }

    // The time of day on the player's own computer (in the Web build: the browser's local time).
    // Morning 05:00-11:59, Afternoon 12:00-17:59, Night 18:00-04:59.
    public static class TimeOfDay
    {
        public const int MorningStarts = 5;
        public const int AfternoonStarts = 12;
        public const int NightStarts = 18;

        // Testing: set to a period to force it (Oddyseus > Extra menu), null = follow the clock.
        public static DayPeriod? Override;

        public static DayPeriod Now
        {
            get
            {
                if (Override.HasValue) return Override.Value;
                int h = DateTime.Now.Hour;
                if (h >= MorningStarts && h < AfternoonStarts) return DayPeriod.Morning;
                if (h >= AfternoonStarts && h < NightStarts) return DayPeriod.Afternoon;
                return DayPeriod.Night;
            }
        }
    }
}
