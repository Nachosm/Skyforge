using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Valós időben futtatja a harctér szimulációját, és az alkatrészek látványát a
    /// szimulált helyükre mozgatja.
    /// </summary>
    public class BattleRunner : MonoBehaviour
    {
        private readonly Dictionary<StructurePart, Transform> partVisuals = new Dictionary<StructurePart, Transform>();
        private readonly HashSet<StructurePart> aliveParts = new HashSet<StructurePart>();
        private readonly List<StructurePart> removedParts = new List<StructurePart>();
        private float unsimulatedTime;

        public BattleSimulation Simulation { get; } = new BattleSimulation(message => Debug.Log(message));

        /// <summary>Ledobja a szerkezetet; a látványelemek innentől ehhez az objektumhoz tartoznak.</summary>
        public void Deploy(Structure structure, IReadOnlyDictionary<GridCell, Transform> visualsByCell)
        {
            foreach (StructurePart part in structure.Parts)
            {
                Transform visual = visualsByCell[part.Cell];
                visual.SetParent(transform, worldPositionStays: true);
                partVisuals.Add(part, visual);
            }

            Simulation.Add(BattleUnit.Drop(structure));
        }

        private void Update()
        {
            unsimulatedTime += Time.deltaTime;
            while (unsimulatedTime >= GameRules.FixedTimeStep)
            {
                unsimulatedTime -= GameRules.FixedTimeStep;
                Simulation.Step();
            }

            MoveVisuals();
            RemoveVisualsOfLostParts();
        }

        private void MoveVisuals()
        {
            aliveParts.Clear();
            foreach (BattleUnit unit in Simulation.Units)
            {
                int lowestRow = unit.Structure.LowestRow;
                foreach (StructurePart part in unit.Structure.Parts)
                {
                    aliveParts.Add(part);
                    partVisuals[part].position = new Vector3(
                        unit.X + part.Cell.X,
                        unit.Height + part.Cell.Y - lowestRow,
                        0f);
                }
            }
        }

        private void RemoveVisualsOfLostParts()
        {
            removedParts.Clear();
            foreach (StructurePart part in partVisuals.Keys)
            {
                if (!aliveParts.Contains(part))
                {
                    removedParts.Add(part);
                }
            }

            foreach (StructurePart part in removedParts)
            {
                Destroy(partVisuals[part].gameObject);
                partVisuals.Remove(part);
            }
        }
    }
}
