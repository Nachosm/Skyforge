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
            transform.SetPositionAndRotation(
                new Vector3(ScreenLayout.View.CenterX, ScreenLayout.View.CenterY, -Distance),
                Quaternion.identity);
        }
    }
}
