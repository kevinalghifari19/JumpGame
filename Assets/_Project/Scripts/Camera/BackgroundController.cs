using UnityEngine;
using JumpUp.Player;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace JumpUp.CameraSystem
{
    public enum BackgroundMode { Locked, Scroll, Mirror }

    [ExecuteAlways]
    [DefaultExecutionOrder(20)]
    [RequireComponent(typeof(SpriteRenderer))]
    public class BackgroundController : MonoBehaviour
    {
        [Header("Sprite")]
        [SerializeField] private Sprite backgroundSprite;

        [Header("Mode")]
        [SerializeField] private BackgroundMode mode = BackgroundMode.Mirror;
        [Range(0f, 1f)][SerializeField] private float parallax = 0.3f;
        [Tooltip("Pengali ukuran DI ATAS skala otomatis. Ini knob untuk mengatur besar, bukan Transform.")]
        [Range(0.5f, 3f)][SerializeField] private float scaleMultiplier = 1f;
        [SerializeField] private float coverMargin = 1.0f;
        [SerializeField] private int sortingOrder = -100;
        [SerializeField] private float backgroundZ = 10f;

        [Header("Altitude Mood")]
        [SerializeField] private bool useAltitudeMood = true;
        [SerializeField] private float duskStart = 35f;
        [SerializeField] private float nightFull = 150f;
        [SerializeField] private Color duskTint = new Color(0.70f, 0.60f, 0.88f);
        [SerializeField] private Color nightTint = new Color(0.36f, 0.34f, 0.64f);

        [Header("Editor")]
        [SerializeField] private bool previewInEditMode = true;

        private const string TileBName = "BG_TileB";

        private SpriteRenderer rootSr, tileBSr;
        private Transform tileBTr;
        private Camera cam;
        private float startCamY, startY;
        private bool anchored;

        private void OnEnable()
        {
            anchored = false;
            PurgeSavedTiles();
#if UNITY_EDITOR
            EditorApplication.update -= EditorTick;
            EditorApplication.update += EditorTick;
#endif
        }

        private void OnDisable()
        {
#if UNITY_EDITOR
            EditorApplication.update -= EditorTick;
#endif
            PurgeSavedTiles();
        }

        private void LateUpdate() => Tick();

#if UNITY_EDITOR
        private void EditorTick()
        {
            if (Application.isPlaying) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            Tick();
        }
#endif

        // Tile tidak boleh tersimpan di scene — sumber bug "habis restart jadi besar".
        private void PurgeSavedTiles()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Transform ch = transform.GetChild(i);
                if (ch.name != TileBName) continue;
                if (Application.isPlaying) Destroy(ch.gameObject);
                else DestroyImmediate(ch.gameObject);
            }
            tileBTr = null;
            tileBSr = null;
        }

        [ContextMenu("Rebuild Tiles")]
        public void RebuildTiles()
        {
            PurgeSavedTiles();
            anchored = false;
            Tick();
        }

        [ContextMenu("Log Background Diagnostics")]
        public void LogDiagnostics()
        {
            Sprite s = backgroundSprite != null ? backgroundSprite
                     : (rootSr != null ? rootSr.sprite : null);
            if (s == null) { Debug.LogWarning("[Background] Sprite belum di-assign."); return; }

            float hh = Camera.main != null ? Camera.main.orthographicSize : 5.625f;
            float viewH = hh * 2f, viewW = viewH * GameViewport.TargetAspect;
            Vector2 sz = s.bounds.size;
            float scale = Mathf.Max(viewW / sz.x, viewH / sz.y) * Mathf.Max(1f, coverMargin) * scaleMultiplier;

            Debug.Log($"[Background] sprite='{s.name}' pixel={s.rect.width}x{s.rect.height} " +
                      $"PPU={s.pixelsPerUnit} bounds={sz.x:F3}x{sz.y:F3} unit | " +
                      $"view={viewW:F2}x{viewH:F2} | scale={scale:F3} | tileH={sz.y * scale:F3} | " +
                      $"PPU ideal={(s.rect.width / viewW):F1}");
        }

        public void ResetToCamera() { anchored = false; Tick(); }

        private void Tick()
        {
            if (!Application.isPlaying && !previewInEditMode) return;

            if (cam == null) cam = Camera.main;
            if (cam == null) return;

            if (rootSr == null) rootSr = GetComponent<SpriteRenderer>();
            if (rootSr == null) rootSr = gameObject.AddComponent<SpriteRenderer>();

            Sprite s = backgroundSprite != null ? backgroundSprite : rootSr.sprite;
            if (s == null)
            {
                if (rootSr.enabled) rootSr.enabled = false;
                if (tileBSr != null && tileBSr.enabled) tileBSr.enabled = false;
                return;
            }

            if (!rootSr.enabled) rootSr.enabled = true;
            if (rootSr.sprite != s) rootSr.sprite = s;
            if (rootSr.sortingOrder != sortingOrder) rootSr.sortingOrder = sortingOrder;

            if (!anchored)
            {
                startCamY = cam.transform.position.y;
                var pl = PlayerController.Instance;
                startY = pl != null ? pl.transform.position.y : 0f;
                anchored = true;
            }

            float hh = cam.orthographic ? cam.orthographicSize : 5.625f;
            float viewH = hh * 2f;
            float viewW = viewH * GameViewport.TargetAspect;

            Vector2 sz = s.bounds.size;
            if (sz.x < 0.0001f || sz.y < 0.0001f) return;

            float scale = Mathf.Max(viewW / sz.x, viewH / sz.y)
                        * Mathf.Max(1f, coverMargin) * scaleMultiplier;
            float tileH = sz.y * scale;
            Vector3 sc = new Vector3(scale, scale, 1f);
            float camY = cam.transform.position.y;
            float camX = cam.transform.position.x;

            if (mode == BackgroundMode.Locked)
            {
                EnsureTileB(false);
                Apply(rootSr, new Vector3(camX, camY, backgroundZ), sc, false);
            }
            else
            {
                EnsureTileB(true);
                float bgY = startCamY + (camY - startCamY) * parallax;
                int row = Mathf.FloorToInt((camY - hh - bgY) / tileH + 0.5f);
                float centerA = bgY + row * tileH;
                bool mirror = mode == BackgroundMode.Mirror;

                Apply(rootSr, new Vector3(camX, centerA, backgroundZ), sc, mirror && (row & 1) != 0);
                if (tileBSr != null)
                    Apply(tileBSr, new Vector3(camX, centerA + tileH, backgroundZ), sc,
                          mirror && ((row + 1) & 1) != 0);
            }

            Color tint = Color.white;
            if (useAltitudeMood && Application.isPlaying)
            {
                var pl = PlayerController.Instance;
                float alt = pl != null ? Mathf.Max(0f, pl.transform.position.y - startY) : 0f;
                float t = Mathf.InverseLerp(duskStart, nightFull, alt);
                tint = Color.Lerp(
                    Color.Lerp(Color.white, duskTint, Mathf.Clamp01(t * 2f)),
                    nightTint, Mathf.Clamp01(t * 2f - 1f));
            }
            if (rootSr.color != tint) rootSr.color = tint;
            if (tileBSr != null && tileBSr.color != tint) tileBSr.color = tint;
        }

        private void EnsureTileB(bool needed)
        {
            if (!needed)
            {
                if (tileBTr != null && tileBTr.gameObject.activeSelf)
                    tileBTr.gameObject.SetActive(false);
                return;
            }

            if (tileBTr == null)
            {
                GameObject go = new GameObject(TileBName);
                go.hideFlags = HideFlags.DontSave;
                go.transform.SetParent(transform, false);
                tileBTr = go.transform;
                tileBSr = go.AddComponent<SpriteRenderer>();
            }
            if (tileBSr == null) tileBSr = tileBTr.GetComponent<SpriteRenderer>();
            if (!tileBTr.gameObject.activeSelf) tileBTr.gameObject.SetActive(true);
            if (tileBSr.sprite != rootSr.sprite) tileBSr.sprite = rootSr.sprite;
            if (tileBSr.sortingOrder != sortingOrder) tileBSr.sortingOrder = sortingOrder;
            if (tileBSr.sharedMaterial != rootSr.sharedMaterial)
                tileBSr.sharedMaterial = rootSr.sharedMaterial;
            if (!tileBSr.enabled) tileBSr.enabled = true;
        }

        private void Apply(SpriteRenderer sr, Vector3 pos, Vector3 scale, bool flipY)
        {
            Transform t = sr.transform;
            if ((t.position - pos).sqrMagnitude > 1e-6f) t.position = pos;
            if ((t.localScale - scale).sqrMagnitude > 1e-6f) t.localScale = scale;
            if (sr.flipY != flipY) sr.flipY = flipY;
        }
    }
}