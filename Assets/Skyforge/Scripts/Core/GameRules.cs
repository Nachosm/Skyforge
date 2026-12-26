namespace Skyforge.Core
{
    /// <summary>
    /// A specifikáció 1. és 2. fejezetében rögzített alapértékek. Az építőrács a felhasználó
    /// későbbi döntése alapján 7 oszlopos, hogy minden alkatrész elférjen fölötte.
    /// </summary>
    public static class GameRules
    {
        public const int BuildColumns = 7;
        public const int BuildRows = 8;

        public const int BattleColumns = 32;
        public const int BattleRows = 8;

        /// <summary>A szimuláció fix időlépése másodpercben.</summary>
        public const float FixedTimeStep = 0.02f;
    }
}
