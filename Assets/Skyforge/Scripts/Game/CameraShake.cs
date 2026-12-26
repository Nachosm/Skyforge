using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Rövid, gyenge kamerarázkódás robbanáskor.</summary>
    public class CameraShake : MonoBehaviour
    {
        // Hangolandó értékek.
        private const float Duration = 0.25f;
        private const float Strength = 0.1f;

        private float remaining;

        public void Shake() => remaining = Duration;

        private void LateUpdate()
        {
            if (remaining <= 0f)
            {
                return;
            }

            remaining = Mathf.Max(0f, remaining - Time.deltaTime);
            Vector2 offset = Random.insideUnitCircle * (Strength * remaining / Duration);
            transform.position = CameraFitter.HomePosition + (Vector3)offset;
        }
    }
}
