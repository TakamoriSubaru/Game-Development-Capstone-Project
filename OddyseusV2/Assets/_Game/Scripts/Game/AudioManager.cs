using UnityEngine;
using UnityEngine.SceneManagement;

namespace Oddyseus.Game
{
    // Plays music and sound effects. Created automatically by GameManager; you do not add it to a scene.
    public class AudioManager : MonoBehaviour
    {
        AudioSource music;
        AudioSource sfx;

        void Awake()
        {
            music = gameObject.AddComponent<AudioSource>();
            music.loop = true;
            music.playOnAwake = false;
            sfx = gameObject.AddComponent<AudioSource>();
            sfx.playOnAwake = false;
            ApplyVolumes();
            Settings.Changed += ApplyVolumes;

            // Unity needs exactly one AudioListener. Scenes made without one (no camera listener)
            // use this one; scenes that have their own keep theirs and this one switches off.
            listener = gameObject.AddComponent<AudioListener>();
            SceneManager.sceneLoaded += OnSceneLoaded;
            CheckListener();
        }

        AudioListener listener;

        void OnDestroy()
        {
            Settings.Changed -= ApplyVolumes;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode) { CheckListener(); }

        void CheckListener()
        {
            int others = 0;
            foreach (var l in FindObjectsByType<AudioListener>(FindObjectsSortMode.None))
                if (l != listener && l.enabled) others++;
            listener.enabled = others == 0;
        }

        void ApplyVolumes()
        {
            if (music != null) music.volume = Settings.MusicVolume;
            if (sfx != null) sfx.volume = Settings.SfxVolume;
        }

        // Does nothing if the same clip is already playing, so music keeps going between scenes.
        public void PlayMusic(AudioClip clip)
        {
            if (clip == null) { music.Stop(); return; }
            if (music.clip == clip && music.isPlaying) return;
            music.clip = clip;
            music.Play();
        }

        public void PlaySfx(AudioClip clip)
        {
            if (clip != null) sfx.PlayOneShot(clip);
        }
    }
}
