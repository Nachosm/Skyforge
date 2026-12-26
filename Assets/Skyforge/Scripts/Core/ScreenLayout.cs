using System;

namespace Skyforge.Core
{
    /// <summary>
    /// Az egyetlen játéknézet felosztása. A mezők középpontja egész koordinátán van,
    /// a harctér (0, 0) mezője a világ origója.
    /// </summary>
    public static class ScreenLayout
    {
        // Hangolandó térközök. Ezekkel a teljes nézet pontosan 16:9 arányú.
        private const float GridGap = 1f;
        private const float SideMargin = 1f;
        private const float TopMargin = 0.625f;
        private const float VisibleGroundHeight = 1.5f;

        /// <summary>A talaj felszíne, közvetlenül az alsó sor alatt.</summary>
        public const float GroundLevel = -0.5f;

        public static readonly Area Battle = new Area(
            -0.5f,
            GroundLevel,
            GameRules.BattleColumns - 0.5f,
            GameRules.BattleRows + GroundLevel);

        public static readonly Area Build = new Area(
            Battle.XMin,
            Battle.YMax + GridGap,
            Battle.XMin + GameRules.BuildColumns,
            Battle.YMax + GridGap + GameRules.BuildRows);

        /// <summary>Az alkatrészek, cooldownok és kapitányjelzések helye az építőrács mellett.</summary>
        public static readonly Area Info = new Area(
            Build.XMax + GridGap,
            Build.YMin,
            Battle.XMax,
            Build.YMax);

        public static readonly Area View = new Area(
            Battle.XMin - SideMargin,
            GroundLevel - VisibleGroundHeight,
            Battle.XMax + SideMargin,
            Build.YMax + TopMargin);

        /// <summary>Az a függőleges félméret, amellyel a teljes nézet elfér a megadott képarányon.</summary>
        public static float OrthographicSize(float aspect) =>
            Math.Max(View.Height / 2f, View.Width / (2f * aspect));
    }
}
