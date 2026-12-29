using System;
using System.Collections.Generic;
using System.Linq;

namespace Skyforge.Core
{
    /// <summary>
    /// Alkatrészek gráfja: két alkatrész akkor kapcsolódik, ha négy irány egyikében szomszédos.
    /// Az alkatrészek sorrendje alulról fölfelé, soron belül balról jobbra halad, függetlenül
    /// az építés sorrendjétől, így a szimuláció azonos szerkezetre azonos eredményt ad.
    /// </summary>
    public class Structure
    {
        private readonly List<StructurePart> parts;
        private readonly Dictionary<GridCell, StructurePart> partsByCell;

        public Structure(IEnumerable<StructurePart> parts)
        {
            this.parts = new List<StructurePart>(parts);
            this.parts.Sort(CompareByCell);

            partsByCell = new Dictionary<GridCell, StructurePart>(this.parts.Count);
            foreach (StructurePart part in this.parts)
            {
                if (!partsByCell.TryAdd(part.Cell, part))
                {
                    throw new ArgumentException($"Több alkatrész van ugyanazon a mezőn: {part.Cell}.", nameof(parts));
                }
            }
        }

        public IReadOnlyList<StructurePart> Parts => parts;

        /// <summary>Független másolat; az alkatrészek állapota is másolódik.</summary>
        public Structure Clone() => new Structure(parts.Select(part => part.Clone()));

        // A befoglaló méretek csak nem üres szerkezetnél értelmezettek.
        // A sorok szerinti rendezés miatt az első alkatrész van legalul, az utolsó legfölül.
        public int LowestRow => parts[0].Cell.Y;
        public int HighestRow => parts[parts.Count - 1].Cell.Y;
        public int LeftmostColumn => parts.Min(part => part.Cell.X);
        public int RightmostColumn => parts.Max(part => part.Cell.X);

        /// <summary>Az ütközési tehetetlenséghez használt össztömeg (Q).</summary>
        public float TotalMass
        {
            get
            {
                float total = 0f;
                foreach (StructurePart part in parts)
                {
                    total += part.Stats.Mass;
                }

                return total;
            }
        }

        public bool Has(PartTrait trait) => parts.Exists(part => part.Stats.Trait == trait);

        /// <summary>Tükör véd-e a lézer ellen: ő maga az, vagy érintkezik eggyel.</summary>
        public bool IsMirrored(StructurePart part) =>
            part.Stats.Trait == PartTrait.Mirror ||
            GetNeighbours(part).Any(neighbour => neighbour.Stats.Trait == PartTrait.Mirror);

        /// <summary>A mezőn lévő alkatrész, vagy null, ha a mező üres.</summary>
        public StructurePart GetPart(GridCell cell) =>
            partsByCell.TryGetValue(cell, out StructurePart part) ? part : null;

        public IEnumerable<StructurePart> GetNeighbours(StructurePart part)
        {
            foreach (GridCell direction in GridCell.Directions)
            {
                StructurePart neighbour = GetPart(part.Cell + direction);
                if (neighbour != null)
                {
                    yield return neighbour;
                }
            }
        }

        /// <summary>
        /// Eltávolítja a megsemmisült alkatrészt. A szerkezet ezután több, egymással nem
        /// kapcsolódó részből állhat; ezeket a <see cref="FindComponents"/> adja vissza.
        /// </summary>
        public bool Remove(StructurePart part)
        {
            if (GetPart(part.Cell) != part)
            {
                return false;
            }

            partsByCell.Remove(part.Cell);
            parts.Remove(part);
            return true;
        }

        /// <summary>
        /// Az összefüggő részek külön szerkezetként. Üres szerkezetnél a lista is üres.
        /// </summary>
        public List<Structure> FindComponents()
        {
            var components = new List<Structure>();
            var visited = new HashSet<StructurePart>();
            foreach (StructurePart part in parts)
            {
                if (visited.Add(part))
                {
                    components.Add(new Structure(CollectConnected(part, visited)));
                }
            }

            return components;
        }

        private List<StructurePart> CollectConnected(StructurePart start, HashSet<StructurePart> visited)
        {
            var connected = new List<StructurePart> { start };
            for (int i = 0; i < connected.Count; i++)
            {
                foreach (StructurePart neighbour in GetNeighbours(connected[i]))
                {
                    if (visited.Add(neighbour))
                    {
                        connected.Add(neighbour);
                    }
                }
            }

            return connected;
        }

        private static int CompareByCell(StructurePart a, StructurePart b)
        {
            int byRow = a.Cell.Y.CompareTo(b.Cell.Y);
            return byRow != 0 ? byRow : a.Cell.X.CompareTo(b.Cell.X);
        }
    }
}
