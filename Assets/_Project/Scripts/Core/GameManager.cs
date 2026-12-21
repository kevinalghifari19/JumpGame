using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JumpUp.Core
{
    public enum GameState { Ready, Playing, Paused, GameOver }

    [DefaultExecutionOrder(-200)]
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public static event Action<GameState> OnStateChanged;
        public static event Action OnGameStarted;
        public static event Action OnGameOver;

        [SerializeField] private GameState currentState = GameState.Ready;
        public GameState State => currentState;
        public bool IsPlaying  => currentState == GameState.Playing;
        public bool IsPaused   => currentState == GameState.Paused;
        public bool IsGameOver => currentState == GameState.GameOver;
        public bool IsReady    => currentState == GameState.Ready;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
            OnStateChanged = null; OnGameStarted = null; OnGameOver = null;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 1f / 60f;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
            currentState = GameState.Ready;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        // Dipaksa broadcast supaya listener selalu dapat state awal.
        private void Start() => OnStateChanged?.Invoke(currentState);

        private void Update()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            var gp = UnityEngine.InputSystem.Gamepad.current;
            bool pausePressed = (kb != null && (kb.escapeKey.wasPressedThisFrame ||
                                                kb.pKey.wasPressedThisFrame))
                             || (gp != null && gp.startButton.wasPressedThisFrame);
            if (pausePressed && (IsPlaying || IsPaused)) TogglePause();
        }

        private void OnApplicationFocus(bool focus)
        {
            if (!focus && IsPlaying) SetState(GameState.Paused);
        }

        public void StartGame()
        {
            if (!IsReady) return;
            SetState(GameState.Playing);
            OnGameStarted?.Invoke();
        }

        public void TogglePause()
        {
            if (IsPlaying) SetState(GameState.Paused);
            else if (IsPaused) SetState(GameState.Playing);
        }

        public void TriggerGameOver()
        {
            if (IsGameOver || IsReady) return;
            SetState(GameState.GameOver);
            OnGameOver?.Invoke();
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            var s = SceneManager.GetActiveScene();
            if (s.buildIndex >= 0) SceneManager.LoadScene(s.buildIndex);
            else SceneManager.LoadScene(s.name);
        }

        public void QuitGame()
        {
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