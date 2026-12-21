#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
namespace JumpUp.EditorTools
{
    public static class JumpUpDevTools
    {
        [MenuItem("Jump Up/Clear High Score")]
        private static void Clear()
        {
            PlayerPrefs.DeleteKey("JUMP_UP_HIGH_SCORE");
            PlayerPrefs.Save();
            Debug.Log("[JumpUp] High score dihapus.");
        }
    }
}
#endif