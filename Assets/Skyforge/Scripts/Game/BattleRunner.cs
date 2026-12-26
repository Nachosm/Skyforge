using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Futtatja a harctér szimulációját, és az alkatrészek látványát a szimulált helyükre
    /// mozgatja. A csata a <see cref="GamePace"/> szerint lassított, a ledobás valós idejű.
    /// </summary>
    public class BattleRunner : MonoBehaviour
    {
        /// <summary>Egy alkatrész látványa és a két legutóbbi időlépésben elfoglalt helye.</summary>
        private class PartView
        {
            public PartVisual Visual;
            public float Durability;
            public Vector3 Previous;
            public Vector3 Current;
        }

        [SerializeField] private BattleEffects effects;

        private readonly Dictionary<StructurePart, PartView> partViews = new Dictionary<StructurePart, PartView>();
        private readonly HashSet<StructurePart> aliveParts = new HashSet<StructurePart>();
        private readonly List<StructurePart> removedParts = new List<StructurePart>();
        private float elapsedTime;
        private float unsimulatedBattleTime;
        private float unsimulatedDropTime;

        public BattleSimulation Simulation { get; } = new BattleSimulation(message => Debug.Log(message));

        /// <summary>A csata jelenlegi tempója a valós időhöz képest.</summary>
        public float Pace => GamePace.At(elapsedTime);

        /// <summary>Az anyahajó elpusztult; a harctér megáll.</summary>
        public bool IsOver => Simulation.Mothership.IsDestroyed;

        /// <summary>Egységet ad a harctérhez; a látványelemek innentől ehhez az objektumhoz tartoznak.</summary>
        public void Add(BattleUnit unit, IReadOnlyDictionary<GridCell, Transform> visualsByCell)
        {
            foreach (StructurePart part in unit.Structure.Parts)
            {
                Transform visual = visualsByCell[part.Cell];
                visual.SetParent(transform, worldPositionStays: true);
                Vector3 position = PositionOf(unit, part);
                visual.position = position;
                partViews.Add(part, new PartView
                {
                    Visual = visual.GetComponent<PartVisual>(),
                    Durability = part.Durability,
                    Previous = position,
                    Current = position
                });
            }

            Simulation.Add(unit);
        }

        private void Update()
        {
            if (IsOver)
            {
                return;
            }

            elapsedTime += Time.deltaTime;
            unsimulatedDropTime += Time.deltaTime;
            while (unsimulatedDropTime >= GameRules.FixedTimeStep)
            {
                unsimulatedDropTime -= GameRules.FixedTimeStep;
                Simulation.StepDrops();
                RecordPositions(ofDroppingUnits: true);
            }

            unsimulatedBattleTime += Time.deltaTime * Pace;
            while (unsimulatedBattleTime >= GameRules.FixedTimeStep && !IsOver)
            {
                unsimulatedBattleTime -= GameRules.FixedTimeStep;
                Simulation.StepBattle();
                RecordPositions(ofDroppingUnits: false);
            }

            MoveVisuals();
            RemoveVisualsOfLostParts();
        }

        private void RecordPositions(bool ofDroppingUnits)
        {
            foreach (BattleUnit unit in Simulation.Units)
            {
                if (unit.IsDropping != ofDroppingUnits)
                {
                    continue;
                }

                foreach (StructurePart part in unit.Structure.Parts)
                {
                    PartView view = partViews[part];
                    view.Previous = view.Current;
                    view.Current = PositionOf(unit, part);
                }
            }
        }

        /// <summary>A két utolsó időlépés között simít, hogy a lassított csata se akadozzon.</summary>
        private void MoveVisuals()
        {
            float dropBlend = unsimulatedDropTime / GameRules.FixedTimeStep;
            float battleBlend = unsimulatedBattleTime / GameRules.FixedTimeStep;
            aliveParts.Clear();
            foreach (BattleUnit unit in Simulation.Units)
            {
                float blend = unit.IsDropping ? dropBlend : battleBlend;
                foreach (StructurePart part in unit.Structure.Parts)
                {
                    aliveParts.Add(part);
                    PartView view = partViews[part];
                    view.Visual.transform.position = Vector3.Lerp(view.Previous, view.Current, blend);
                    view.Visual.Animate(unit.Speed * Pace, unit.IsOnGround, Time.deltaTime);
                    ShowDamage(view, part);
                }
            }
        }

        private void ShowDamage(PartView view, StructurePart part)
        {
            if (part.Durability < view.Durability)
            {
                effects.PartHit(view.Visual.transform.position);
            }

            view.Durability = part.Durability;
            view.Visual.ShowHealth(part.Durability / part.Stats.Durability);
        }

        private void RemoveVisualsOfLostParts()
        {
            removedParts.Clear();
            foreach (StructurePart part in partViews.Keys)
            {
                if (!aliveParts.Contains(part))
                {
                    removedParts.Add(part);
                }
            }

            foreach (StructurePart part in removedParts)
            {
                // Aki a harctér szélén túl tűnik el, az kilépett, nem felrobbant.
                Vector3 position = partViews[part].Visual.transform.position;
                if (position.x > ScreenLayout.Battle.XMin && position.x < ScreenLayout.Battle.XMax)
                {
                    effects.PartDestroyed(position);
                }

                Destroy(partViews[part].Visual.gameObject);
                partViews.Remove(part);
            }
        }

        private static Vector3 PositionOf(BattleUnit unit, StructurePart part) =>
            new Vector3(unit.PartX(part), unit.PartY(part), 0f);
    }
}
