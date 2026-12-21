using UnityEngine;
using JumpUp.Core;
using JumpUp.Player;

namespace JumpUp.CameraSystem
{
    [RequireComponent(typeof(Camera))]
    [DefaultExecutionOrder(-50)]
    public class CameraFollow : MonoBehaviour
    {
        public static CameraFollow Instance { get; private set; }

        [Header("Framing")]
        [SerializeField] private float verticalOffset = 2.0f;
        [Tooltip("Waktu penghalusan. Lebih besar = lebih mengalir, lebih lambat.")]
        [SerializeField] private float smoothTime = 0.28f;
        [Tooltip("Batas kecepatan kamera (unit/detik). Mencegah lompatan mendadak.")]
        [SerializeField] private float maxCameraSpeed = 14f;
        [Tooltip("Bagian kenaikan player di atas floor yang diikuti kamera.")]
        [Range(0f, 1f)][SerializeField] private float ascentFollow = 0.45f;
        [Tooltip("Jarak minimum awan pijakan tertinggi di atas tepi bawah layar.")]
        [SerializeField] private float minCloudVisibleMargin = 1.0f;
        [SerializeField] private float deathMargin = 0.9f;

        [Header("Shake")]
        [SerializeField] private float shakeDecay = 6f;

        public float HalfHeight => GameViewport.OrthoSize;
        public float HalfWidth => HalfHeight * GameViewport.TargetAspect;
        public float CamY => camY;
        public float LeftBoundX => -HalfWidth;
        public float RightBoundX => HalfWidth;
        public float TopBoundY => camY + HalfHeight;
        public float BottomBoundY => camY - HalfHeight;
        public float DeathY => landingFloor - HalfHeight - deathMargin;

        private Transform target;
        private float camY, landingFloor, velY, shake;
        private bool initialized;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;

        private void Awake()
        {
            Instance = this;
            camY = transform.position.y;
            landingFloor = camY;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Start()
        {
            var p = PlayerController.Instance;
            if (p != null)
            {
                target = p.transform;
                landingFloor = p.FeetY + verticalOffset;
                camY = landingFloor;
                velY = 0f;
                initialized = true;
            }
        }

        public void NotifyLanding(float platformTopY)
        {
            float f = platformTopY + verticalOffset;
            if (f > landingFloor) landingFloor = f;
            if (!initialized)
            {
                initialized = true;
                camY = landingFloor;
                velY = 0f;
            }
        }

        public void AddShake(float amount) => shake = Mathf.Min(0.55f, shake + amount);

        private void LateUpdate()
        {
            var p = PlayerController.Instance;
            if (p == null) return;
            if (target == null) target = p.transform;

            var gm = GameManager.Instance;
            if (gm != null && (gm.IsPlaying || gm.IsReady))
            {
                float live = p.FeetY + verticalOffset;
                float excess = Mathf.Max(0f, live - landingFloor);

                // Batas atas: awan pijakan tertinggi tidak boleh keluar dari bawah layar.
                float headroom = Mathf.Max(0f, HalfHeight - verticalOffset - minCloudVisibleMargin);
                float goal = landingFloor + Mathf.Min(excess * ascentFollow, headroom);

                // Satu-satunya penggerak kamera. Tanpa clamp, tanpa teleport.
                camY = Mathf.SmoothDamp(camY, goal, ref velY, smoothTime,
                                        maxCameraSpeed, Time.deltaTime);
            }

            shake = Mathf.Lerp(shake, 0f, shakeDecay * Time.deltaTime);
            float sx = Random.Range(-1f, 1f) * shake;
            float sy = Random.Range(-1f, 1f) * shake;
            transform.position = new Vector3(sx, camY + sy, -10f);

            if (gm != null && gm.IsPlaying && p.FeetY < DeathY) gm.TriggerGameOver();
        }

        private void OnDrawGizmosSelected()
        {
            float hh = GameViewport.OrthoSize, hw = hh * GameViewport.TargetAspect;
            float y = landingFloor - hh - deathMargin;
            Gizmos.color = Color.red;
            Gizmos.DrawLine(new Vector3(-hw, y, 0f), new Vector3(hw, y, 0f));
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(new Vector3(0f, camY, 0f), new Vector3(hw * 2f, hh * 2f, 0f));
        }
    }
}