using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// A hullámterv szerint küldi be az ellenfeleket a harctér jobb széléről. Az utolsó
    /// hullám után, ha már nincs ellenfél a pályán, a játékos győzött.
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private BattleRunner battle;
        [SerializeField] private PartVisualLibrary visuals;
        [SerializeField] private SupplyController supplies;

        public WaveSchedule<EnemyOrder> Schedule { get; private set; }

        /// <summary>Amíg igaz, a hullámok nem indulnak; a prológus lépései alatt ilyen.</summary>
        public bool IsHeld { get; set; }

        /// <summary>A következő hullámig hátralévő valós idő a jelenlegi tempónál.</summary>
        public float SecondsUntilNextWave =>
            IsHeld ? float.PositiveInfinity : Schedule.SecondsUntilNextWave(battle.Pace);

        private void Awake()
        {
            Schedule = battle.Level.Plan.CreateSchedule();
            battle.EnterStage(Schedule.Stage, Schedule.StageCount);
        }

        private void Update()
        {
            if (battle.IsOver || IsHeld)
            {
                return;
            }

            bool enemiesRemain = battle.Simulation.Units.Any(unit => unit.Heading == Heading.Left);
            if (Schedule.HasEveryoneArrived && !enemiesRemain)
            {
                battle.DeclareVictory();
                return;
            }

            int launchedBefore = Schedule.LaunchedWaves;
            foreach (EnemyOrder order in Schedule.Tick(Time.deltaTime * battle.Pace, Time.deltaTime, enemiesRemain))
            {
                Spawn(order);
            }

            if (Schedule.LaunchedWaves > launchedBefore)
            {
                battle.EnterStage(Schedule.Stage, Schedule.StageCount);
                (PickupType type, int row) = battle.Level.Plan.GetSupply(launchedBefore);
                if (type != PickupType.None)
                {
                    supplies.Send(type, row);
                }
            }
        }

        public BattleUnit Spawn(EnemyOrder order)
        {
            BattleUnit unit = order.Design.CreateUnit(order.Cargo);
            Add(unit, order.Design);
            return unit;
        }

        /// <summary>A főellenség előtt készült el: a jobb széle a megadott helyre kerül.</summary>
        public BattleUnit SpawnEscort(EnemyOrder order, float rightEdge)
        {
            BattleUnit unit = order.Design.CreateUnit(order.Cargo);
            unit.Push(rightEdge - (unit.X + unit.Structure.RightmostColumn), 0f);
            Add(unit, order.Design);
            return unit;
        }

        /// <summary>Lövedék a megadott helyről, a megadott sorba.</summary>
        public BattleUnit Fire(EnemyDesign projectile, float x, int row)
        {
            BattleUnit unit = BattleUnit.Fire(projectile.CreateStructure(), x, row);
            Add(unit, projectile);
            return unit;
        }

        private void Add(BattleUnit unit, EnemyDesign design)
        {
            var visualsByCell = new Dictionary<GridCell, Transform>();
            foreach (KeyValuePair<GridCell, PartDefinition> placed in design.GetMirroredParts())
            {
                GameObject visual = visuals.Create(placed.Value.VisualId, battle.transform, Vector3.zero);
                visual.GetComponent<PartVisual>().ShowAsEnemy();
                visualsByCell.Add(placed.Key, visual.transform);
                Cargo cargo = unit.Structure.GetPart(placed.Key).Cargo;
                if (cargo != Cargo.None)
                {
                    supplies.AttachCrate(cargo, visual.transform);
                }
            }

            battle.Add(unit, visualsByCell);
        }
    }
}
