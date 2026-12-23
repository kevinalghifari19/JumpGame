using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using TMPro;
using JumpUp.Core;
using JumpUp.Audio;

namespace JumpUp.UI
{
    /// <summary>
    /// Satu-satunya pemilik input menu.
    ///   Ready    : SPACE = mulai,  Q = keluar
    ///   Playing  : ESC   = pause
    ///   Paused   : SPACE = lanjut, Q = keluar
    ///   GameOver : SPACE = ulang
    ///   Kapan pun: M     = mute / unmute semua audio
    /// </summary>
    [DefaultExecutionOrder(10)]
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Panels")]
        [SerializeField] private GameObject readyPanel;
        [SerializeField] private GameObject inGamePanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject gameOverPanel;

        [Header("Angka (TextMeshPro)")]
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text finalScoreText;

        [Header("Audio (opsional)")]
        [Tooltip("Teks kecil penanda SOUND ON / OFF. Boleh dikosongkan.")]
        [SerializeField] private TMP_Text soundIndicator;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            var module = FindFirstObjectByType<InputSystemUIInputModule>();
            if (module != null) module.AssignDefaultActions();
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void OnEnable()
        {
            GameManager.OnStateChanged += HandleStateChanged;
            ScoreManager.OnScoreUpdated += HandleScoreUpdated;
        }

        private void OnDisable()
        {
            GameManager.OnStateChanged -= HandleStateChanged;
            ScoreManager.OnScoreUpdated -= HandleScoreUpdated;
        }

        private void Start()
        {
            HandleScoreUpdated(ScoreManager.Instance != null ? ScoreManager.Instance.Score : 0);
            HandleStateChanged(GameManager.Instance != null ? GameManager.Instance.State : GameState.Ready);
            RefreshSoundIndicator();
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb == null) return;

            if (kb.mKey.wasPressedThisFrame)
            {
                AudioManager.Instance?.ToggleMute();
                RefreshSoundIndicator();
            }

            var gm = GameManager.Instance;
            if (gm == null) return;

            bool space = kb.spaceKey.wasPressedThisFrame;
            bool q     = kb.qKey.wasPressedThisFrame;
            bool esc   = kb.escapeKey.wasPressedThisFrame;

            switch (gm.State)
            {
                case GameState.Ready:
                    if (space)
                    {
                        AudioManager.Instance?.PlayStart();
                        gm.StartGame();
                    }
                    else if (q) gm.QuitGame();
                    break;

                case GameState.Playing:
                    if (esc) gm.Pause();
                    break;

                case GameState.Paused:
                    if (space) gm.Resume();
                    else if (q) gm.QuitGame();
                    break;

                case GameState.GameOver:
                    if (space) gm.RestartGame();
                    break;
            }
        }

        private void HandleStateChanged(GameState s)
        {
            if (readyPanel != null)    readyPanel.SetActive(s == GameState.Ready);
            if (inGamePanel != null)   inGamePanel.SetActive(s == GameState.Playing);
            if (pausePanel != null)    pausePanel.SetActive(s == GameState.Paused);
            if (gameOverPanel != null) gameOverPanel.SetActive(s == GameState.GameOver);

            if (s == GameState.GameOver) ShowGameOver();
            RefreshSoundIndicator();
        }

        private void HandleScoreUpdated(int score)
        {
            if (scoreText != null) scoreText.text = score.ToString();
        }

        private void ShowGameOver()
        {
            int score = ScoreManager.Instance != null ? ScoreManager.Instance.Score : 0;
            if (finalScoreText != null) finalScoreText.text = score.ToString();
        }

        private void RefreshSoundIndicator()
        {
            if (soundIndicator == null) return;
            bool muted = AudioManager.Instance != null && AudioManager.Instance.IsMuted;
            soundIndicator.text = muted ? "SOUND OFF" : "SOUND ON";
        }
    }
}