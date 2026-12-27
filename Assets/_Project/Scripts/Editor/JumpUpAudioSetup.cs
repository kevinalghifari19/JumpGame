#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using JumpUp.Audio;

namespace JumpUp.EditorTools
{
    public static class JumpUpAudioSetup
    {
        private const string BounceNormalPath = "Assets/_Project/Audio/SFX/Bounce/sfx_bounce_normal.wav";
        private const string BounceMushroomPath = "Assets/_Project/Audio/SFX/Bounce/sfx_bounce_mushroom.wav";
        private const string GameOverPath = "Assets/_Project/Audio/SFX/GameOver/sfx_gameover_simple.wav";

        [MenuItem("Jump Up/Auto Setup Audio")]
        public static void SetupAudio()
        {
            AudioManager am = Object.FindFirstObjectByType<AudioManager>();
            if (am == null)
            {
                Debug.LogError("[JumpUpAudioSetup] AudioManager tidak ditemukan di scene aktif.");
                return;
            }

            AudioClip normalClip = AssetDatabase.LoadAssetAtPath<AudioClip>(BounceNormalPath);
            AudioClip mushroomClip = AssetDatabase.LoadAssetAtPath<AudioClip>(BounceMushroomPath);
            AudioClip gameOverClip = AssetDatabase.LoadAssetAtPath<AudioClip>(GameOverPath);

            SerializedObject so = new SerializedObject(am);
            if (normalClip != null)
            {
                so.FindProperty("bounceNormal").objectReferenceValue = normalClip;
                so.FindProperty("bounceMoving").objectReferenceValue = normalClip;
                so.FindProperty("bounceVanishing").objectReferenceValue = normalClip;
                so.FindProperty("bounceFallback").objectReferenceValue = normalClip;
            }
            if (mushroomClip != null)
            {
                so.FindProperty("bounceMushroom").objectReferenceValue = mushroomClip;
            }
            if (gameOverClip != null)
            {
                so.FindProperty("deathFall").objectReferenceValue = gameOverClip;
            }
            so.ApplyModifiedProperties();

            EditorUtility.SetDirty(am);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Selection.activeGameObject = am.gameObject;
            Debug.Log("[JumpUpAudioSetup] Wired sfx_bounce_normal, sfx_bounce_mushroom, dan sfx_gameover_simple ke AudioManager.");
        }
    }
}
#endif
