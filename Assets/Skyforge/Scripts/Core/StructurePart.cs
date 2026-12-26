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

        public StructurePart(GridCell cell, PartStats stats)
        {
            Cell = cell;
            Stats = stats;
        }
    }
}
