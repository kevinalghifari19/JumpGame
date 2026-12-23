using UnityEngine;

namespace JumpUp.UI
{
    /// <summary>
    /// Animasi hilang-timbul (fade in/out) untuk teks gambar.
    /// Pakai unscaledTime supaya tetap berkedip saat game di-pause.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class UIBlink : MonoBehaviour
    {
        [Tooltip("Alpha terendah saat 'hilang'.")]
        [Range(0f, 1f)][SerializeField] private float minAlpha = 0.15f;
        [Tooltip("Alpha tertinggi saat 'timbul'.")]
        [Range(0f, 1f)][SerializeField] private float maxAlpha = 1f;
        [Tooltip("Kecepatan kedip (radian/detik). 2.5 ≈ satu siklus per 2.5 detik.")]
        [SerializeField] private float speed = 2.5f;

        private CanvasGroup cg;

        private void Awake()
        {
            cg = GetComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            cg.interactable = false;
        }

        private void Update()
        {
            float t = (Mathf.Sin(Time.unscaledTime * speed) + 1f) * 0.5f;
            cg.alpha = Mathf.Lerp(minAlpha, maxAlpha, t);
        }
    }
}