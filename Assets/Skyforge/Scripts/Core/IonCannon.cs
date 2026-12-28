using System;
using System.Collections.Generic;

namespace Skyforge.Core
{
    /// <summary>
    /// A főellenség ionágyúja: játékidő szerint, egyenletesen tüzel, a megadott sorokra
    /// felváltva. A lövés előtt egy ideig tölt, ilyenkor már látszik, melyik sorba lő.
    /// </summary>
    public class IonCannon
    {
        /// <summary>Ennyi játékidővel a lövés előtt kezd tölteni. Hangolandó.</summary>
        public const float ChargeTime = 1.2f;

        private readonly IReadOnlyList<int> rows;
        private readonly float interval;
        private float timeUntilShot;
        private int shotCount;

        public IonCannon(IReadOnlyList<int> rows, float interval)
        {
            if (rows.Count == 0)
            {
                throw new ArgumentException("Legalább egy sor kell.", nameof(rows));
            }

            this.rows = rows;
            this.interval = interval;
            timeUntilShot = interval;
        }

        /// <summary>A következő lövés sora.</summary>
        public int TargetRow => rows[shotCount % rows.Count];
        public bool IsCharging => timeUntilShot <= ChargeTime;

        /// <returns>A sor, ahová most lőtt, vagy null.</returns>
        public int? Tick(float battleTime)
        {
            timeUntilShot -= battleTime;
            if (timeUntilShot > 0f)
            {
                return null;
            }

            int row = TargetRow;
            shotCount++;
            timeUntilShot += interval;
            return row;
        }
    }
}
