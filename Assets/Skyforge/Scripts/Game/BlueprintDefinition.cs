using System;
using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Egy Perfect Build tervrajz szerkeszthető adatai. A jármű jobbra néz.</summary>
    [CreateAssetMenu(menuName = "Skyforge/Blueprint", fileName = "NewBlueprint")]
    public class BlueprintDefinition : ScriptableObject
    {
        [Serializable]
        private struct Entry
        {
            public PartType type;

            [Tooltip("Oszlop és sor; (0, 0) a bal alsó mező. Az oszlopokban ne legyen lyuk.")]
            public Vector2Int cell;
        }

        [SerializeField] private string displayName;
        [SerializeField] private Entry[] entries;

        [Header("Hangolandó szorzók; 1 = nincs bónusz")]
        [SerializeField, Min(1f)] private float speed = 1f;
        [SerializeField, Min(1f)] private float attack = 1f;
        [SerializeField, Min(1f)] private float durability = 1f;

        private Blueprint blueprint;

        public string DisplayName => displayName;
        public Blueprint Blueprint => blueprint ??= new Blueprint(GetPattern(), speed, attack, durability);

        public Dictionary<GridCell, PartType> GetPattern()
        {
            var pattern = new Dictionary<GridCell, PartType>();
            foreach (Entry entry in entries)
            {
                pattern.Add(new GridCell(entry.cell.x, entry.cell.y), entry.type);
            }

            return pattern;
        }

        /// <summary>A bónuszok soronként, például „+50% támadás”.</summary>
        public string DescribeBonus()
        {
            var lines = new List<string>();
            AddLine(lines, speed, "sebesség");
            AddLine(lines, attack, "támadás");
            AddLine(lines, durability, "tartósság");
            return string.Join("\n", lines);
        }

        // Az Inspectorban módosított terv azonnal érvényes legyen.
        private void OnValidate() => blueprint = null;

        private static void AddLine(List<string> lines, float factor, string name)
        {
            int percent = Mathf.RoundToInt((factor - 1f) * 100f);
            if (percent > 0)
            {
                lines.Add($"+{percent}% {name}");
            }
        }
    }
}
