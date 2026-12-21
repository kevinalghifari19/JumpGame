using System.Collections.Generic;
using UnityEngine;
using JumpUp.Core;
using JumpUp.CameraSystem;
using JumpUp.Player;

namespace JumpUp.Platforms
{
    public class PlatformSpawner : MonoBehaviour
    {
        public static PlatformSpawner Instance { get; private set; }

        [System.Serializable]
        public class ZoneMix
        {
            [Min(0f)] public float normal = 40f;
            [Min(0f)] public float moving = 25f;
            [Min(0f)] public float mushroom = 15f;
            [Min(0f)] public float vanishing = 15f;
            [Min(0f)] public float thorn = 5f;
        }

        [Header("Prefabs")]
        [SerializeField] private Platform normalPrefab;
        [SerializeField] private Platform movingPrefab;
        [SerializeField] private Platform mushroomPrefab;
        [SerializeField] private Platform vanishingPrefab;
        [SerializeField] private Platform thornPrefab;

        [Header("Zone")]        //tinggi dunia: skor = tinggi x 10
        [SerializeField] private float midHeight = 8f;
        [SerializeField] private float highHeight = 35f;
        [Tooltip("Awan duri baru boleh muncul di atas tinggi ini.")]
        [SerializeField] private float thornMinHeight = 12f;

        [Header("Bobot ANCHOR")]        // (jalur wajib) — Vanishing & Thorn selalu dipaksa 0
        [SerializeField] private ZoneMix earlyAnchor =
            new ZoneMix { normal = 70, moving = 18, mushroom = 12, vanishing = 0, thorn = 0 };
        [SerializeField] private ZoneMix midAnchor =
            new ZoneMix { normal = 45, moving = 38, mushroom = 17, vanishing = 0, thorn = 0 };
        [SerializeField] private ZoneMix highAnchor =
            new ZoneMix { normal = 32, moving = 48, mushroom = 20, vanishing = 0, thorn = 0 };

        [Header("Bobot EXTRA")]         //  (rute samping) — risiko diizinkan
        [SerializeField] private ZoneMix earlyExtra =
            new ZoneMix { normal = 55, moving = 25, mushroom = 20, vanishing = 0, thorn = 0 };
        [SerializeField] private ZoneMix midExtra =
            new ZoneMix { normal = 25, moving = 22, mushroom = 12, vanishing = 26, thorn = 15 };
        [SerializeField] private ZoneMix highExtra =
            new ZoneMix { normal = 16, moving = 22, mushroom = 12, vanishing = 28, thorn = 22 };

        [Header("Jumlah EXTRA")]        //  per baris (x=Early, y=Mid, z=High)
        [SerializeField] private Vector3 extraOneChance = new Vector3(0.60f, 0.50f, 0.45f);
        [SerializeField] private Vector3 extraTwoChance = new Vector3(0.15f, 0.40f, 0.50f);

        [Header("Layout")]
        [SerializeField] private float spawnAhead = 7f;
        [SerializeField] private float despawnBelow = 3f;
        [SerializeField] private float horizontalPadding = 1.5f;
        [SerializeField] private float laneSpread = 0.66f;
        [SerializeField] private float laneJitter = 1.3f;
        [SerializeField] private float platformWidth = 2.0f;

        [Header("Vertical Gaps")]
        [SerializeField] private Vector2 gapEarly = new Vector2(1.9f, 2.3f);
        [SerializeField] private Vector2 gapMid = new Vector2(2.3f, 2.8f);
        [SerializeField] private Vector2 gapHigh = new Vector2(2.7f, 3.2f);

        [Header("Moving")]
        [SerializeField] private Vector2 moveAmplitudeRange = new Vector2(0.8f, 1.6f);
        [SerializeField] private Vector2 moveSpeedRange = new Vector2(1.0f, 1.8f);

        [Header("Pool")]
        [SerializeField] private int prewarmPerType = 10;

        private static readonly PlatformType[] Order =
        {
            PlatformType.Normal, PlatformType.Moving, PlatformType.Mushroom,
            PlatformType.Vanishing, PlatformType.Thorn
        };

