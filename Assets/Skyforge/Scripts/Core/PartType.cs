namespace Skyforge.Core
{
    // Az assetek a számértéket tárolják, ezért a meglévő értékek nem változhatnak.
    public enum PartType
    {
        Wheel = 0,
        Rocket = 1,
        Drill = 2,
        Saucer = 3,

        /// <summary>Passzív védelem: nem hajt és nem emel, de sokat kibír.</summary>
        Armor = 4
    }
}
