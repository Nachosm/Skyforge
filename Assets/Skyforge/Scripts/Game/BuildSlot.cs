using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Egy önállóan épülő szerkezet: a rácsa és az alkatrészeinek látványa.</summary>
    public class BuildSlot
    {
        private const float PartDepth = -1f;

        // Hangolandó: mező/s, ekkora sebességgel esik a helyére a beépített alkatrész.
        private const float PartFallSpeed = 25f;

        private Dictionary<GridCell, Transform> visuals = new Dictionary<GridCell, Transform>();
        private Dictionary<GridCell, PartDefinition> parts = new Dictionary<GridCell, PartDefinition>();

        public BuildSlot(int number) => Root = new GameObject($"BuildSlot{number}").transform;

        public BuildGrid Grid { get; private set; } = new BuildGrid();

        /// <summary>Az alkatrészek közös szülője; a szülő rácsával együtt kicsinyíthető.</summary>
        public Transform Root { get; }
        public IReadOnlyDictionary<GridCell, PartDefinition> Parts => parts;

        /// <summary>Átteszi a szerkezetet egy másik rácsra, annak a méretében.</summary>
        public void ShowOn(Transform gridOrigin) => Root.SetParent(gridOrigin, worldPositionStays: false);

        public bool TryDrop(int column, PartDefinition part, Transform visual)
        {
            GridCell cell = Grid.LandingCell(column);
            if (!Grid.TryDrop(column, part.Stats))
            {
                return false;
            }

            visual.SetParent(Root, worldPositionStays: true);
            visuals.Add(cell, visual);
            parts.Add(cell, part);
            return true;
        }

        public void MoveFallingParts(float deltaTime)
        {
            foreach (KeyValuePair<GridCell, Transform> placed in visuals)
            {
                var target = new Vector3(placed.Key.X, placed.Key.Y, PartDepth);
                placed.Value.localPosition = Vector3.MoveTowards(
                    placed.Value.localPosition, target, PartFallSpeed * deltaTime);
            }
        }

        /// <summary>A hely kiürül, a szerkezet a harctérre kerül.</summary>
        /// <param name="structure">A rács tartalma, az esetleges bónuszokkal.</param>
        public void Deploy(BattleRunner battle, Structure structure, bool isReinforced)
        {
            battle.Add(BattleUnit.Drop(structure, isReinforced), visuals);
            Grid = new BuildGrid { LockedRows = Grid.LockedRows };
            visuals = new Dictionary<GridCell, Transform>();
            parts = new Dictionary<GridCell, PartDefinition>();
        }
    }
}
