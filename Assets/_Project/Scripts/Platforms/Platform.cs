using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JumpUp.Player;

namespace JumpUp.Platforms
{
    public enum PlatformType { Normal, Mushroom, Thorn, Moving, Vanishing }

    [DefaultExecutionOrder(-30)]
    public class Platform : MonoBehaviour
    {
        public static readonly List<Platform> Active = new List<Platform>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Active.Clear();

        [Header("Identity")]
        [SerializeField] private PlatformType platformType = PlatformType.Normal;

        [Header("Visual")]
        [SerializeField] private Transform visual;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite[] dentFrames;
        [SerializeField] private float dentFrameTime = 0.055f;
        [SerializeField] private SpriteRenderer trail;

        [Header("Dent Depth")]
        [SerializeField] private float dentDepthNormal = 0.74f;
        [SerializeField] private float dentDepthMushroom = 0.50f;
        [SerializeField] private float dentWidthMushroom = 1.36f;

        [Header("Mushroom")]
        [SerializeField] private float springMultiplier = 1.3f;

        [Header("Vanishing")]
        [SerializeField] private float fadeOutTime = 0.22f;
        [SerializeField] private float hiddenTime = 2.2f;
        [SerializeField] private float fadeInTime = 0.30f;

        [Header("Moving")]
        [SerializeField] private Color movingTint = new Color(0.88f, 0.91f, 1f);
        [SerializeField] private float trailAlpha = 0.24f;

        private enum Phase { Solid, FadingOut, Hidden, FadingIn }

        public PlatformType Type => platformType;
        public bool IsDeadly => platformType == PlatformType.Thorn;
        public bool IsSolid => phase == Phase.Solid || phase == Phase.FadingOut;
        public float BounceMultiplier => platformType == PlatformType.Mushroom ? springMultiplier : 1f;

        // Semua getter membaca collider LANGSUNG. Aman di edit mode, tidak pernah basi.
        private BoxCollider2D Col
        {
            get
            {
                if (col == null) col = GetComponent<BoxCollider2D>();
                return col;
            }
        }

        private float Sx => transform.lossyScale.x;
        private float Sy => transform.lossyScale.y;
        private float OffX => Col != null ? Col.offset.x * Sx : 0f;
        private float OffY => Col != null ? Col.offset.y * Sy : 0f;
        private float ExtX => Col != null ? Col.size.x * 0.5f * Sx : 0.85f;
        private float ExtY => Col != null ? Col.size.y * 0.5f * Sy : 0.17f;

        public float TopY => transform.position.y + OffY + ExtY;
        public float BottomY => transform.position.y + OffY - ExtY;
        public float LeftX => transform.position.x + OffX - ExtX;
        public float RightX => transform.position.x + OffX + ExtX;

        // Rentang X yang disapu platform sejak step sebelumnya (untuk awan Moving).
        public float SweptLeftX => Mathf.Min(prevX, transform.position.x) + OffX - ExtX;
        public float SweptRightX => Mathf.Max(prevX, transform.position.x) + OffX + ExtX;

        private BoxCollider2D col;
        private Vector3 baseScale = Vector3.one;
        private Vector2 visualScale = Vector2.one;
        private Color baseColor = Color.white;
        private Phase phase = Phase.Solid;
        private float baseX, prevX, amplitude, moveSpeed, phaseOffset, moveTimer, currentVelX;
        private Coroutine dentRoutine, vanishRoutine;

        private void Awake()
        {
            if (Col == null)
            {
                col = gameObject.AddComponent<BoxCollider2D>();
                col.size = new Vector2(1.70f, 0.34f);
                col.offset = new Vector2(0f, platformType == PlatformType.Mushroom ? -0.10f : 0.06f);
                Debug.LogWarning($"[Platform] '{name}' tidak punya BoxCollider2D. Ditambahkan otomatis. " +
                                 "Jalankan Jump Up > Doctor agar prefab diperbaiki permanen.");
            }

            PlatformEffector2D eff = GetComponent<PlatformEffector2D>();
            if (eff != null) eff.enabled = false;

            if (visual == null)
            {
                Transform t = transform.Find("Visual");
                visual = t != null ? t : (transform.childCount > 0 ? transform.GetChild(0) : null);
            }
            if (visual != null)
            {
                baseScale = visual.localScale;
                if (spriteRenderer == null) spriteRenderer = visual.GetComponent<SpriteRenderer>();
            }
            if (spriteRenderer != null) baseColor = spriteRenderer.color;
            if (trail != null) trail.gameObject.SetActive(false);
            prevX = transform.position.x;
        }

