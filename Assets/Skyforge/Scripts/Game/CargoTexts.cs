using Skyforge.Core;

namespace Skyforge.Game
{
    /// <summary>A csomagok kiírt neve és színe.</summary>
    public static class CargoTexts
    {
        private const string RewardColor = "#7DFFB8";
        private const string ThreatColor = "#FF7A6B";

        public static string NameOf(Cargo cargo) => cargo switch
        {
            Cargo.Repair => Localization.Text("Repair kit", "Javítókészlet"),
            Cargo.FastBuild => Localization.Text("Fast build", "Gyors gyártás"),
            Cargo.SafeLanding => Localization.Text("Safe landing", "Védett érkezés"),
            Cargo.Bomb => Localization.Text("Bomb", "Bomba"),
            Cargo.GridLock => Localization.Text("Grid lock", "Rácszár"),
            Cargo.CooldownJam => Localization.Text("Cooldown jam", "Töltéslassító"),
            _ => string.Empty
        };

        /// <summary>A név színezve: a jutalom zöld, az ártó csomag piros.</summary>
        public static string ColoredNameOf(Cargo cargo) =>
            $"<color={(cargo.IsReward() ? RewardColor : ThreatColor)}>{NameOf(cargo)}</color>";
    }
}
