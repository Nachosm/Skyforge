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
        /// <summary>Az alkatrészen szállított csomag; csak az ellenfeleknél van.</summary>
        public Cargo Cargo { get; set; }
        public bool IsDestroyed => Durability <= 0f;

        public StructurePart(GridCell cell, PartStats stats)
        {
            Cell = cell;
            Stats = stats;
            Durability = stats.Durability;
        }

        /// <summary>Független másolat a jelenlegi tartóssággal.</summary>
        public StructurePart Clone() => new StructurePart(Cell, Stats) { Durability = Durability, Cargo = Cargo };

        public void TakeDamage(float damage) => Durability = Math.Max(0f, Durability - damage);
    }
}
