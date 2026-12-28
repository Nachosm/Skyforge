using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Az anyahajó animált modellje: lebeg és villog. Áttöréskor találatot kap, vereségkor
    /// darabokra törik, győzelemkor kirepül a képernyőről.
    /// </summary>
    public class MothershipView : MonoBehaviour
    {
        /// <summary>Egy leváló darab a széteséskor.</summary>
        private struct Fragment
        {
            public Transform Transform;
            public Vector3 Velocity;
            public Vector3 Spin;
        }

        // Hangolandó értékek.
        private const float BobHeight = 0.12f;
        private const float TiltAngle = 1.5f;
        private const float BlinkSeconds = 1.2f;

        private const float HitSeconds = 0.9f;
        private const float HitShake = 0.18f;
        private const float HitRecoil = 0.55f;
        private const float HitTilt = 7f;
        private const float DamageForFullHit = 25f;

        private const float SmokingHealth = 0.4f;
        private const float SecondsBetweenSparks = 0.7f;

        private const float SecondsBeforeBreaking = 1.4f;
        private const float SecondsBetweenExplosions = 0.22f;
        private const float FragmentGravity = 2.2f;
        private const float FragmentSeconds = 4f;

        private const float WindUpSeconds = 0.8f;
        private const float WindUpDistance = 0.7f;
        private const float DepartureAcceleration = 9f;

        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly Color HitColor = new Color(1f, 0.45f, 0.35f);

        [Tooltip("Elhagyható; a menüben nincs.")]
        [SerializeField] private BattleRunner battle;
        [SerializeField] private Transform body;

        [Tooltip("A hajtóművek lángja; a helyi x tengely mentén nyúlik.")]
        [SerializeField] private Transform[] flames;
        [SerializeField] private GameObject[] blinkingLights;

        [Header("A menüben üresek")]
        [SerializeField] private ShardBurst explosionPrefab;
        [SerializeField] private ShardBurst sparksPrefab;
        [SerializeField] private SoundPlayer sounds;

        private readonly List<Fragment> fragments = new List<Fragment>();
        private MeshRenderer[] hull;
        private MaterialPropertyBlock tint;
        private float lastHealth = Mothership.MaxHealth;
        private float hitTime;
        private float hitStrength;
        private float sparkTime;
        private float explosionTime;
        private float endTime;

        public bool IsShaking => hitTime > 0f;

        /// <summary>Vereség után darabokra tört.</summary>
        public bool IsBroken => fragments.Count > 0;

        /// <summary>Győzelem után teljesen elhagyta a képernyőt.</summary>
        public bool HasDeparted { get; private set; }

        private void Awake()
        {
            hull = body.GetComponentsInChildren<MeshRenderer>(true);
            tint = new MaterialPropertyBlock();
        }

        private void Update()
        {
            float health = battle != null ? battle.Simulation.Mothership.Health : Mothership.MaxHealth;
            if (health < lastHealth)
            {
                TakeHit(lastHealth - health);
            }

            lastHealth = health;
            if (health <= 0f)
            {
                AnimateDefeat();
            }
            else if (battle != null && battle.IsWon)
            {
                AnimateDeparture();
            }
            else
            {
                Fly(health / Mothership.MaxHealth);
            }
        }

        private void TakeHit(float damage)
        {
            hitTime = HitSeconds;
            hitStrength = Mathf.Lerp(0.5f, 1f, damage / DamageForFullHit);
            int explosions = Mathf.CeilToInt(3f * hitStrength);
            for (int i = 0; i < explosions; i++)
            {
                Burst(explosionPrefab, 1.2f * hitStrength);
            }

            sounds.Play(Sound.Explosion);
        }

        private void Fly(float healthFraction)
        {
            hitTime = Mathf.Max(0f, hitTime - Time.deltaTime);
            float hit = hitStrength * hitTime / HitSeconds;
            float time = Time.time;

            // A találat hátralöki és megbillenti a hajót, majd az visszatér a helyére.
            Vector2 shake = Random.insideUnitCircle * (HitShake * hit);
            float recoil = -HitRecoil * hit * Mathf.Sin(hit * Mathf.PI);
            body.localPosition = new Vector3(
                recoil + shake.x, Mathf.Sin(time * 1.3f) * BobHeight + shake.y, 0f);
            body.localRotation = Quaternion.Euler(
                0f, 0f, Mathf.Sin(time * 0.9f) * TiltAngle + HitTilt * hit * Mathf.Sin(time * 25f));
            Tint(hit * Mathf.Abs(Mathf.Sin(time * 30f)));
            ShowFlames(1f);
            Blink();

            sparkTime -= Time.deltaTime;
            if (healthFraction <= SmokingHealth && sparkTime <= 0f)
            {
                sparkTime = SecondsBetweenSparks * Random.Range(0.5f, 1.5f);
                Burst(sparksPrefab, 1f);
            }
        }

        private void AnimateDefeat()
        {
            endTime += Time.deltaTime;
            explosionTime -= Time.deltaTime;
            if (endTime < SecondsBeforeBreaking)
            {
                body.localPosition = Random.insideUnitCircle * HitShake;
                Tint(Mathf.Abs(Mathf.Sin(Time.time * 20f)) * 0.7f);
                ShowFlames(0.3f);
                if (explosionTime <= 0f)
                {
                    explosionTime = SecondsBetweenExplosions;
                    Burst(explosionPrefab, 1.2f);
                    sounds.Play(Sound.Explosion);
                }

                return;
            }

            if (!IsBroken)
            {
                BreakApart();
            }

            float remaining = 1f - Mathf.Clamp01((endTime - SecondsBeforeBreaking) / FragmentSeconds);
            for (int i = 0; i < fragments.Count; i++)
            {
                Fragment fragment = fragments[i];
                fragment.Velocity += Vector3.down * (FragmentGravity * Time.deltaTime);
                fragment.Transform.position += fragment.Velocity * Time.deltaTime;
                fragment.Transform.Rotate(fragment.Spin * Time.deltaTime, Space.World);
                fragment.Transform.gameObject.SetActive(remaining > 0f);
                fragments[i] = fragment;
            }
        }

        private void BreakApart()
        {
            Tint(0.25f);
            foreach (Transform flame in flames)
            {
                flame.gameObject.SetActive(false);
            }

            foreach (Transform part in body)
            {
                // A darabok a hajó közepétől kifelé sodródnak.
                Vector3 outwards = part.position - body.position;
                outwards.z = 0f;
                fragments.Add(new Fragment
                {
                    Transform = part,
                    Velocity = outwards * Random.Range(0.6f, 1.2f) + (Vector3)Random.insideUnitCircle + Vector3.up * 0.8f,
                    Spin = new Vector3(0f, 0f, Random.Range(-120f, 120f))
                });
            }

            for (int i = 0; i < 6; i++)
            {
                Burst(explosionPrefab, 2f);
            }

            sounds.Play(Sound.Explosion);
        }

        private void AnimateDeparture()
        {
            if (HasDeparted)
            {
                return;
            }

            if (endTime <= 0f)
            {
                Tint(0f);
                sounds.Play(Sound.Deploy);
            }

            endTime += Time.deltaTime;
            float windUp = Mathf.Clamp01(endTime / WindUpSeconds);
            float flight = Mathf.Max(0f, endTime - WindUpSeconds);
            float x = -WindUpDistance * Mathf.Sin(windUp * Mathf.PI / 2f) + DepartureAcceleration * flight * flight / 2f;
            body.localPosition = new Vector3(x, flight * 0.4f, 0f);
            body.localRotation = Quaternion.Euler(0f, 0f, 4f * windUp);
            ShowFlames(1f + 2.5f * windUp);
            Blink();
            if (body.position.x > ScreenLayout.View.XMax + 5f)
            {
                HasDeparted = true;
                body.gameObject.SetActive(false);
            }
        }

        private void ShowFlames(float length)
        {
            for (int i = 0; i < flames.Length; i++)
            {
                float flicker = 0.75f + 0.5f * Mathf.PerlinNoise(Time.time * 12f, i * 7f);
                flames[i].localScale = new Vector3(length * flicker, 1f, 1f);
            }
        }

        private void Blink()
        {
            for (int i = 0; i < blinkingLights.Length; i++)
            {
                float phase = Mathf.Repeat(Time.time / BlinkSeconds + (float)i / blinkingLights.Length, 1f);
                blinkingLights[i].SetActive(phase < 0.5f);
            }
        }

        /// <summary>A burkolatot a találat színe felé viszi (0–1); nullánál az eredeti színek látszanak.</summary>
        private void Tint(float amount)
        {
            foreach (MeshRenderer part in hull)
            {
                Material material = part.sharedMaterial;
                if (!material.HasProperty(BaseColor))
                {
                    continue;
                }

                tint.SetColor(BaseColor, Color.Lerp(material.GetColor(BaseColor), HitColor, amount));
                part.SetPropertyBlock(amount > 0f ? tint : null, 0);
            }
        }

        /// <summary>Robbanás a hajótest egy véletlen pontján.</summary>
        private void Burst(ShardBurst prefab, float size)
        {
            var offset = new Vector3(Random.Range(-2f, 1.8f), Random.Range(-0.7f, 0.7f), -1.5f);
            ShardBurst burst = Instantiate(prefab, body.position + offset, Quaternion.identity, transform);
            burst.transform.localScale = Vector3.one * size;
        }
    }
}
