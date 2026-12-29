using System;
using System.Collections.Generic;
using System.Linq;

namespace Skyforge.Core
{
    /// <summary>
    /// Perfect Build tervrajz. Akkor teljesül, ha a szerkezet pontosan a rajz szerinti
    /// elrendezésű és típusú alkatrészekből áll. A rácson elfoglalt helye és az
    /// alkatrészek mérete nem számít.
    /// </summary>
    public class Blueprint
    {
        private readonly Dictionary<GridCell, PartType> pattern;
        private readonly float speedFactor;
        private readonly float attackFactor;
        private readonly float durabilityFactor;

        /// <param name="pattern">Az alkatrészek típusa mezőnként; tetszőleges helyen kezdődhet.</param>
        public Blueprint(
            IReadOnlyDictionary<GridCell, PartType> pattern,
            float speedFactor, float attackFactor, float durabilityFactor)
        {
            if (pattern.Count == 0)
            {
                throw new ArgumentException("A tervrajz nem lehet üres.", nameof(pattern));
            }

            int left = pattern.Keys.Min(cell => cell.X);
            int bottom = pattern.Keys.Min(cell => cell.Y);
            this.pattern = pattern.ToDictionary(
                entry => entry.Key + new GridCell(-left, -bottom), entry => entry.Value);
            this.speedFactor = speedFactor;
            this.attackFactor = attackFactor;
            this.durabilityFactor = durabilityFactor;
        }

        public bool Matches(Structure structure)
        {
            if (structure.Parts.Count != pattern.Count)
            {
                return false;
            }

            var offset = new GridCell(-structure.LeftmostColumn, -structure.LowestRow);
            return structure.Parts.All(part =>
                pattern.TryGetValue(part.Cell + offset, out PartType type) && type == part.Stats.Type);
        }

        /// <summary>Új, ép szerkezet ugyanazokon a mezőkön, a bónusszal megnövelt értékekkel.</summary>
        public Structure Upgrade(Structure structure) => new Structure(
            structure.Parts.Select(part => new StructurePart(part.Cell, Upgrade(part.Stats))));

        private PartStats Upgrade(PartStats stats) => new PartStats(
            stats.Type,
            stats.Weight,
            stats.Mass,
            stats.Speed * speedFactor,
            stats.Attack * attackFactor,
            stats.LoadCapacity,
            stats.Durability * durabilityFactor,
            stats.Cooldown,
            stats.Trait);
    }
}
