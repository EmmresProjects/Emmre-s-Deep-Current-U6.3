using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DeepCurrent
{
    // Things to remember:
    //  The orthographic camera that keeps the HTML framing: the arena is always 810 units tall and the width follows the window, so gameplay distance is identical at every resolution.
    //  It publishes ArenaBounds, and every system clamps to that.
    [RequireComponent(typeof(Camera))]
    public class CameraFitter : Singleton<CameraFitter>
    {
        public Camera View { get; private set; }
        public Vector2 HalfExtents { get; private set; } = new Vector2(720f, 405f);
        public ArenaBounds Bounds { get { return new ArenaBounds(HalfExtents); } }

        protected override void Awake()
        {
            base.Awake();

            View = GetComponent<Camera>();
            if (GetComponent<UniversalAdditionalCameraData>() == null)
                gameObject.AddComponent<UniversalAdditionalCameraData>();

            View.orthographic = true;
            View.orthographicSize = 405f;   // Half of the 810 unit arena.
            View.clearFlags = CameraClearFlags.SolidColor;
            View.backgroundColor = Theme.Hex(0x020A10);
            View.nearClipPlane = 0.3f;
            View.farClipPlane = 100f;
            transform.position = new Vector3(0f, 0f, -10f);

            RefreshBounds();
        }

        void Update()
        {
            RefreshBounds();
        }

        void RefreshBounds()
        {
            float aspect = Screen.height > 0 ? (float)Screen.width / Screen.height : (16f / 9f);
            HalfExtents = new Vector2(View.orthographicSize * aspect, View.orthographicSize);
        }

        public Vector3 ScreenToWorld(Vector2 screenPos)
        {
            return View.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));
        }
    }
}
