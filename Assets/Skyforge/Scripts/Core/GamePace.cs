using System;

namespace Skyforge.Core
{
    /// <summary>
    /// A csata tempója: a játékidő és a valós idő aránya. Két szünet között állandó, és
    /// minden szünet után egyforma lépéssel nő. Az építés, a cooldownok és a ledobás mindig
    /// valós időben futnak.
    /// </summary>
    public static class GamePace
    {
        /// <param name="stage">A szakasz sorszáma, 0-tól; szünet választja el a következőtől.</param>
        public static float At(int stage, int stageCount, float start, float final)
        {
            float progress = stageCount > 1 ? Math.Min((float)stage / (stageCount - 1), 1f) : 0f;
            return start + (final - start) * progress;
        }
    }
}
