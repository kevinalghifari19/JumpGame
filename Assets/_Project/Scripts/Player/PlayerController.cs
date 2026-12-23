using UnityEngine;
using UnityEngine.InputSystem;
using JumpUp.Core;
using JumpUp.Platforms;
using JumpUp.CameraSystem;
using JumpUp.Audio;

namespace JumpUp.Player
{
    [DefaultExecutionOrder(-20)]
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { get; private set; }

        [Header("Bounce")]
        [SerializeField] private float bounceVelocity = 20f;
        [SerializeField] private float gravityScale = 4.2f;

        [Header("Steering")]
        [SerializeField] private float maxSpeed = 12.5f;
        [SerializeField] private float acceleration = 80f;
        [SerializeField] private float deceleration = 120f;
        [SerializeField] private float turnBoost = 1.8f;

        [Header("Tembok Layar")]
        [Tooltip("Jarak sisa antara collider player dan tepi viewport.")]
        [SerializeField] private float wallSkin = 0.02f;
        [Tooltip("Squash visual saat membentur tembok. 1 = tanpa efek.")]
        [Range(0.5f, 1f)][SerializeField] private float wallSquashX = 0.80f;

        [Header("Visual")]
        [SerializeField] private Transform visual;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite[] idleFrames;
        [SerializeField] private Sprite[] jumpFrames;
        [SerializeField] private float idleFps = 6f;
        [SerializeField] private float jumpFps = 14f;
        [SerializeField] private float maxTilt = 12f;
        [SerializeField] private float tiltLerp = 14f;
        [SerializeField] private float scaleLerp = 13f;

        [Header("Camera Feedback")]
        [SerializeField] private float thornShake = 0.34f;

        [Header("Landing")]
        [SerializeField] private float landTolerance = 0.05f;
        [SerializeField] private float edgeGrace = 0.10f;
        [SerializeField] private bool debugLog = false;

        public float Gravity => Mathf.Abs(Physics2D.gravity.y) * gravityScale;
        public float MaxJumpHeight => bounceVelocity * bounceVelocity / (2f * Gravity);
        public float MaxSpeed => maxSpeed;
        public float Acceleration => acceleration;
        public float FeetY => rb.position.y + FeetOffset;

        private float FeetOffset => (col.offset.y - col.size.y * 0.5f) * transform.lossyScale.y;
        private float HalfW => col.size.x * 0.5f * transform.lossyScale.x;
        private float BodyH => col.size.y * transform.lossyScale.y;

        private Rigidbody2D rb;
        private BoxCollider2D col;
        private float inputX, facing = 1f, animTimer, prevFeet, prevX;
        private Vector2 visualScale = Vector2.one;
        private bool dead;
        private int frameIndex, wallSide;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;

        private void Awake()
        {
            Instance = this;
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<BoxCollider2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = gravityScale;
            rb.linearDamping = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            if (visual == null)
            {
                Transform t = transform.Find("Visual");
                visual = t != null ? t : (transform.childCount > 0 ? transform.GetChild(0) : null);
            }
            if (spriteRenderer == null && visual != null)
                spriteRenderer = visual.GetComponent<SpriteRenderer>();

            Platform stray = GetComponent<Platform>();
            if (stray != null)
            {
                Debug.LogError("[Player] Ada komponen Platform di Player! Hapus komponen itu.");
                stray.enabled = false;
            }
            PlatformEffector2D strayEff = GetComponent<PlatformEffector2D>();
            if (strayEff != null)
            {
                Debug.LogError("[Player] Ada PlatformEffector2D di Player! Hapus komponen itu.");
                strayEff.enabled = false;
            }
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void OnEnable()
        {
            GameManager.OnGameStarted += HandleStart;
            GameManager.OnGameOver += HandleDeath;
        }

        private void OnDisable()
        {
            GameManager.OnGameStarted -= HandleStart;
            GameManager.OnGameOver -= HandleDeath;
        }

        private void Start()
        {
            prevFeet = FeetY;
            prevX = rb.position.x;
            ScoreManager.Instance?.InitializeStartingHeight(FeetY);
            CameraFollow.Instance?.NotifyLanding(FeetY);
        }

        public float AirTimeToHeight(float h)
        {
            float disc = bounceVelocity * bounceVelocity - 2f * Gravity * h;
            return disc < 0f ? -1f : (bounceVelocity + Mathf.Sqrt(disc)) / Gravity;
        }

        private void HandleStart()
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            prevFeet = FeetY;
            prevX = rb.position.x;
            Bounce(1f, BounceSound.Normal);
        }

