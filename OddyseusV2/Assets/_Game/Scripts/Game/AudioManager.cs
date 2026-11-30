using UnityEngine;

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
        }

        void OnDestroy()
        {
            Settings.Changed -= ApplyVolumes;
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
