using System.Collections.Generic;

namespace Skyforge.Core
{
    /// <summary>
    /// A nagyváros gyorsforgalmi sávja: két szomszédos sor, amely időnként másik magasságba kerül.
    /// Aki benne repül vagy halad, azt a forgalom gyorsítja.
    /// </summary>
    public class TrafficLane
    {
        /// <summary>Ennyi sor magas a sáv.</summary>
        public const int Height = 2;

        private readonly IReadOnlyList<int> rows;
        private readonly float interval;
        private float time;
        private int index;

        /// <param name="rows">A sáv alsó sorai, felváltva; 0 a talaj.</param>
        /// <param name="interval">Ennyi játékidő után vált magasságot.</param>
        public TrafficLane(IReadOnlyList<int> rows, float interval)
        {
            this.rows = rows;
            this.interval = interval;
        }

        public int LowestRow => rows[index];

        public void Tick(float battleTime)
        {
            time += battleTime;
            if (time >= interval)
            {
                time -= interval;
                index = (index + 1) % rows.Count;
            }
        }
    }
}
