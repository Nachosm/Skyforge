using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Egy alkatrész látványa.</summary>
    public class PartVisual : MonoBehaviour
    {
        [SerializeField] private Renderer plate;
        [SerializeField] private Material enemyPlateMaterial;

        /// <summary>Balra fordítja az alkatrészt, és az ellenfelek színét adja az alaplapnak.</summary>
        public void ShowAsEnemy()
        {
            plate.sharedMaterial = enemyPlateMaterial;
            Vector3 scale = transform.localScale;
            scale.x = -scale.x;
            transform.localScale = scale;
        }
    }
}
