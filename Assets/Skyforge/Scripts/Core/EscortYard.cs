using System;
using System.Collections.Generic;

namespace Skyforge.Core
{
    /// <summary>
    /// A főellenség műhelye: játékidő szerint, felváltva készíti a kíséretét, de egyszerre
    /// csak korlátozott számú lehet a pályán.
    /// </summary>
    public class EscortYard<T>
    {
        private readonly IReadOnlyList<T> designs;
        private readonly float interval;
        private readonly int maxEscorts;
        private float timeUntilNext;
        private int builtCount;

        public EscortYard(IReadOnlyList<T> designs, float interval, int maxEscorts)
        {
            if (designs.Count == 0)
            {
                throw new ArgumentException("Legalább egy terv kell.", nameof(designs));
            }

            this.designs = designs;
            this.interval = interval;
            this.maxEscorts = maxEscorts;

            // Az első rögtön a megérkezés után elkészül.
            timeUntilNext = interval / 2f;
        }

        /// <param name="escortCount">A pályán lévő kíséret.</param>
        /// <returns>Igaz, ha most elkészült egy.</returns>
        public bool TryBuild(float battleTime, int escortCount, out T design)
        {
            design = default;
            timeUntilNext = Math.Max(0f, timeUntilNext - battleTime);
            if (timeUntilNext > 0f || escortCount >= maxEscorts)
            {
                return false;
            }

            design = designs[builtCount % designs.Count];
            builtCount++;
            timeUntilNext = interval;
            return true;
        }
    }
}
