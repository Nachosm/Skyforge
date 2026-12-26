using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A harctér eseményeinek látványa és hangja.</summary>
    public class BattleEffects : MonoBehaviour
    {
        private const float EffectDepth = -1f;

        [SerializeField] private ShardBurst explosionPrefab;
        [SerializeField] private ShardBurst sparksPrefab;
        [SerializeField] private CameraShake cameraShake;
        [SerializeField] private SoundPlayer sounds;

        public void PartHit(Vector3 position)
        {
            Spawn(sparksPrefab, position);
            sounds.Play(Sound.Hit);
        }

        public void PartDestroyed(Vector3 position)
        {
            Spawn(explosionPrefab, position);
            cameraShake.Shake();
            sounds.Play(Sound.Explosion);
        }

        private void Spawn(ShardBurst prefab, Vector3 position)
        {
            position.z = EffectDepth;
            Instantiate(prefab, position, Quaternion.identity, transform);
        }
    }
}
