using System;
using System.Collections.Generic;

namespace Skyforge.Core
{
    /// <summary>Bekapcsolt lézersugár egy oszlopban, két sor között; a saját járműveket sebzi.</summary>
    public readonly struct LaserBeam
    {
        // Hangolandó: ennyire közel kell lennie az alkatrész közepének.
        private const float Reach = 0.6f;

        public readonly int Column;
        public readonly int LowestRow;
        public readonly int HighestRow;

        public LaserBeam(int column, int lowestRow, int highestRow)
        {
            Column = column;
            LowestRow = lowestRow;
            HighestRow = highestRow;
        }

        public bool Touches(float x, float y) =>
            Math.Abs(x - Column) <= Reach && y > LowestRow - 0.5f && y < HighestRow + 0.5f;
    }

    /// <summary>
    /// Az űrállomás lézerkapuja, játékidő szerint: szünet, figyelmeztetés, majd egy ideig
    /// zárva tart. Minden záráskor a következő oszlopban és magasságban.
    /// </summary>
    public class LaserGate
    {
        /// <summary>Ennyi játékidővel a zárás előtt figyelmeztet. Hangolandó.</summary>
        public const float WarningTime = 2f;

        private readonly IReadOnlyList<int> columns;
        private readonly IReadOnlyList<int> lowestRows;
        private readonly int height;
        private readonly float interval;
        private readonly float duration;
        private float time;
        private int count;

        /// <param name="lowestRows">A sugár alsó sora, felváltva.</param>
        /// <param name="height">Ennyi sort zár el.</param>
        /// <param name="interval">Két zárás kezdete közötti idő.</param>
        /// <param name="duration">Ennyi ideig tart zárva.</param>
        public LaserGate(
            IReadOnlyList<int> columns, IReadOnlyList<int> lowestRows, int height, float interval, float duration)
        {
            if (columns.Count == 0 || lowestRows.Count == 0)
            {
                throw new ArgumentException("Legalább egy oszlop és egy sor kell.");
            }

            this.columns = columns;
            this.lowestRows = lowestRows;
            this.height = height;
            this.interval = interval;
            this.duration = duration;
        }

        /// <summary>A mostani vagy a következő zárás helye.</summary>
        public LaserBeam Beam
        {
            get
            {
                int lowest = lowestRows[count % lowestRows.Count];
                return new LaserBeam(columns[count % columns.Count], lowest, lowest + height - 1);
            }
        }

        public bool IsActive => time >= interval - duration;
        public bool IsWarning => !IsActive && time >= interval - duration - WarningTime;

        public void Tick(float battleTime)
        {
            time += battleTime;
            if (time >= interval)
            {
                time -= interval;
                count++;
            }
        }
    }
}
