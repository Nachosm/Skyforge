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
        private int rowIndex;
        private bool hasTarget;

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
        public int TargetRow => rows[rowIndex % rows.Count];
        public bool IsCharging => timeUntilShot <= ChargeTime;

        /// <summary>A töltés állása 0 és 1 között; a lövéskor 1.</summary>
        public float ChargeProgress => Math.Max(0f, Math.Min(1f - timeUntilShot / ChargeTime, 1f));

        /// <param name="isRowTaken">
        /// Van-e a sorban saját egység; ilyen sorra nem céloz, amíg van másik.
        /// </param>
        /// <returns>A sor, ahová most lőtt, vagy null.</returns>
        public int? Tick(float battleTime, Func<int, bool> isRowTaken = null)
        {
            timeUntilShot -= battleTime;
            if (IsCharging && !hasTarget)
            {
                hasTarget = true;
                ChooseTarget(isRowTaken);
            }

            if (timeUntilShot > 0f)
            {
                return null;
            }

            int row = TargetRow;
            rowIndex++;
            hasTarget = false;
            timeUntilShot += interval;
            return row;
        }

        /// <summary>A soron következő első szabad sor; ha mind foglalt, marad az eredeti.</summary>
        private void ChooseTarget(Func<int, bool> isRowTaken)
        {
            for (int i = 0; isRowTaken != null && i < rows.Count; i++)
            {
                if (!isRowTaken(rows[(rowIndex + i) % rows.Count]))
                {
                    rowIndex += i;
                    return;
                }
            }
        }
    }
}
