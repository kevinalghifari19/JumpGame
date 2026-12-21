using UnityEngine;

namespace JumpUp.CameraSystem
{
    [RequireComponent(typeof(Camera))]
    [DefaultExecutionOrder(-80)]
    public sealed class GameViewport : MonoBehaviour
    {
        public const float TargetAspect = 16f / 9f;
        public const float OrthoSize = 5.625f;

        private Camera cam;
        private float lastAspect = -1f;

        private void Awake()
        {
            cam = GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = OrthoSize;
            cam.usePhysicalProperties = false;
            Apply();
        }

        private void Update()
        {
            float a = (float)Screen.width / Screen.height;
            if (!Mathf.Approximately(a, lastAspect)) Apply();
        }

        private void Apply()
        {
            float a = (float)Screen.width / Screen.height;
            lastAspect = a;
            Rect r;
            if (a > TargetAspect)
            {
                float w = TargetAspect / a;
                r = new Rect((1f - w) * 0.5f, 0f, w, 1f);
            }
            else
            {
                float h = a / TargetAspect;
                r = new Rect(0f, (1f - h) * 0.5f, 1f, h);
            }
            cam.rect = r;
        }
    }
}