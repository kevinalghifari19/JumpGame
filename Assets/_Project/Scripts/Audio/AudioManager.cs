using System.Collections.Generic;
using UnityEngine;
using JumpUp.Core;

namespace JumpUp.Audio
{
    /// <summary>
    /// Jenis awan yang dipijak, dipakai untuk memilih SFX lompat.
    /// Sengaja didefinisikan di sini agar AudioManager tidak bergantung ke namespace Platforms.
    /// </summary>
    public enum BounceSound { Normal, Mushroom, Moving, Vanishing }

    /// <summary>
    /// BGM loop kontinu + pool SFX 2D.
    /// Harus berada di GameObject SENDIRI (bukan [Managers]) karena memakai DontDestroyOnLoad.
    /// </summary>
    [DefaultExecutionOrder(-150)]
    public sealed class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
        private const string MuteKey = "JUMP_UP_MUTED";

        [Header("Penempatan")]
        [Tooltip("BGM terus berjalan melewati retry. Wajib GameObject sendiri, bukan [Managers].")]
        [SerializeField] private bool persistAcrossScenes = true;

        [Header("Master")]
        [Range(0f, 1f)][SerializeField] private float masterVolume = 1f;

        [Header("BGM")]
        [SerializeField] private AudioClip bgm;
        [Range(0f, 1f)][SerializeField] private float bgmVolume = 0.35f;
        [Tooltip("Kecepatan transisi volume BGM saat pause / game over.")]
        [SerializeField] private float bgmFadeSpeed = 2.5f;
        [Range(0f, 1f)][SerializeField] private float pausedDuck = 0.35f;
        [Range(0f, 1f)][SerializeField] private float gameOverDuck = 0.55f;

        [Header("SFX - Lompat Awan")]
        [SerializeField] private AudioClip bounceNormal;
        [SerializeField] private AudioClip bounceMushroom;
        [SerializeField] private AudioClip bounceMoving;
        [SerializeField] private AudioClip bounceVanishing;
        [Tooltip("Dipakai kalau slot di atas kosong. Boleh isi satu suara untuk semua awan.")]
        [SerializeField] private AudioClip bounceFallback;

        [Header("SFX - Lainnya")]
        [SerializeField] private AudioClip thornHit;
        [SerializeField] private AudioClip deathFall;
        [SerializeField] private AudioClip gameStart;
        [SerializeField] private AudioClip uiClick;

        [Header("SFX Mix")]
        [Range(0f, 1f)][SerializeField] private float sfxVolume = 0.75f;
        [SerializeField] private int voices = 8;
        [SerializeField] private Vector2 bouncePitchRange = new Vector2(0.96f, 1.06f);

        private AudioSource bgmSource;
        private readonly List<AudioSource> pool = new List<AudioSource>();
        private int cursor;
        private float bgmLevel;
        private float lastThornTime = -10f;

        public bool IsMuted { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            if (persistAcrossScenes) DontDestroyOnLoad(gameObject);

            IsMuted = PlayerPrefs.GetInt(MuteKey, 0) == 1;

            bgmSource = GetComponent<AudioSource>();
            if (bgmSource == null) bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.playOnAwake = false;
            bgmSource.loop = true;
            bgmSource.spatialBlend = 0f;
            bgmSource.dopplerLevel = 0f;
            bgmSource.priority = 32;
            bgmSource.clip = bgm;
            bgmSource.volume = 0f;

            int count = Mathf.Max(1, voices);
            for (int i = 0; i < count; i++)
            {
                AudioSource s = gameObject.AddComponent<AudioSource>();
                s.playOnAwake = false;
                s.loop = false;
                s.spatialBlend = 0f;
                s.dopplerLevel = 0f;
                s.priority = 128;
                pool.Add(s);
            }

            ApplyMute();
            if (bgm != null) bgmSource.Play();
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Update()
        {
            // unscaledDeltaTime: transisi tetap jalan walau timeScale = 0 saat pause.
            float target = 1f;
            GameManager gm = GameManager.Instance;
            if (gm != null)
            {
                if (gm.IsPaused) target = pausedDuck;
                else if (gm.IsGameOver) target = gameOverDuck;
            }

            bgmLevel = Mathf.MoveTowards(bgmLevel, target, bgmFadeSpeed * Time.unscaledDeltaTime);

            if (bgmSource != null)
                bgmSource.volume = IsMuted ? 0f : bgmVolume * masterVolume * bgmLevel;
        }

        public void ToggleMute()
        {
            IsMuted = !IsMuted;
            PlayerPrefs.SetInt(MuteKey, IsMuted ? 1 : 0);
            PlayerPrefs.Save();
            ApplyMute();
        }

        private void ApplyMute()
        {
            if (bgmSource != null) bgmSource.mute = IsMuted;
            for (int i = 0; i < pool.Count; i++)
                if (pool[i] != null) pool[i].mute = IsMuted;
        }

        private void Shot(AudioClip clip, float volume, float pitch)
        {
            if (clip == null || IsMuted || pool.Count == 0) return;

            AudioSource s = pool[cursor];
            cursor = (cursor + 1) % pool.Count;
            if (s == null) return;

            s.clip = clip;
            s.volume = Mathf.Clamp01(sfxVolume * masterVolume * volume);
            s.pitch = Mathf.Clamp(pitch, 0.5f, 2f);
            s.spatialBlend = 0f;
            s.Play();
        }

        public void PlayBounce(BounceSound sound)
        {
            AudioClip clip;
            float vol, pitchMul;

            switch (sound)
            {
                case BounceSound.Mushroom:
                    clip = bounceMushroom; vol = 1f; pitchMul = 1.12f; break;
                case BounceSound.Moving:
                    clip = bounceMoving; vol = 0.88f; pitchMul = 1.03f; break;
                case BounceSound.Vanishing:
                    clip = bounceVanishing; vol = 0.80f; pitchMul = 0.94f; break;
                default:
                    clip = bounceNormal; vol = 0.85f; pitchMul = 1f; break;
            }

            if (clip == null) clip = bounceFallback;
            if (clip == null) clip = bounceNormal;

            float pitch = Random.Range(bouncePitchRange.x, bouncePitchRange.y) * pitchMul;
            Shot(clip, vol, pitch);
        }

        // Overload kompatibilitas untuk panggilan lama.
        public void PlayBounce(bool boosted)
            => PlayBounce(boosted ? BounceSound.Mushroom : BounceSound.Normal);

        public void PlayThornHit()
        {
            lastThornTime = Time.unscaledTime;
            Shot(thornHit, 1f, Random.Range(0.97f, 1.03f));
        }

        // Alias nama lama — PlayerController.KillByThorn tidak perlu diubah.
        public void PlayHazard() => PlayThornHit();

        public void PlayDeath()
        {
            // Kalau baru kena duri, suara impact tetap dominan.
            bool rightAfterThorn = Time.unscaledTime - lastThornTime < 0.3f;
            Shot(deathFall, rightAfterThorn ? 0.45f : 0.9f, rightAfterThorn ? 0.92f : 1f);
        }

        public void PlayStart() => Shot(gameStart, 0.9f, 1f);
        public void PlayClick() => Shot(uiClick, 0.6f, 1f);
        public void PlayRecord() => Shot(uiClick, 0.7f, 1.1f);
    }
}