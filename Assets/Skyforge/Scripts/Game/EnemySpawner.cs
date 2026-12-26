using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A hullámterv szerint küldi be az ellenfeleket a harctér jobb széléről.</summary>
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private BattleRunner battle;
        [SerializeField] private PartVisualLibrary visuals;
        [SerializeField] private WavePlan plan;

        public WaveSchedule<EnemyDesign> Schedule { get; private set; }

        /// <summary>A következő hullámig hátralévő valós idő a jelenlegi tempónál.</summary>
        public float SecondsUntilNextWave => Schedule.TimeUntilNextWave / battle.Pace;

        private void Awake() => Schedule = plan.CreateSchedule();

        private void Update()
        {
            if (battle.IsOver)
            {
                return;
            }

            foreach (EnemyDesign design in Schedule.Tick(Time.deltaTime * battle.Pace))
            {
                Spawn(design);
            }
        }

        public BattleUnit Spawn(EnemyDesign design)
        {
            var visualsByCell = new Dictionary<GridCell, Transform>();
            foreach (KeyValuePair<GridCell, PartDefinition> placed in design.GetMirroredParts())
            {
                GameObject visual = visuals.Create(placed.Value.VisualId, battle.transform, Vector3.zero);
                visual.GetComponent<PartVisual>().ShowAsEnemy();
                visualsByCell.Add(placed.Key, visual.transform);
            }

            BattleUnit unit = BattleUnit.Arrive(design.CreateStructure());
            battle.Add(unit, visualsByCell);
            return unit;
        }
    }
}
