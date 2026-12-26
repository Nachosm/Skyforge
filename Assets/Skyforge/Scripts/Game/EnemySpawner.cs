using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Egyenletes időközönként, sorban küldi be a terveket a harctér jobb széléről.</summary>
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private BattleRunner battle;
        [SerializeField] private PartVisualLibrary visuals;
        [SerializeField] private EnemyDesign[] designs;

        [Header("Hangolandó értékek, a csata tempójával lassítva")]
        [SerializeField, Min(0f)] private float firstDelay = 6f;
        [SerializeField, Min(1f)] private float interval = 12f;

        private float remainingTime;
        private int nextDesign;

        private void Awake() => remainingTime = firstDelay;

        private void Update()
        {
            if (battle.IsOver)
            {
                return;
            }

            remainingTime -= Time.deltaTime * battle.Pace;
            if (remainingTime <= 0f)
            {
                remainingTime += interval;
                SpawnNext();
            }
        }

        public BattleUnit SpawnNext()
        {
            EnemyDesign design = designs[nextDesign];
            nextDesign = (nextDesign + 1) % designs.Length;

            var structureParts = new List<StructurePart>();
            var visualsByCell = new Dictionary<GridCell, Transform>();
            foreach (KeyValuePair<GridCell, PartDefinition> placed in design.GetMirroredParts())
            {
                structureParts.Add(new StructurePart(placed.Key, placed.Value.Stats));
                GameObject visual = visuals.Create(placed.Value.VisualId, battle.transform, Vector3.zero);
                visual.GetComponent<PartVisual>().ShowAsEnemy();
                visualsByCell.Add(placed.Key, visual.transform);
            }

            BattleUnit unit = BattleUnit.Arrive(new Structure(structureParts));
            battle.Add(unit, visualsByCell);
            return unit;
        }
    }
}
