using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Egy alkatrész látványa: hovatartozás, sérülés és a működő részek mozgása.</summary>
    public class PartVisual : MonoBehaviour
    {
        // Hangolandó értékek.
        private const float WheelDegreesPerCell = 130f;
        private const float DrillDegreesPerSecond = 500f;
        private const float FlameBaseLength = 0.22f;
        private const float FlameLengthPerSpeed = 0.05f;

        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer plate;
        [SerializeField] private Material enemyPlateMaterial;

        [Header("Mozgó részek; az alkatrésztől függően üresek")]
        [SerializeField] private Transform wheel;
        [SerializeField] private Transform drillBit;
        [SerializeField] private Transform flame;

        [Header("Sérülésjelző")]
        [SerializeField] private GameObject healthBar;
        [SerializeField] private Transform healthFill;
        [SerializeField] private Renderer healthFillRenderer;
        [SerializeField] private Gradient healthColors;

        private MaterialPropertyBlock fillProperties;
        private float shownHealth = 1f;

        public bool IsShownDamaged => healthBar.activeSelf;

        /// <summary>Balra fordítja az alkatrészt, és az ellenfelek színét adja az alaplapnak.</summary>
        public void ShowAsEnemy()
        {
            plate.sharedMaterial = enemyPlateMaterial;
            Vector3 scale = transform.localScale;
            scale.x = -scale.x;
            transform.localScale = scale;
        }

        /// <summary>A sérült alkatrészen csík mutatja a megmaradt tartósságot (0–1).</summary>
        public void ShowHealth(float fraction)
        {
            if (Mathf.Approximately(fraction, shownHealth))
            {
                return;
            }

            shownHealth = fraction;
            healthBar.SetActive(fraction < 1f);
            healthFill.localScale = new Vector3(fraction, 1f, 1f);
            healthFill.localPosition = new Vector3((fraction - 1f) / 2f, 0f, healthFill.localPosition.z);

            fillProperties ??= new MaterialPropertyBlock();
            fillProperties.SetColor(BaseColor, healthColors.Evaluate(fraction));
            healthFillRenderer.SetPropertyBlock(fillProperties);
        }

        /// <summary>A működő részek mozgása a harctéren.</summary>
        /// <param name="speed">A haladási irányba eső látható sebesség, mező/s.</param>
        public void Animate(float speed, bool isOnGround, float deltaTime)
        {
            if (wheel != null && isOnGround)
            {
                wheel.Rotate(0f, 0f, -speed * WheelDegreesPerCell * deltaTime, Space.Self);
            }

            if (drillBit != null)
            {
                drillBit.Rotate(DrillDegreesPerSecond * deltaTime, 0f, 0f, Space.Self);
            }

            if (flame != null)
            {
                flame.gameObject.SetActive(true);
                float flicker = 0.8f + 0.4f * Mathf.PerlinNoise(Time.time * 18f, GetHashCode() % 97);
                Vector3 scale = flame.localScale;
                scale.x = (FlameBaseLength + FlameLengthPerSpeed * Mathf.Max(0f, speed)) * flicker;
                flame.localScale = scale;
            }
        }
    }
}
