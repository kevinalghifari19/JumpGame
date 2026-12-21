#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using JumpUp.Platforms;

namespace JumpUp.EditorTools
{
    public static class JumpUpPrefabDoctor
    {
        private const string PrefabFolder = "Assets/_Project/Prefabs";

        [MenuItem("Jump Up/Doctor - Fix All Cloud Prefabs")]
        public static void FixAll()
        {
            if (!Directory.Exists(PrefabFolder))
            {
                Debug.LogError($"[Doctor] Folder tidak ditemukan: {PrefabFolder}");
                return;
            }

            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { PrefabFolder });
            int checkedCount = 0, fixedCount = 0;

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (root == null) continue;

                Platform probe = root.GetComponent<Platform>();
                if (probe == null) continue;
                checkedCount++;

                string name = Path.GetFileNameWithoutExtension(path);
                GameObject contents = PrefabUtility.LoadPrefabContents(path);
                bool changed = false;

                try
                {
                    Platform plat = contents.GetComponent<Platform>();
                    var so = new SerializedObject(plat);

                    // 1. Tipe dari nama file
                    PlatformType expected = ExpectedType(name);
                    SerializedObjectCheck(so, "platformType", (int)expected, ref changed, name, "Platform Type");

                    // 2. BoxCollider2D wajib ada di ROOT
                    BoxCollider2D bc = contents.GetComponent<BoxCollider2D>();
                    if (bc == null)
                    {
                        bc = contents.AddComponent<BoxCollider2D>();
                        bc.size = new Vector2(1.70f, 0.34f);
                        Debug.Log($"[Doctor] {name}: BoxCollider2D DITAMBAHKAN (sebelumnya tidak ada).");
                        changed = true;
                    }
                    if (bc.size != new Vector2(1.70f, 0.34f))
                    {
                        bc.size = new Vector2(1.70f, 0.34f);
                        Debug.Log($"[Doctor] {name}: Size collider -> (1.70, 0.34).");
                        changed = true;
                    }
                    Vector2 wantOffset = new Vector2(0f, expected == PlatformType.Mushroom ? -0.10f : 0.06f);
                    if (bc.offset != wantOffset)
                    {
                        bc.offset = wantOffset;
                        Debug.Log($"[Doctor] {name}: Offset collider -> {wantOffset}.");
                        changed = true;
                    }
                    if (!bc.isTrigger) { bc.isTrigger = true; changed = true; }
                    if (bc.usedByEffector) { bc.usedByEffector = false; changed = true; }

                    // 3. Buang PlatformEffector2D
                    PlatformEffector2D eff = contents.GetComponent<PlatformEffector2D>();
                    if (eff != null)
                    {
                        Object.DestroyImmediate(eff, true);
                        Debug.Log($"[Doctor] {name}: PlatformEffector2D DIHAPUS.");
                        changed = true;
                    }

                    // 4. Wire Visual + SpriteRenderer
                    Transform vis = contents.transform.Find("Visual");
                    if (vis == null && contents.transform.childCount > 0)
                        vis = contents.transform.GetChild(0);
                    if (vis != null)
                    {
                        AssignRef(so, "visual", vis, ref changed, name, "Visual");
                        SpriteRenderer sr = vis.GetComponent<SpriteRenderer>();
                        if (sr != null) AssignRef(so, "spriteRenderer", sr, ref changed, name, "Sprite Renderer");
                    }
                    else
                    {
                        Debug.LogError($"[Doctor] {name}: tidak punya child 'Visual'. Buat child kosong " +
                                       "bernama Visual berisi SpriteRenderer.");
                    }

                    so.ApplyModifiedPropertiesWithoutUndo();

                    if (changed)
                    {
                        PrefabUtility.SaveAsPrefabAsset(contents, path);
                        fixedCount++;
                    }
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(contents);
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[Doctor] Selesai. {checkedCount} prefab awan diperiksa, {fixedCount} diperbaiki.");
        }

        private static PlatformType ExpectedType(string n)
        {
            string s = n.ToLowerInvariant();
            if (s.Contains("mushroom") || s.Contains("jamur")) return PlatformType.Mushroom;
            if (s.Contains("thorn") || s.Contains("duri")) return PlatformType.Thorn;
            if (s.Contains("moving") || s.Contains("gerak")) return PlatformType.Moving;
            if (s.Contains("vanish") || s.Contains("fade")) return PlatformType.Vanishing;
            return PlatformType.Normal;
        }

        private static void SerializedObjectCheck(SerializedObject so, string prop, int value,
                                                  ref bool changed, string name, string label)
        {
            SerializedProperty p = so.FindProperty(prop);
            if (p == null) return;
            if (p.enumValueIndex != value)
            {
                Debug.Log($"[Doctor] {name}: {label} {p.enumValueIndex} -> {value}.");
                p.enumValueIndex = value;
                changed = true;
            }
        }

        private static void AssignRef(SerializedObject so, string prop, Object target,
                                      ref bool changed, string name, string label)
        {
            SerializedProperty p = so.FindProperty(prop);
            if (p == null) return;
            if (p.objectReferenceValue != target)
            {
                p.objectReferenceValue = target;
                Debug.Log($"[Doctor] {name}: {label} di-wire ulang.");
                changed = true;
            }
        }
    }
}
#endif