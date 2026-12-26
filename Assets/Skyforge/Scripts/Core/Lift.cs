using System;

namespace Skyforge.Core
{
    /// <summary>A súly és az emelőerő szabályai (a specifikáció P1 pillére).</summary>
    public static class Lift
    {
        // Hangolandó értékek.
        private const float RocketBaseHeight = 1f;
        private const float SaucerHeight = 5f;

        /// <summary>
        /// Az a magasság, amelyen a szerkezet legalsó sora lebegne. Nulla, ha nincs, ami a
        /// levegőben tartsa. A szerkezet teteje nem kerülhet a harctér legfelső sora fölé.
        /// </summary>
        public static float TargetHeight(Structure structure)
        {
            bool hasRocket = false;
            bool hasSaucer = false;
            float weight = 0f;
            float weightWithoutSaucers = 0f;
            int lowestRow = int.MaxValue;
            int highestRow = int.MinValue;

            foreach (StructurePart part in structure.Parts)
            {
                hasRocket |= part.Stats.Type == PartType.Rocket;
                weight += part.Stats.Weight;
                if (part.Stats.Type == PartType.Saucer)
                {
                    hasSaucer = true;
                }
                else
                {
                    weightWithoutSaucers += part.Stats.Weight;
                }

                lowestRow = Math.Min(lowestRow, part.Cell.Y);
                highestRow = Math.Max(highestRow, part.Cell.Y);
            }

            float height;
            if (hasSaucer)
            {
                // Minden csészealj a saját súlyát tartja; több csészealj sem emel magasabbra.
                height = SaucerHeight - weightWithoutSaucers;
            }
            else if (hasRocket)
            {
                height = RocketBaseHeight - weight;
            }
            else
            {
                return 0f;
            }

            int rows = highestRow - lowestRow + 1;
            float highestAllowed = GameRules.BattleRows - rows;
            return Math.Max(0f, Math.Min(height, highestAllowed));
        }
    }
}