        private void Update()
        {
            ReadInput();
            UpdateVisuals();
            UpdateAnimation();
        }

        // HANYA membaca gerak. Tidak ada start/restart/quit di sini.
        private void ReadInput()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsPlaying || dead) { inputX = 0f; return; }

            var kb = Keyboard.current;
            var gp = Gamepad.current;
            float x = 0f;

            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)  x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
            }
            if (gp != null)
            {
                float gx = gp.leftStick.ReadValue().x;
                if (Mathf.Abs(gx) > 0.2f) x = gx;
            }
            inputX = Mathf.Clamp(x, -1f, 1f);
        }

        private void FixedUpdate()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsPlaying || dead)
            {
                prevFeet = FeetY;
                prevX = rb.position.x;
                return;
            }

            Vector2 v = rb.linearVelocity;
            float target = inputX * maxSpeed;
            float rate = Mathf.Abs(inputX) > 0.01f ? acceleration : deceleration;
            if (Mathf.Abs(v.x) > 0.1f && Mathf.Abs(inputX) > 0.01f &&
                Mathf.Sign(inputX) != Mathf.Sign(v.x)) rate *= turnBoost;
            v.x = Mathf.MoveTowards(v.x, target, rate * Time.fixedDeltaTime);
            rb.linearVelocity = v;

            ClampToWalls();
            SweepPlatforms(prevFeet, FeetY, prevX, rb.position.x);
            prevFeet = FeetY;
            prevX = rb.position.x;

            ScoreManager.Instance?.ReportHeight(FeetY);
        }

        // Tembok kiri & kanan. Pemain berhenti di tepi viewport, tidak menembus.
        private void ClampToWalls()
        {
            var cam = CameraFollow.Instance;
            if (cam == null) return;

            float halfW = HalfW;
            float min = cam.LeftBoundX + halfW + wallSkin;
            float max = cam.RightBoundX - halfW - wallSkin;
            if (max < min) { float mid = (min + max) * 0.5f; min = mid; max = mid; }

            Vector2 p = rb.position;
            if (p.x >= min && p.x <= max) { wallSide = 0; return; }

            int side = p.x < min ? -1 : 1;

            Vector2 v = rb.linearVelocity;
            if ((side < 0 && v.x < 0f) || (side > 0 && v.x > 0f)) v.x = 0f;
            rb.linearVelocity = v;

            p.x = side < 0 ? min : max;
            rb.position = p;

            if (wallSide != side)
            {
                wallSide = side;
                visualScale = new Vector2(wallSquashX, 2f - wallSquashX);
                if (debugLog) Debug.Log($"[Wall] membentur sisi {(side < 0 ? "kiri" : "kanan")} di x={p.x:F2}");
            }
        }

        private void SweepPlatforms(float fromFeet, float toFeet, float fromX, float toX)
        {
            if (dead) return;

            float halfW = HalfW + edgeGrace;
            float bodyH = BodyH;
            float pLoX = Mathf.Min(fromX, toX) - halfW;
            float pHiX = Mathf.Max(fromX, toX) + halfW;
            float loY = Mathf.Min(fromFeet, toFeet);
            float hiY = Mathf.Max(fromFeet, toFeet) + bodyH;
            bool falling = rb.linearVelocity.y <= 0.01f;

            Platform land = null;
            float landTop = float.NegativeInfinity;

            for (int i = 0; i < Platform.Active.Count; i++)
            {
                Platform p = Platform.Active[i];
                if (p == null) continue;

                bool hOverlap = pHiX >= p.SweptLeftX && pLoX <= p.SweptRightX;

                if (p.IsDeadly)
                {
                    if (!hOverlap) continue;
                    if (hiY >= p.BottomY && loY <= p.TopY) { KillByThorn(p); return; }
                    continue;
                }

                if (!falling) continue;

                float top = p.TopY;
                bool vCross = fromFeet >= top - landTolerance && toFeet <= top;
                if (!vCross) continue;

                if (!hOverlap)
                {
                    if (debugLog)
                        Debug.Log($"[Miss-X] {p.name} type={p.Type} top={top:F3} " +
                                  $"playerX=[{pLoX:F2},{pHiX:F2}] platX=[{p.SweptLeftX:F2},{p.SweptRightX:F2}]");
                    continue;
                }
                if (!p.IsSolid)
                {
                    if (debugLog)
                        Debug.Log($"[Miss-Solid] {p.name} type={p.Type} top={top:F3} sedang Hidden");
                    continue;
                }
                if (top > landTop) { landTop = top; land = p; }
            }

            if (land != null) LandOn(land, landTop, fromFeet, toFeet);
        }

        private void LandOn(Platform p, float top, float fromFeet, float toFeet)
        {
            Vector2 pos = rb.position;
            pos.y = top - FeetOffset;
            rb.position = pos;
            prevFeet = FeetY;

            CameraFollow.Instance?.NotifyLanding(top);
            ScoreManager.Instance?.ReportLanding(top);
            Bounce(p.BounceMultiplier, ToBounceSound(p.Type));
            p.OnBounced();

            if (debugLog)
                Debug.Log($"[Land] {p.name} type={p.Type} top={top:F3} " +
                          $"from={fromFeet:F3} to={toFeet:F3} mult={p.BounceMultiplier:F2}");
        }

        private static BounceSound ToBounceSound(PlatformType t)
        {
            switch (t)
            {
                case PlatformType.Mushroom:  return BounceSound.Mushroom;
                case PlatformType.Moving:    return BounceSound.Moving;
                case PlatformType.Vanishing: return BounceSound.Vanishing;
                default:                     return BounceSound.Normal;
            }
        }

        private void KillByThorn(Platform p)
        {
            if (dead) return;
            p.OnDeathTouch();
            AudioManager.Instance?.PlayHazard();
            CameraFollow.Instance?.AddShake(thornShake);
            GameManager.Instance?.TriggerGameOver();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsPlaying || dead) return;
            var plat = other.GetComponentInParent<Platform>();
            if (plat != null && plat.IsDeadly) KillByThorn(plat);
        }

        private void Bounce(float mult, BounceSound sound)
        {
            Vector2 v = rb.linearVelocity;
            v.y = bounceVelocity * mult;
            rb.linearVelocity = v;
            visualScale = new Vector2(0.78f, 1.28f);
            frameIndex = 0;
            animTimer = 0f;
            AudioManager.Instance?.PlayBounce(sound);
        }

        private void UpdateVisuals()
        {
            if (visual == null) return;
            if (Mathf.Abs(inputX) > 0.05f) facing = Mathf.Sign(inputX);
            if (spriteRenderer != null) spriteRenderer.flipX = facing < 0f;

            visual.localRotation = Quaternion.Slerp(visual.localRotation,
                Quaternion.Euler(0f, 0f, -inputX * maxTilt), tiltLerp * Time.deltaTime);
            visualScale = Vector2.Lerp(visualScale, Vector2.one, scaleLerp * Time.deltaTime);
            visual.localScale = visualScale;
        }

        private void UpdateAnimation()
        {
            if (spriteRenderer == null || dead) return;
            bool airborne = rb.bodyType == RigidbodyType2D.Dynamic;
            bool rising = airborne && rb.linearVelocity.y > 0.5f;

            Sprite[] set = (airborne && jumpFrames != null && jumpFrames.Length > 0)
                ? jumpFrames : idleFrames;
            if (set == null || set.Length == 0) return;

            if (airborne && rising)
            {
                animTimer += Time.deltaTime;
                float step = 1f / Mathf.Max(1f, jumpFps);
                while (animTimer >= step)
                {
                    animTimer -= step;
                    frameIndex = Mathf.Min(frameIndex + 1, set.Length - 1);
                }
            }
            else if (airborne)
            {
                frameIndex = set.Length - 1;
            }
            else
            {
                animTimer += Time.deltaTime;
                float step = 1f / Mathf.Max(1f, idleFps);
                while (animTimer >= step)
                {
                    animTimer -= step;
                    frameIndex = (frameIndex + 1) % set.Length;
                }
            }
            spriteRenderer.sprite = set[Mathf.Clamp(frameIndex, 0, set.Length - 1)];
        }

        private void HandleDeath()
        {
            if (dead) return;
            dead = true;
            inputX = 0f;
            col.enabled = false;
            rb.linearVelocity = new Vector2(0f, 6f);
            rb.gravityScale = 2.2f;
            AudioManager.Instance?.PlayDeath();
            StartCoroutine(DeathFade());
        }

        private System.Collections.IEnumerator DeathFade()
        {
            float t = 0f;
            Color baseCol = spriteRenderer != null ? spriteRenderer.color : Color.white;
            while (t < 0.7f)
            {
                t += Time.deltaTime;
                if (spriteRenderer != null)
                {
                    Color c = Color.Lerp(baseCol, new Color(1f, 0.45f, 0.35f), t / 0.7f);
                    c.a = 1f - t / 0.7f;
                    spriteRenderer.color = c;
                }
                if (visual != null)
                    visual.localRotation *= Quaternion.Euler(0f, 0f, 240f * Time.deltaTime);
                yield return null;
            }
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
        }
    }
}