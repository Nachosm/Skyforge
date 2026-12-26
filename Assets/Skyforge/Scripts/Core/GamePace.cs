using System;

namespace Skyforge.Core
{
    /// <summary>
    /// A csata tempója: a játékidő és a valós idő aránya. Lassan indul, hogy legyen idő
    /// reagálni, és a játék során egyenletesen gyorsul. Az építés, a cooldownok és a
    /// ledobás mindig valós időben futnak.
    /// </summary>
    public static class GamePace
    {
        // Hangolandó értékek.
        public const float Start = 0.4f;
        public const float Final = 1f;
        public const float SecondsUntilFinal = 480f;

        public static float At(float elapsedSeconds)
        {
            float progress = Math.Max(0f, Math.Min(elapsedSeconds / SecondsUntilFinal, 1f));
            return Start + (Final - Start) * progress;
        }
    }
}
