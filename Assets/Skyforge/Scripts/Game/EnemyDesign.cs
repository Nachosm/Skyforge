using System;
using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Egy ellenséges szerkezet terve, ugyanazokból az alkatrészekből, mint a játékosé.
    /// A terv jobbra néz, mint a saját járművek; a harctérre tükrözve kerül.
    /// </summary>
    [CreateAssetMenu(menuName = "Skyforge/Enemy Design", fileName = "NewEnemy")]
    public class EnemyDesign : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public PartDefinition part;

            [Tooltip("Oszlop és sor; (0, 0) a bal alsó mező.")]
            public Vector2Int cell;
        }

        [SerializeField] private LocalizedText displayName;
        [SerializeField] private Entry[] entries;

        public string DisplayName => displayName.Text;

        /// <summary>Új, ép szerkezet a balra néző terv alapján.</summary>
        /// <param name="cargo">A csomag; a hátsó, legfelső olyan alkatrész viszi, amelyik nem fúró.</param>
        public Structure CreateStructure(Cargo cargo = Cargo.None)
        {
            var parts = new List<StructurePart>();
            foreach (KeyValuePair<GridCell, PartDefinition> placed in GetMirroredParts())
            {
                parts.Add(new StructurePart(placed.Key, placed.Value.Stats));
            }

            parts
                .Where(part => part.Stats.Type != PartType.Drill)
                .OrderBy(part => part.Cell.Y)
                .ThenBy(part => part.Cell.X)
                .Last().Cargo = cargo;
            return new Structure(parts);
        }

        /// <summary>Az alkatrészek a balra néző, tükrözött helyükön.</summary>
        public Dictionary<GridCell, PartDefinition> GetMirroredParts()
        {
            int lastColumn = 0;
            foreach (Entry entry in entries)
            {
                lastColumn = Mathf.Max(lastColumn, entry.cell.x);
            }

            var parts = new Dictionary<GridCell, PartDefinition>();
            foreach (Entry entry in entries)
            {
                parts.Add(new GridCell(lastColumn - entry.cell.x, entry.cell.y), entry.part);
            }

            return parts;
        }
    }
}
