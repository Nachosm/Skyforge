namespace Skyforge.Core
{
    // Az assetek a számértéket tárolják, ezért a meglévő értékek nem változhatnak.
    /// <summary>Egy alkatrész különleges képessége.</summary>
    public enum PartTrait
    {
        None = 0,

        /// <summary>A lézerkapu és a villám nem sebzi sem őt, sem a vele érintkező alkatrészeket.</summary>
        Mirror = 1,

        /// <summary>A járművét a gravitációs és a mágneses hullám nem mozdítja el.</summary>
        Stabilizer = 2,

        /// <summary>Amíg a főellenségnek van ilyenje, a magja nem sebezhető.</summary>
        ShieldGenerator = 3,

        /// <summary>A járművét az altató bűbáj és az elektromágneses impulzus nem lassítja.</summary>
        Awake = 4
    }
}
