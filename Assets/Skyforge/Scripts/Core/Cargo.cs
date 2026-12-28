namespace Skyforge.Core
{
    /// <summary>
    /// Egy ellenséges szerkezet valamelyik alkatrészén szállított csomag. A jutalom kiszabadul,
    /// ha az alkatrész elpusztul; az ártó csomag akkor hat, ha az alkatrész átér.
    /// </summary>
    // Az assetek a számértéket tárolják, ezért a meglévő értékek nem változhatnak.
    public enum Cargo
    {
        None = 0,

        // A jutalmak számértéke megegyezik a PickupType értékeivel.
        Repair = (int)PickupType.Repair,
        FastBuild = (int)PickupType.FastBuild,
        SafeLanding = (int)PickupType.SafeLanding,

        /// <summary>Többet sebez az anyahajón.</summary>
        Bomb = 4,

        /// <summary>Egy ideig használhatatlanná teszi az építőrács alsó sorait.</summary>
        GridLock = 5,

        /// <summary>Egy ideig lassabban járnak le a cooldownok.</summary>
        CooldownJam = 6
    }

    public static class CargoExtensions
    {
        public static bool IsReward(this Cargo cargo) => cargo != Cargo.None && cargo <= Cargo.SafeLanding;
    }
}