        private readonly HashSet<PlatformType> valid = new HashSet<PlatformType>();
        private readonly float[] weights = new float[5];
        private readonly List<Platform> active = new List<Platform>();
        private readonly Dictionary<PlatformType, Queue<Platform>> pools =
            new Dictionary<PlatformType, Queue<Platform>>();
        private readonly List<Vector2> rowSlots = new List<Vector2>();

        private Transform poolRoot;
        private float highestRowY, anchorX, startY;
        private int rowCount;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            poolRoot = new GameObject("[Pool]").transform;
            poolRoot.SetParent(transform, false);

            foreach (PlatformType t in System.Enum.GetValues(typeof(PlatformType)))
                pools[t] = new Queue<Platform>();

            BuildValidSlots(true);
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        // Klik kanan header komponen Platform Spawner -> Validate Prefab Assignments
        [ContextMenu("Validate Prefab Assignments")]
        public void ValidatePrefabs() => BuildValidSlots(true);

        private void BuildValidSlots(bool log)
        {
            valid.Clear();
            CheckSlot(normalPrefab, PlatformType.Normal, "Normal Prefab", log);
            CheckSlot(movingPrefab, PlatformType.Moving, "Moving Prefab", log);
            CheckSlot(mushroomPrefab, PlatformType.Mushroom, "Mushroom Prefab", log);
            CheckSlot(vanishingPrefab, PlatformType.Vanishing, "Vanishing Prefab", log);
            CheckSlot(thornPrefab, PlatformType.Thorn, "Thorn Prefab", log);

            if (valid.Count == 0 && log)
                Debug.LogError("[PlatformSpawner] Tidak ada prefab awan valid. " +
                               "Tidak akan ada platform yang muncul. Isi 5 slot prefab.");
        }

        private void CheckSlot(Platform pf, PlatformType expected, string slot, bool log)
        {
            if (pf == null)
            {
                if (log) Debug.LogError($"[PlatformSpawner] Slot '{slot}' KOSONG. " +
                                        $"Tipe {expected} tidak akan muncul. Drag prefab-nya ke slot ini.");
                return;
            }
            if (pf.Type != expected)
            {
                if (log) Debug.LogError($"[PlatformSpawner] Slot '{slot}' berisi prefab '{pf.name}' " +
                                        $"dengan Platform Type = {pf.Type}, seharusnya {expected}. " +
                                        $"Buka prefab '{pf.name}', ubah Platform Type ke {expected}, Apply. " +
                                        $"Tipe {expected} dinonaktifkan sementara agar visual tidak salah.");
                return;
            }
            valid.Add(expected);
        }

        private void Start()
        {
            foreach (PlatformType t in Order)
                if (valid.Contains(t))
                    for (int i = 0; i < prewarmPerType; i++)
                    {
                        Platform p = Create(t);
                        if (p != null) pools[t].Enqueue(p);
                    }

            var pl = PlayerController.Instance;
            startY = pl != null ? pl.transform.position.y : 0f;

            float firstY = startY - 0.23f;
            Spawn(PlatformType.Normal, new Vector3(0f, firstY, 0f), 0f, 0f);
            highestRowY = firstY;
            anchorX = 0f;
            rowCount = 0;

            for (int i = 0; i < 3; i++) SpawnRow(true);
        }

        private Platform PrefabFor(PlatformType t)
        {
            switch (t)
            {
                case PlatformType.Moving: return movingPrefab;
                case PlatformType.Mushroom: return mushroomPrefab;
                case PlatformType.Vanishing: return vanishingPrefab;
                case PlatformType.Thorn: return thornPrefab;
                default: return normalPrefab;
            }
        }

