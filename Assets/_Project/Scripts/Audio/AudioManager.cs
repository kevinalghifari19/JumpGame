using System.Collections.Generic;
using UnityEngine;

namespace JumpUp.Audio
{
    [DefaultExecutionOrder(-150)]
    public sealed class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
        private const string MuteKey = "JUMP_UP_MUTED";

        [Header("Sources")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private int voices = 8;

        [Header("Music")]
        [SerializeField] private AudioClip bgm;
        [Range(0f, 1f)][SerializeField] private float bgmVolume = 0.35f;

        [Header("SFX")]
        [SerializeField] private AudioClip bounce;
        [SerializeField] private AudioClip springBounce;
        [SerializeField] private AudioClip hazard;
        [SerializeField] private AudioClip death;
        [SerializeField] private AudioClip click;
        [SerializeField] private AudioClip record;
        [SerializeField] private AudioClip start;
        [Range(0f, 1f)][SerializeField] private float sfxVolume = 0.7f;

        private readonly List<AudioSource> pool = new List<AudioSource>();
        private int cursor;

        public bool IsMuted { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            IsMuted = PlayerPrefs.GetInt(MuteKey, 0) == 1;

            if (bgmSource == null) bgmSource = gameObject.AddComponent<AudioSource>();
            if (sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;
            sfxSource.playOnAwake = false;

            for (int i = 0; i < voices; i++)
            {
                var s = gameObject.AddComponent<AudioSource>();
                s.playOnAwake = false;
                s.loop = false;
                pool.Add(s);
            }

            ApplyMute();
            if (bgm != null) { bgmSource.clip = bgm; bgmSource.Play(); }
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public void ToggleMute()
        {
            IsMuted = !IsMuted;
            PlayerPrefs.SetInt(MuteKey, IsMuted ? 1 : 0);
            PlayerPrefs.Save();
            ApplyMute();
        }

        private void ApplyMute()
        {
            bgmSource.mute = IsMuted;
            sfxSource.mute = IsMuted;
            foreach (var s in pool) s.mute = IsMuted;
            bgmSource.volume = bgmVolume;
            sfxSource.volume = sfxVolume;
        }

        private void Shot(AudioClip clip, float vol, float pitch)
        {
            if (clip == null || IsMuted || pool.Count == 0) return;
            var s = pool[cursor];
            cursor = (cursor + 1) % pool.Count;
            s.clip = clip;
            s.volume = sfxVolume * vol;
            s.pitch = pitch;
            s.Play();
        }

        public void PlayBounce(bool boosted)
        {
            AudioClip c = boosted ? springBounce : bounce;
            float p = Random.Range(0.94f, 1.08f) * (boosted ? 1.15f : 1f);
            Shot(c, boosted ? 1f : 0.75f, p);
        }

        public void PlayHazard() => Shot(hazard, 1f, 1f);
        public void PlayDeath()  => Shot(death, 0.95f, 1f);
        public void PlayClick()  => Shot(click, 0.6f, 1f);
        public void PlayRecord() => Shot(record, 0.9f, 1f);
        public void PlayStart()  => Shot(start, 0.85f, 1f);
    }
}