        private void OnEnable() { if (!Active.Contains(this)) Active.Add(this); }
        private void OnDisable() { Active.Remove(this); }

        public void Configure(PlatformType type, Vector3 position, float amp, float speed)
        {
            platformType = type;
            transform.position = position;
            transform.localScale = Vector3.one;
            prevX = position.x;

            if (dentRoutine != null) { StopCoroutine(dentRoutine); dentRoutine = null; }
            if (vanishRoutine != null) { StopCoroutine(vanishRoutine); vanishRoutine = null; }

            phase = Phase.Solid;
            visualScale = Vector2.one;

            if (visual != null) { visual.localScale = baseScale; visual.localPosition = Vector3.zero; }
            if (spriteRenderer != null)
            {
                spriteRenderer.color = type == PlatformType.Moving ? movingTint : baseColor;
                if (dentFrames != null && dentFrames.Length > 0) spriteRenderer.sprite = dentFrames[0];
            }

            if (Col != null)
            {
                col.isTrigger = true;
                col.usedByEffector = false;
                col.enabled = true;
            }

            baseX = position.x;
            amplitude = type == PlatformType.Moving ? amp : 0f;
            moveSpeed = speed;
            phaseOffset = Random.Range(0f, Mathf.PI * 2f);
            moveTimer = 0f;
            currentVelX = 0f;

            if (trail != null)
            {
                trail.gameObject.SetActive(type == PlatformType.Moving);
                Color tc = spriteRenderer != null ? spriteRenderer.color : Color.white;
                tc.a = trailAlpha;
                trail.color = tc;
            }
            gameObject.SetActive(true);
        }

        private void FixedUpdate()
        {
            prevX = transform.position.x;
            if (amplitude <= 0f) return;
            moveTimer += Time.fixedDeltaTime;
            float t = moveTimer * moveSpeed + phaseOffset;
            currentVelX = Mathf.Cos(t) * amplitude * moveSpeed;
            transform.position = new Vector3(baseX + Mathf.Sin(t) * amplitude,
                                             transform.position.y, transform.position.z);
        }

        private void LateUpdate()
        {
            if (visual != null)
            {
                visualScale = Vector2.Lerp(visualScale, Vector2.one, 16f * Time.deltaTime);
                visual.localScale = new Vector3(baseScale.x * visualScale.x,
                                                baseScale.y * visualScale.y, baseScale.z);
            }
            if (trail != null && trail.gameObject.activeSelf && spriteRenderer != null)
            {
                trail.sprite = spriteRenderer.sprite;
                float dir = currentVelX >= 0f ? -1f : 1f;
                trail.transform.localPosition = new Vector3(dir * 0.34f, 0f, 0.01f);
                trail.transform.localScale = new Vector3(baseScale.x * 1.14f, baseScale.y * 0.9f, 1f);
            }
        }

        public void OnBounced()
        {
            bool deep = platformType == PlatformType.Mushroom;
            visualScale = new Vector2(deep ? dentWidthMushroom : 1.16f,
                                      deep ? dentDepthMushroom : dentDepthNormal);
            if (dentRoutine != null) StopCoroutine(dentRoutine);
            dentRoutine = StartCoroutine(DentRoutine(deep));

            if (platformType == PlatformType.Vanishing)
            {
                if (vanishRoutine != null) StopCoroutine(vanishRoutine);
                vanishRoutine = StartCoroutine(VanishRoutine());
            }
        }

        public void OnDeathTouch()
        {
            visualScale = new Vector2(1.2f, 0.7f);
            if (dentRoutine != null) StopCoroutine(dentRoutine);
            dentRoutine = StartCoroutine(DentRoutine(false));
        }

        private IEnumerator DentRoutine(bool deep)
        {
            if (dentFrames == null || dentFrames.Length < 3) { dentRoutine = null; yield break; }
            float step = deep ? dentFrameTime * 1.5f : dentFrameTime;
            spriteRenderer.sprite = dentFrames[1];
            yield return new WaitForSeconds(step);
            spriteRenderer.sprite = dentFrames[2];
            yield return new WaitForSeconds(step);
            spriteRenderer.sprite = dentFrames[1];
            yield return new WaitForSeconds(step);
            spriteRenderer.sprite = dentFrames[0];
            dentRoutine = null;
        }

