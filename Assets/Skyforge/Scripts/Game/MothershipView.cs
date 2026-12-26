using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Az anyahajó animált modellje: lebeg, villog, és áttöréskor megrázkódik.</summary>
    public class MothershipView : MonoBehaviour
    {
        // Hangolandó értékek.
        private const float BobHeight = 0.12f;
        private const float TiltAngle = 1.5f;
        private const float HitSeconds = 0.8f;
        private const float HitStrength = 0.18f;
        private const float BlinkSeconds = 1.2f;

        [Tooltip("Elhagyható; a menüben nincs.")]
        [SerializeField] private BattleRunner battle;
        [SerializeField] private Transform body;

        [Tooltip("A hajtóművek lángja; a helyi x tengely mentén nyúlik.")]
        [SerializeField] private Transform[] flames;
        [SerializeField] private GameObject[] blinkingLights;

        private float lastHealth = Mothership.MaxHealth;
        private float hitTime;

        public bool IsShaking => hitTime > 0f;

        private void Update()
        {
            float health = battle != null ? battle.Simulation.Mothership.Health : Mothership.MaxHealth;
            if (health < lastHealth)
            {
                hitTime = HitSeconds;
            }

            lastHealth = health;
            hitTime = Mathf.Max(0f, hitTime - Time.deltaTime);

            float time = Time.time;
            Vector2 shake = Random.insideUnitCircle * (HitStrength * hitTime / HitSeconds);
            body.localPosition = new Vector3(shake.x, Mathf.Sin(time * 1.3f) * BobHeight + shake.y, 0f);
            body.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(time * 0.9f) * TiltAngle);

            bool hasPower = health > 0f;
            for (int i = 0; i < flames.Length; i++)
            {
                flames[i].gameObject.SetActive(hasPower);
                flames[i].localScale = new Vector3(0.75f + 0.5f * Mathf.PerlinNoise(time * 12f, i * 7f), 1f, 1f);
            }

            for (int i = 0; i < blinkingLights.Length; i++)
            {
                float phase = Mathf.Repeat(time / BlinkSeconds + (float)i / blinkingLights.Length, 1f);
                blinkingLights[i].SetActive(hasPower && phase < 0.5f);
            }
        }
    }
}
