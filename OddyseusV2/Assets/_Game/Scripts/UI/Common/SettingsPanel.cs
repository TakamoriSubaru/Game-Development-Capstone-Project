using Oddyseus.Game;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Music and SFX sliders. Sliders should go from 0 to 1.
    public class SettingsPanel : MonoBehaviour
    {
        [SerializeField] Slider musicSlider;
        [SerializeField] Slider sfxSlider;
        [SerializeField] Button closeButton;

        bool isOpen;

        void Awake()
        {
            if (musicSlider != null) musicSlider.onValueChanged.AddListener(v => Settings.MusicVolume = v);
            if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(v => Settings.SfxVolume = v);
            if (closeButton != null) closeButton.onClick.AddListener(Close);
            if (!isOpen) gameObject.SetActive(false);   // starts hidden
        }

        public void Open()
        {
            isOpen = true;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            if (musicSlider != null) musicSlider.SetValueWithoutNotify(Settings.MusicVolume);
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(Settings.SfxVolume);
        }

        public void Close()
        {
            UIUtil.Click();
            isOpen = false;
            gameObject.SetActive(false);
        }
    }
}
