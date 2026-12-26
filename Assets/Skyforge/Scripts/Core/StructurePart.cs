using System;

namespace Skyforge.Core
{
    /// <summary>
    /// Egy szerkezet egyetlen alkatrésze. Széteséskor ugyanaz a példány kerül át az új
    /// szerkezetbe, így az állapota és a megjelenítése is követhető marad.
    /// </summary>
    public class StructurePart
    {
        /// <summary>Az alkatrész helye a szerkezet saját rácsán.</summary>
        public GridCell Cell { get; }
        public PartStats Stats { get; }

        /// <summary>Az aktuális tartósság; nullánál az alkatrész megsemmisült.</summary>
        public float Durability { get; private set; }
        public bool IsDestroyed => Durability <= 0f;

        public StructurePart(GridCell cell, PartStats stats)
        {
            Cell = cell;
            Stats = stats;
            Durability = stats.Durability;
        }

        /// <summary>Független másolat a jelenlegi tartóssággal.</summary>
        public StructurePart Clone() => new StructurePart(Cell, Stats) { Durability = Durability };

        public void TakeDamage(float damage) => Durability = Math.Max(0f, Durability - damage);
    }
}
