using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Egyszerű low-poly robbanás: szétrepülő, zsugorodó szilánkok; a végén eltűnik.</summary>
    public class ShardBurst : MonoBehaviour
    {
        private const float Gravity = 9f;

        [Tooltip("Kikapcsolt minták; a szilánkok felváltva ezekből készülnek.")]
        [SerializeField] private GameObject[] shardTemplates;

        [Tooltip("Felvillanó, majd összehúzódó mag; elhagyható.")]
        [SerializeField] private Transform flash;

        [Header("Hangolandó értékek")]
        [SerializeField, Min(1)] private int shardCount = 14;
        [SerializeField] private float speed = 5f;
        [SerializeField] private float lifetime = 0.7f;
        [SerializeField] private float flashSize = 1.3f;

        private Transform[] shards;
        private Vector3[] velocities;
        private Vector3 shardScale;
        private float age;

        private void Start()
        {
            shards = new Transform[shardCount];
            velocities = new Vector3[shardCount];
            for (int i = 0; i < shardCount; i++)
            {
                GameObject shard = Instantiate(shardTemplates[i % shardTemplates.Length], transform);
                shard.transform.SetLocalPositionAndRotation(Vector3.zero, Random.rotation);
                shard.SetActive(true);
                shards[i] = shard.transform;
                float angle = (i + Random.value) / shardCount * Mathf.PI * 2f;
                velocities[i] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), -0.2f) * (speed * Random.Range(0.4f, 1f));
            }

            shardScale = shardTemplates[0].transform.localScale;
        }

        private void Update()
        {
            age += Time.deltaTime;
            float progress = age / lifetime;
            if (progress >= 1f)
            {
                Destroy(gameObject);
                return;
            }

            for (int i = 0; i < shards.Length; i++)
            {
                velocities[i] += Vector3.down * (Gravity * Time.deltaTime);
                shards[i].position += velocities[i] * Time.deltaTime;
                shards[i].Rotate(400f * Time.deltaTime, 300f * Time.deltaTime, 0f);
                shards[i].localScale = shardScale * (1f - progress);
            }

            if (flash != null)
            {
                // Az élettartam első harmadában nő meg és húzódik össze.
                flash.localScale = Vector3.one * (flashSize * Mathf.Sin(Mathf.Clamp01(progress * 3f) * Mathf.PI));
            }
        }
    }
}
