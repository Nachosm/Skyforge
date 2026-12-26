using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Vízszintesen ismétlődő réteg, amely a pályával együtt balra mozog, mintha az
    /// anyahajó folyamatosan haladna előre. A távolabbi réteg lassabb.
    /// </summary>
    [RequireComponent(typeof(Renderer))]
    public class ScrollingLayer : MonoBehaviour
    {
        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

        // A menüben nincs csata, ott a háttér egyenletesen mozog.
        private const float SpeedWithoutBattle = 2f;

        [Tooltip("Elhagyható; a menüben nincs.")]
        [SerializeField] private BattleRunner battle;

        [Tooltip("A talaj sebességéhez viszonyítva: 1 a talaj, 0 a végtelen távoli háttér.")]
        [SerializeField, Range(0f, 1f)] private float parallax = 1f;

        private Material material;
        private float cellsPerRepeat;

        private void Awake()
        {
            material = GetComponent<Renderer>().material;
            cellsPerRepeat = transform.lossyScale.x / material.GetTextureScale(BaseMap).x;
        }

        private void Update()
        {
            float distance = battle != null ? battle.TravelledDistance : Time.time * SpeedWithoutBattle;
            float offset = Mathf.Repeat(distance * parallax / cellsPerRepeat, 1f);
            material.SetTextureOffset(BaseMap, new Vector2(offset, 0f));
        }

        private void OnDestroy() => Destroy(material);
    }
}