        private IEnumerator VanishRoutine()
        {
            phase = Phase.FadingOut;
            yield return new WaitForSeconds(0.09f);
            if (Col != null) col.enabled = false;

            float t = 0f;
            while (t < fadeOutTime)
            {
                t += Time.deltaTime;
                SetAlpha(1f - t / fadeOutTime);
                visualScale = new Vector2(1f + t / fadeOutTime * 0.3f, 1f - t / fadeOutTime * 0.4f);
                yield return null;
            }
            SetAlpha(0f);
            phase = Phase.Hidden;

            yield return new WaitForSeconds(hiddenTime);
            while (PlayerOverlapping()) yield return new WaitForSeconds(0.15f);

            phase = Phase.FadingIn;
            if (Col != null) col.enabled = true;
            t = 0f;
            while (t < fadeInTime)
            {
                t += Time.deltaTime;
                SetAlpha(t / fadeInTime);
                visualScale = new Vector2(1.3f - t / fadeInTime * 0.3f, 0.6f + t / fadeInTime * 0.4f);
                yield return null;
            }
            SetAlpha(1f);
            phase = Phase.Solid;
            vanishRoutine = null;
        }

        private bool PlayerOverlapping()
        {
            var p = PlayerController.Instance;
            if (p == null) return false;
            float feet = p.FeetY;
            float cx = (LeftX + RightX) * 0.5f;
            bool h = Mathf.Abs(p.transform.position.x - cx) < ExtX + 0.30f;
            bool v = feet < TopY + 0.05f && feet + 0.9f > BottomY;
            return h && v;
        }

        private void SetAlpha(float a)
        {
            if (spriteRenderer == null) return;
            Color c = platformType == PlatformType.Moving ? movingTint : baseColor;
            c.a = a;
            spriteRenderer.color = c;
        }

        // ── Diagnostik: aman dipanggil di edit mode maupun Prefab Mode ──
        [ContextMenu("Log Landing Rect")]
        public void LogRect()
        {
            BoxCollider2D c = Col;
            if (c == null)
            {
                Debug.LogError($"[Platform] '{name}' TIDAK punya BoxCollider2D di root. " +
                               "Ini penyebab platform tertembus. Jalankan Jump Up > Doctor.");
                return;
            }
            Debug.Log($"[Platform] {name} type={platformType} root={transform.position} " +
                      $"size={c.size} offset={c.offset} scale={transform.lossyScale} " +
                      $"isTrigger={c.isTrigger} | TopY={TopY:F3} BottomY={BottomY:F3} " +
                      $"LeftX={LeftX:F3} RightX={RightX:F3} width={(RightX - LeftX):F3}");
        }

        [ContextMenu("Fix Components Now")]
        public void FixComponentsNow()
        {
            if (Col == null)
            {
                col = gameObject.AddComponent<BoxCollider2D>();
                col.size = new Vector2(1.70f, 0.34f);
                col.offset = new Vector2(0f, platformType == PlatformType.Mushroom ? -0.10f : 0.06f);
            }
            col.isTrigger = true;
            col.usedByEffector = false;
            PlatformEffector2D eff = GetComponent<PlatformEffector2D>();
            if (eff != null)
            {
                if (Application.isPlaying) Destroy(eff);
                else DestroyImmediate(eff);
            }
            Debug.Log($"[Platform] '{name}' diperbaiki. Collider ada, effector dihapus.");
        }

        private void OnDrawGizmos()
        {
            BoxCollider2D c = Col;
            if (c == null) return;
            Vector3 s = transform.lossyScale;
            Vector3 center = transform.position + new Vector3(c.offset.x * s.x, c.offset.y * s.y, 0f);
            Vector3 size = new Vector3(c.size.x * s.x, c.size.y * s.y, 0f);
            Gizmos.color = platformType == PlatformType.Thorn
                ? new Color(1f, 0.3f, 0.3f, 0.9f) : new Color(0.3f, 1f, 0.5f, 0.9f);
            Gizmos.DrawWireCube(center, size);
            Gizmos.color = Color.yellow;
            float y = center.y + size.y * 0.5f;
            Gizmos.DrawLine(new Vector3(center.x - size.x * 0.5f, y, 0f),
                            new Vector3(center.x + size.x * 0.5f, y, 0f));
        }
    }
}