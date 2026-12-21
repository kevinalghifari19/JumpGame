using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using TMPro;
using JumpUp.Core;
using JumpUp.Audio;

namespace JumpUp.UI
{
    [DefaultExecutionOrder(10)]
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Panels")]
        [SerializeField] private GameObject readyPanel;
        [SerializeField] private GameObject inGamePanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject pausePanel;

        [Header("Skor Berjalan")]
        [SerializeField] private TMP_Text scoreTextTMP;
        [SerializeField] private Text scoreTextLegacy;

        [Header("Skor Akhir")]
        [SerializeField] private TMP_Text finalScoreTextTMP;
        [SerializeField] private Text finalScoreTextLegacy;
        [SerializeField] private Button restartButton;

        [Header("Tombol Opsional")]
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button pauseRestartButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Button muteButton;
        [SerializeField] private TMP_Text muteLabelTMP;
        [SerializeField] private Text muteLabelLegacy;

        [Header("Format")]
        [SerializeField] private string unitLabel = "m";
        [SerializeField] private string finalPrefix = "SCORE: ";
        [SerializeField] private TMP_Text promptTMP;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            var module = FindFirstObjectByType<InputSystemUIInputModule>();
            if (module != null) module.AssignDefaultActions();

            Bind(restartButton, () => GameManager.Instance?.RestartGame());
            Bind(pauseButton, () => GameManager.Instance?.TogglePause());
            Bind(resumeButton, () => GameManager.Instance?.TogglePause());
            Bind(pauseRestartButton, () => GameManager.Instance?.RestartGame());
            Bind(quitButton, () => GameManager.Instance?.QuitGame());
            Bind(muteButton, () =>
            {
                AudioManager.Instance?.ToggleMute();
                RefreshMuteLabel();
            });
        }

        private void Bind(Button b, System.Action action)
        {
            if (b == null) return;
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(() =>
            {
                AudioManager.Instance?.PlayClick();
                action();
            });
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
            RefreshMuteLabel();
            HandleStateChanged(GameManager.Instance != null
                ? GameManager.Instance.State : GameState.Ready);
            if (promptTMP != null) StartCoroutine(PromptPulse());
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            var kb = Keyboard.current;
            if (gm == null || kb == null) return;

            if (gm.IsGameOver &&
                (kb.rKey.wasPressedThisFrame ||
                 kb.spaceKey.wasPressedThisFrame ||
                 kb.enterKey.wasPressedThisFrame ||
                 kb.numpadEnterKey.wasPressedThisFrame))
            {
                gm.RestartGame();
            }
        }

        private void HandleStateChanged(GameState state)
        {
            if (readyPanel != null) readyPanel.SetActive(state == GameState.Ready);
            if (inGamePanel != null)
                inGamePanel.SetActive(state == GameState.Playing ||
                                      state == GameState.Paused ||
                                      state == GameState.GameOver);
            if (pausePanel != null) pausePanel.SetActive(state == GameState.Paused);
            if (gameOverPanel != null) gameOverPanel.SetActive(state == GameState.GameOver);

            if (state == GameState.GameOver) ShowGameOver();
        }

        private void HandleScoreUpdated(int score)
        {
            string s = score.ToString("N0");
            if (scoreTextTMP != null) scoreTextTMP.text = s;
            if (scoreTextLegacy != null) scoreTextLegacy.text = s;
        }

        private void ShowGameOver()
        {
            int score = ScoreManager.Instance != null ? ScoreManager.Instance.Score : 0;
            string text = finalPrefix + score.ToString("N0") + " " + unitLabel;
            if (finalScoreTextTMP != null) finalScoreTextTMP.text = text;
            if (finalScoreTextLegacy != null) finalScoreTextLegacy.text = text;
        }

        private IEnumerator PromptPulse()
        {
            while (true)
            {
                if (promptTMP != null && readyPanel != null && readyPanel.activeSelf)
                {
                    float a = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 3.2f);
                    Color c = promptTMP.color; c.a = a; promptTMP.color = c;
                }
                yield return null;
            }
        }

        private void RefreshMuteLabel()
        {
            bool muted = AudioManager.Instance != null && AudioManager.Instance.IsMuted;
            string label = muted ? "SOUND OFF" : "SOUND ON";
            if (muteLabelTMP != null) muteLabelTMP.text = label;
            if (muteLabelLegacy != null) muteLabelLegacy.text = label;
        }

        public void OnRestartButtonClicked()
        {
            Time.timeScale = 1f;
            if (GameManager.Instance != null) GameManager.Instance.RestartGame();
        }
    }
}