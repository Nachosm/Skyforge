using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Bármilyen képarányon a teljes játéknézetet mutatja.</summary>
    [ExecuteAlways]
    [RequireComponent(typeof(Camera))]
    public class CameraFitter : MonoBehaviour
    {
        private const float Distance = 10f;

        /// <summary>A kamera nyugalmi helye.</summary>
        public static Vector3 HomePosition =>
            new Vector3(ScreenLayout.View.CenterX, ScreenLayout.View.CenterY, -Distance);

        private Camera fittedCamera;
        private float fittedAspect;

        private void OnEnable() => Fit();

        private void Update()
        {
            if (!Mathf.Approximately(fittedCamera.aspect, fittedAspect))
            {
                Fit();
            }
        }

        public void Fit()
        {
            fittedCamera = GetComponent<Camera>();
            fittedAspect = fittedCamera.aspect;
            fittedCamera.orthographic = true;
            fittedCamera.orthographicSize = ScreenLayout.OrthographicSize(fittedAspect);
            transform.SetPositionAndRotation(HomePosition, Quaternion.identity);
        }
    }
}
