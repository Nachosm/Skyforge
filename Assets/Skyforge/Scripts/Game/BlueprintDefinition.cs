using System;
using System.Collections.Generic;
using System.Linq;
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
            [Tooltip("Az ajánlott alkatrész; bármelyik azonos típusú is megfelel helyette.")]
            public PartDefinition part;

            [Tooltip("Oszlop és sor; (0, 0) a bal alsó mező. Az oszlopokban ne legyen lyuk.")]
            public Vector2Int cell;
        }

        [SerializeField] private LocalizedText displayName;
        [SerializeField] private Entry[] entries;

        [Header("Hangolandó szorzók; 1 = nincs bónusz")]
        [SerializeField, Min(1f)] private float speed = 1f;
        [SerializeField, Min(1f)] private float attack = 1f;
        [SerializeField, Min(1f)] private float durability = 1f;

        private Blueprint blueprint;

        public string DisplayName => displayName.Text;
        public Blueprint Blueprint => blueprint ??= new Blueprint(
            GetParts().ToDictionary(placed => placed.Key, placed => placed.Value.Type), speed, attack, durability);

        /// <summary>Az ajánlott alkatrészek mezőnként.</summary>
        public Dictionary<GridCell, PartDefinition> GetParts() =>
            entries.ToDictionary(entry => new GridCell(entry.cell.x, entry.cell.y), entry => entry.part);

        /// <summary>Van-e minden szükséges típusból alkatrész.</summary>
        public bool CanBeBuiltFrom(IReadOnlyList<PartDefinition> parts) =>
            entries.All(entry => parts.Any(part => part.Type == entry.part.Type));

        /// <summary>Az ajánlott alkatrészekből épített szerkezet, bónusz nélkül.</summary>
        public Structure CreateStructure() =>
            new Structure(GetParts().Select(placed => new StructurePart(placed.Key, placed.Value.Stats)));

        /// <summary>A bónuszok soronként, például „+50% támadás”.</summary>
        public string DescribeBonus()
        {
            var lines = new List<string>();
            AddLine(lines, speed, Localization.Text("speed", "sebesség"));
            AddLine(lines, attack, Localization.Text("attack", "támadás"));
            AddLine(lines, durability, Localization.Text("durability", "tartósság"));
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
