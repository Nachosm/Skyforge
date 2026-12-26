using System;

namespace Skyforge.Core
{
    /// <summary>
    /// A csata tempója: a játékidő és a valós idő aránya. Lassan indul, hogy legyen idő
    /// reagálni, és a pálya során egyenletesen gyorsul. Az építés, a cooldownok és a
    /// ledobás mindig valós időben futnak.
    /// </summary>
    public static class GamePace
    {
        public static float At(float elapsedSeconds, float start, float final, float secondsUntilFinal)
        {
            float progress = Math.Max(0f, Math.Min(elapsedSeconds / secondsUntilFinal, 1f));
            return start + (final - start) * progress;
        }
    }
}
