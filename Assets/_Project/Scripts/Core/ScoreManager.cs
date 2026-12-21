using System;
using UnityEngine;

namespace JumpUp.Core
{
    public enum ScoreMode { MaxHeight, HighestLanding }

    [DefaultExecutionOrder(-190)]
    public sealed class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }

        public static event Action<int> OnScoreUpdated;
        public static event Action<int> OnRunFinished;

        [Header("Pengukuran")]
        [Tooltip("MaxHeight = puncak lompatan ikut dihitung. HighestLanding = hanya awan yang dipijak.")]
        [SerializeField] private ScoreMode scoreMode = ScoreMode.MaxHeight;
        [Tooltip("Berapa world unit untuk 1 meter. 1 = karakter setinggi 1 meter.")]
        [SerializeField] private float unitsPerMeter = 1f;

        private float startY, highestY, landedY;
        private int score;
        private bool finished;

        public int Score => score;
        public bool Finished => finished;
        public float StartY => startY;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
            OnScoreUpdated = null;
            OnRunFinished = null;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            if (unitsPerMeter < 0.01f) unitsPerMeter = 1f;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void OnEnable() { GameManager.OnGameOver += FinishRun; }
        private void OnDisable() { GameManager.OnGameOver -= FinishRun; }

        public void InitializeStartingHeight(float feetY)
        {
            startY = feetY;
            highestY = feetY;
            landedY = feetY;
            score = 0;
            finished = false;
            OnScoreUpdated?.Invoke(0);
        }

        public void ReportHeight(float feetY)
        {
            if (finished) return;
            if (feetY > highestY) highestY = feetY;
            if (scoreMode == ScoreMode.MaxHeight) Recalculate(highestY);
        }

        public void ReportLanding(float platformTopY)
        {
            if (finished) return;
            if (platformTopY > landedY) landedY = platformTopY;
            if (scoreMode == ScoreMode.HighestLanding) Recalculate(landedY);
        }

        private void Recalculate(float y)
        {
            int s = Mathf.Max(0, Mathf.FloorToInt((y - startY) / unitsPerMeter));
            if (s == score) return;
            score = s;
            OnScoreUpdated?.Invoke(score);
        }

        private void FinishRun()
        {
            if (finished) return;
            finished = true;
            OnRunFinished?.Invoke(score);
        }
    }
}