        private Platform Create(PlatformType t)
        {
            Platform pf = PrefabFor(t);
            if (pf == null) return null;
            Platform p = Instantiate(pf, poolRoot);
            p.gameObject.SetActive(false);
            return p;
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            var cam = CameraFollow.Instance;
            if (cam == null || gm == null || gm.IsGameOver) return;

            float ceiling = cam.TopBoundY + spawnAhead;
            int guard = 0;
            while (highestRowY < ceiling && guard++ < 30) SpawnRow(false);

            float floor = cam.BottomBoundY - despawnBelow;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                Platform p = active[i];
                if (p == null) { active.RemoveAt(i); continue; }
                if (p.transform.position.y < floor)
                {
                    p.gameObject.SetActive(false);
                    if (!pools.ContainsKey(p.Type)) pools[p.Type] = new Queue<Platform>();
                    pools[p.Type].Enqueue(p);
                    active.RemoveAt(i);
                }
            }
        }

        private int ZoneOf(float h) => h < midHeight ? 0 : (h < highHeight ? 1 : 2);

        private ZoneMix AnchorMix(int z) => z == 0 ? earlyAnchor : (z == 1 ? midAnchor : highAnchor);
        private ZoneMix ExtraMix(int z) => z == 0 ? earlyExtra : (z == 1 ? midExtra : highExtra);

        private void SpawnRow(bool opening)
        {
            var cam = CameraFollow.Instance;
            if (cam == null) return;
            var player = PlayerController.Instance;

            float h = highestRowY - startY;
            int zone = ZoneOf(h);

            Vector2 range;
            if (h < midHeight) range = gapEarly;
            else if (h < highHeight)
                range = Vector2.Lerp(gapEarly, gapMid, Mathf.InverseLerp(midHeight, highHeight, h));
            else
                range = Vector2.Lerp(gapMid, gapHigh, Mathf.Clamp01((h - highHeight) / 90f));

            float gap = Random.Range(range.x, range.y);
            float maxJump = player != null ? player.MaxJumpHeight : 4.85f;
            gap = Mathf.Min(gap, maxJump * 0.80f);

            float y = highestRowY + gap;
            float limit = cam.HalfWidth - horizontalPadding;
            float maxDelta = MaxHorizontalDelta(gap, player);

            rowSlots.Clear();

            float[] lanes =
            {
                -cam.HalfWidth * laneSpread,
                0f,
                cam.HalfWidth * laneSpread
            };

            // ANCHOR: jalur wajib, selalu aman & dijamin terjangkau
            int laneIndex = PickLane(lanes);
            float desired = lanes[laneIndex] + Random.Range(-laneJitter, laneJitter);
            float window = maxDelta * 0.90f;
            float ax = Mathf.Clamp(desired, anchorX - window, anchorX + window);
            ax = Mathf.Clamp(ax, -limit, limit);

            PlatformType anchorType = opening
                ? PlatformType.Normal
                : Pick(AnchorMix(zone), true, h);

            float aAmp = 0f, aSpd = 0f;
            if (anchorType == PlatformType.Moving)
            {
                aAmp = Mathf.Max(0f, Mathf.Min(
                    Random.Range(moveAmplitudeRange.x, moveAmplitudeRange.y),
                    limit - Mathf.Abs(ax)));
                aSpd = Random.Range(moveSpeedRange.x, moveSpeedRange.y);
            }
            Spawn(anchorType, new Vector3(ax, y, 0f), aAmp, aSpd);
            rowSlots.Add(new Vector2(ax, aAmp));

            // EXTRA: rute samping, boleh berisiko
            int extraTarget = opening && rowCount == 0 ? 0 : ExtraCount(zone);
            if (extraTarget > 0)
            {
                List<int> other = new List<int>();
                for (int i = 0; i < lanes.Length; i++) if (i != laneIndex) other.Add(i);
                Shuffle(other);

                for (int i = 0; i < Mathf.Min(extraTarget, other.Count); i++)
                {
                    float ex = lanes[other[i]] + Random.Range(-laneJitter, laneJitter);
                    ex = Mathf.Clamp(ex, -limit, limit);

                    PlatformType et = Pick(ExtraMix(zone), false, h);
                    float eAmp = et == PlatformType.Moving
                        ? Random.Range(moveAmplitudeRange.x, moveAmplitudeRange.y)
                        : 0f;

                    eAmp = FitAmplitude(ex, eAmp, limit);
                    if (float.IsNaN(eAmp)) continue;

                    float eSpd = et == PlatformType.Moving
                        ? Random.Range(moveSpeedRange.x, moveSpeedRange.y) : 0f;
                    if (et != PlatformType.Moving) eAmp = 0f;

                    Spawn(et, new Vector3(ex, y, 0f), eAmp, eSpd);
                    rowSlots.Add(new Vector2(ex, eAmp));
                }
            }

            highestRowY = y;
            anchorX = ax;
            rowCount++;
        }

