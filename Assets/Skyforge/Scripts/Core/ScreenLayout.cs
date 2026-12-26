using System;

namespace Skyforge.Core
{
    /// <summary>
    /// Az egyetlen játéknézet felosztása: alul a harctér, bal felül az építőrács,
    /// közvetlenül fölötte a választósáv. A harctér (0, 0) mezője a világ origója.
    /// </summary>
    public static class ScreenLayout
    {
        // Hangolandó térközök. Ezekkel a teljes nézet pontosan 16:9 arányú.
        private const float GridGap = 0.75f;
        private const float CarryRowHeight = 1.2f;
        private const float InfoGap = 1f;
        private const float SideMargin = 2f;
        private const float TopMargin = 0.3f;
        private const float VisibleGroundHeight = 1f;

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

        /// <summary>
        /// Az építőrács alsó sorának magassága a harctér koordinátáiban. A két rács oszlopai
        /// egymás alatt vannak, ezért a szerkezet az építés helyéről függőlegesen eshet le.
        /// </summary>
        public static readonly float BuildRowZeroHeight = Build.YMin - Battle.YMin;

        /// <summary>A választósáv; minden építőoszlop fölött egy alkatrész van.</summary>
        public static readonly Area Palette = new Area(
            Build.XMin,
            Build.YMax + CarryRowHeight,
            Build.XMax,
            Build.YMax + CarryRowHeight + 1f);

        /// <summary>
        /// A választósáv és az építőrács közötti sor közepe: itt van a kiválasztást jelző nyíl,
        /// és itt mozog a leeresztett alkatrész.
        /// </summary>
        public static readonly float CarryHeight = Build.YMax + CarryRowHeight / 2f;

        /// <summary>A feliratok és a kapitányjelzések helye az építőrács mellett.</summary>
        public static readonly Area Info = new Area(
            Build.XMax + InfoGap,
            Build.YMin,
            Battle.XMax,
            Palette.YMax);

        public static readonly Area View = new Area(
            Battle.XMin - SideMargin,
            GroundLevel - VisibleGroundHeight,
            Battle.XMax + SideMargin,
            Palette.YMax + TopMargin);

        /// <summary>Az a függőleges félméret, amellyel a teljes nézet elfér a megadott képarányon.</summary>
        public static float OrthographicSize(float aspect) =>
            Math.Max(View.Height / 2f, View.Width / (2f * aspect));
    }
}
