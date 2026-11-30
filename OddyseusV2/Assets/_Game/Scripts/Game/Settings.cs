using System;
using UnityEngine;

namespace Oddyseus.Game
{
    // Player settings saved in PlayerPrefs. Volumes are 0..1 (default 70%).
    public static class Settings
    {
        const string KeyMusic = "Oddyseus.MusicVolume";
        const string KeySfx = "Oddyseus.SfxVolume";
        public const float DefaultVolume = 0.7f;

        public static event Action Changed;

        public static float MusicVolume
        {
            get { return PlayerPrefs.GetFloat(KeyMusic, DefaultVolume); }
            set { PlayerPrefs.SetFloat(KeyMusic, Mathf.Clamp01(value)); PlayerPrefs.Save(); if (Changed != null) Changed(); }
        }

        public static float SfxVolume
        {
            get { return PlayerPrefs.GetFloat(KeySfx, DefaultVolume); }
            set { PlayerPrefs.SetFloat(KeySfx, Mathf.Clamp01(value)); PlayerPrefs.Save(); if (Changed != null) Changed(); }
        }
    }
}