        private PlatformType Pick(ZoneMix mix, bool anchor, float h)
        {
            weights[0] = mix.normal;
            weights[1] = mix.moving;
            weights[2] = mix.mushroom;
            weights[3] = anchor ? 0f : mix.vanishing;
            weights[4] = (anchor || h < thornMinHeight) ? 0f : mix.thorn;

            float total = 0f;
            for (int i = 0; i < 5; i++)
            {
                if (!valid.Contains(Order[i])) weights[i] = 0f;
                weights[i] = Mathf.Max(0f, weights[i]);
                total += weights[i];
            }

            if (total <= 0f)
            {
                for (int i = 0; i < 3; i++)
                    if (valid.Contains(Order[i])) return Order[i];
                return PlatformType.Normal;
            }

            float r = Random.value * total;
            for (int i = 0; i < 5; i++)
            {
                if (weights[i] <= 0f) continue;
                if (r < weights[i]) return Order[i];
                r -= weights[i];
            }
            return Order[0];
        }

        private int ExtraCount(int zone)
        {
            float two = zone == 0 ? extraTwoChance.x : (zone == 1 ? extraTwoChance.y : extraTwoChance.z);
            float one = zone == 0 ? extraOneChance.x : (zone == 1 ? extraOneChance.y : extraOneChance.z);
            float r = Random.value;
            if (r < two) return 2;
            if (r < two + one) return 1;
            return 0;
        }

        private float FitAmplitude(float x, float amp, float limit)
        {
            amp = Mathf.Min(amp, limit - Mathf.Abs(x));
            if (amp < 0f) return float.NaN;
            foreach (Vector2 s in rowSlots)
            {
                float need = platformWidth + 0.35f + s.y;
                float room = Mathf.Abs(x - s.x) - need;
                if (room < 0f) return float.NaN;
                amp = Mathf.Min(amp, room);
            }
            return amp < 0.35f ? 0f : amp;
        }

        private int PickLane(float[] lanes)
        {
            int best = 1;
            float bestScore = float.NegativeInfinity;
            for (int i = 0; i < lanes.Length; i++)
            {
                float d = Mathf.Abs(lanes[i] - anchorX);
                float score = (d > 1.5f ? 2f : 0f) + Random.value;
                if (score > bestScore) { bestScore = score; best = i; }
            }
            return best;
        }

        private float MaxHorizontalDelta(float gap, PlayerController p)
        {
            float vMax = p != null ? p.MaxSpeed : 12.5f;
            float acc = p != null ? p.Acceleration : 95f;
            float air = p != null ? p.AirTimeToHeight(gap) : 0.77f;
            if (air < 0f) air = 0.4f;
            float tAcc = Mathf.Min(air, vMax / acc);
            float reach = 0.5f * acc * tAcc * tAcc + vMax * Mathf.Max(0f, air - tAcc);
            return reach * 0.85f + 1.10f;
        }

        private void Spawn(PlatformType type, Vector3 pos, float amp, float spd)
        {
            if (!valid.Contains(type)) return;
            if (!pools.ContainsKey(type)) pools[type] = new Queue<Platform>();
            Queue<Platform> pool = pools[type];
            Platform p = pool.Count > 0 ? pool.Dequeue() : Create(type);
            if (p == null) return;
            p.Configure(type, pos, amp, spd);
            active.Add(p);
        }

        private void Shuffle(List<int> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                int tmp = list[i]; list[i] = list[j]; list[j] = tmp;
            }
        }
    }
}