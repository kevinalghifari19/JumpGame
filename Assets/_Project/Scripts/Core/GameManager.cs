using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JumpUp.Core
{
    public enum GameState { Ready, Playing, Paused, GameOver }

    /// <summary>
    /// Mesin state murni. TIDAK membaca keyboard sama sekali —
    /// semua input menu dipegang UIManager supaya tidak ada rebutan tombol.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public static event Action<GameState> OnStateChanged;
        public static event Action OnGameStarted;
        public static event Action OnGameOver;
        public static event Action OnGameRestarted;

        [Header("State")]
        [SerializeField] private GameState currentState = GameState.Ready;

        [Header("Configuration")]
        [SerializeField] private int targetFrameRate = 60;

        public GameState State => currentState;
        public bool IsReady    => currentState == GameState.Ready;
        public bool IsPlaying  => currentState == GameState.Playing;
        public bool IsPaused   => currentState == GameState.Paused;
        public bool IsGameOver => currentState == GameState.GameOver;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
            OnStateChanged = null;
            OnGameStarted = null;
            OnGameOver = null;
            OnGameRestarted = null;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            Time.timeScale = 1f;
            Time.fixedDeltaTime = 1f / 60f;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = targetFrameRate;
            currentState = GameState.Ready;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        // Paksa broadcast state awal supaya semua listener sinkron.
        private void Start() => OnStateChanged?.Invoke(currentState);

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus && IsPlaying) SetState(GameState.Paused);
        }

        public void StartGame()
        {
            if (!IsReady) return;
            SetState(GameState.Playing);
            OnGameStarted?.Invoke();
        }

        public void Pause()  { if (IsPlaying) SetState(GameState.Paused); }
        public void Resume() { if (IsPaused)  SetState(GameState.Playing); }

        public void TogglePause()
        {
            if (IsPlaying)     SetState(GameState.Paused);
            else if (IsPaused) SetState(GameState.Playing);
        }

        public void TriggerGameOver()
        {
            if (!IsPlaying) return;
            SetState(GameState.GameOver);
            OnGameOver?.Invoke();
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            OnGameRestarted?.Invoke();

            Scene s = SceneManager.GetActiveScene();
            if (s.buildIndex >= 0) SceneManager.LoadScene(s.buildIndex);
            else if (!string.IsNullOrEmpty(s.name)) SceneManager.LoadScene(s.name);
            else SceneManager.LoadScene("GameScene");
        }

        public void QuitGame()
        {
            Debug.Log("[GameManager] Quit diminta — keluar dari permainan.");
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void SetState(GameState next)
        {
            if (currentState == next) return;
            currentState = next;
            Time.timeScale = next == GameState.Paused ? 0f : 1f;
            OnStateChanged?.Invoke(next);
        }
    }
}