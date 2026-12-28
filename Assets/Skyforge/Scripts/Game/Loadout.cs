using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;

namespace Skyforge.Game
{
    public enum LoadoutProblem
    {
        None,
        TooFew,
        NothingMoves
    }

    /// <summary>A pályára vitt eszközök összeállítása: pontosan annyi, ahány építőoszlop van.</summary>
    public class Loadout
    {
        public const int Size = GameRules.BuildColumns;

        private readonly List<PartDefinition> parts;

        public Loadout(IEnumerable<PartDefinition> initialParts) =>
            parts = new List<PartDefinition>(initialParts.Take(Size));

        public IReadOnlyList<PartDefinition> Parts => parts;
        public LoadoutProblem Problem => FindProblem(parts);

        public static bool IsUsable(IReadOnlyCollection<PartDefinition> parts) =>
            FindProblem(parts) == LoadoutProblem.None;

        /// <summary>Beteszi vagy kiveszi az alkatrészt.</summary>
        /// <returns>Hamis, ha már nem fér be több.</returns>
        public bool Toggle(PartDefinition part)
        {
            if (parts.Remove(part))
            {
                return true;
            }

            if (parts.Count >= Size)
            {
                return false;
            }

            parts.Add(part);
            return true;
        }

        public void Reset(IEnumerable<PartDefinition> recommended)
        {
            parts.Clear();
            parts.AddRange(recommended.Take(Size));
        }

        private static LoadoutProblem FindProblem(IReadOnlyCollection<PartDefinition> parts)
        {
            if (parts.Count != Size)
            {
                return LoadoutProblem.TooFew;
            }

            return parts.Any(part => part.Stats.Speed > 0f) ? LoadoutProblem.None : LoadoutProblem.NothingMoves;
        }
    }
}
