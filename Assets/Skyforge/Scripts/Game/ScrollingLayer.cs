using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Vízszintesen ismétlődő háttérréteg. A csata tempójában balra úszik, mintha az
    /// anyahajó folyamatosan haladna előre; a távolabbi réteg lassabb.
    /// </summary>
    [RequireComponent(typeof(Renderer))]
    public class ScrollingLayer : MonoBehaviour
    {
        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

        [SerializeField] private BattleRunner battle;

        [Tooltip("Mező/s a teljes tempónál. Hangolandó.")]
        [SerializeField] private float speed = 1f;

        private Material material;
        private float cellsPerRepeat;
        private float offset;

        private void Awake()
        {
            material = GetComponent<Renderer>().material;
            cellsPerRepeat = transform.lossyScale.x / material.GetTextureScale(BaseMap).x;
        }

        private void Update()
        {
            if (battle.IsOver)
            {
                return;
            }

            offset = Mathf.Repeat(offset + speed * battle.Pace * Time.deltaTime / cellsPerRepeat, 1f);
            material.SetTextureOffset(BaseMap, new Vector2(offset, 0f));
        }

        private void OnDestroy() => Destroy(material);
    }
}
