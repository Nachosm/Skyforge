using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Egy szereplő mozgása a bevezető film egy jelenetében: a jelenet kezdetétől számított
    /// időben két hely, méret és szög között halad. Az alkatrészek közben forognak és lángolnak.
    /// </summary>
    public class IntroMotion : MonoBehaviour
    {
        public enum Easing
        {
            Linear,
            Smooth,
            Accelerate,

            /// <summary>Megnő, majd eltűnik, például robbanásnál.</summary>
            Burst
        }

        [SerializeField] private float start;
        [SerializeField, Min(0.01f)] private float seconds = 1f;
        [SerializeField] private Easing easing = Easing.Smooth;
        [SerializeField] private Vector3 from;
        [SerializeField] private Vector3 to;
        [SerializeField] private float fromScale = 1f;
        [SerializeField] private float toScale = 1f;
        [SerializeField] private float fromAngle;
        [SerializeField] private float toAngle;

        [Tooltip("Lebegés fel-le, mezőben.")]
        [SerializeField] private float bob;

        [Tooltip("Az indulásáig nem látszik.")]
        [SerializeField] private bool isHiddenBefore;

        [Tooltip("Ellenség: az alkatrészei piros lapot kapnak.")]
        [SerializeField] private bool isEnemy;

        [Tooltip("Az alkatrészek hajtásának sebessége; 0 esetén állnak.")]
        [SerializeField] private float driveSpeed;

        private PartVisual[] parts;
        private Vector3 size;
        private float time;

        private void Awake()
        {
            size = transform.localScale;
            parts = GetComponentsInChildren<PartVisual>(true);
            foreach (PartVisual part in parts)
            {
                if (isEnemy)
                {
                    part.ShowAsEnemy();
                }
            }
        }

        private void OnEnable()
        {
            time = 0f;
            Apply();
        }

        private void Update()
        {
            time += Time.deltaTime;
            Apply();
            foreach (PartVisual part in parts)
            {
                part.Animate(driveSpeed, driveSpeed > 0f, Time.deltaTime);
            }
        }

        private void Apply()
        {
            float progress = Mathf.Clamp01((time - start) / seconds);
            float eased = easing switch
            {
                Easing.Smooth => Mathf.SmoothStep(0f, 1f, progress),
                Easing.Accelerate => progress * progress,
                _ => progress
            };

            float scale = easing == Easing.Burst
                ? Mathf.Lerp(fromScale, toScale, Mathf.Sin(progress * Mathf.PI))
                : Mathf.Lerp(fromScale, toScale, eased);
            transform.localScale = isHiddenBefore && time < start ? Vector3.zero : size * scale;
            transform.localPosition = Vector3.Lerp(from, to, eased) + Vector3.up * (bob * Mathf.Sin(time * 2.2f));
            transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(fromAngle, toAngle, eased));
        }
    }
}
