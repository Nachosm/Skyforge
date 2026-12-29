namespace Skyforge.Core
{
    /// <summary>
    /// Ismétlődő hatás, például gravitációs hullám vagy varázslat, játékidő szerint: szünet, figyelmeztetés,
    /// majd egy ideig tartó húzás, ismétlődve.
    /// </summary>
    public class TimedEffect
    {
        /// <summary>Ennyi játékidővel a hullám előtt figyelmeztet. Hangolandó.</summary>
        public const float WarningTime = 2f;

        private readonly float interval;
        private readonly float duration;
        private float time;

        /// <param name="interval">Két hullám kezdete közötti idő.</param>
        /// <param name="duration">Egy hullám hossza.</param>
        public TimedEffect(float interval, float duration)
        {
            this.interval = interval;
            this.duration = duration;
        }

        public bool IsActive { get; private set; }
        public bool IsWarning => !IsActive && time >= interval - duration - WarningTime;

        /// <returns>Igaz, ha most ért véget egy hullám.</returns>
        public bool Tick(float battleTime)
        {
            time += battleTime;
            if (!IsActive && time >= interval - duration)
            {
                IsActive = true;
            }

            if (time < interval)
            {
                return false;
            }

            time -= interval;
            IsActive = false;
            return true;
        }
    }
}
