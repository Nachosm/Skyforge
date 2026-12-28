using System;

namespace Skyforge.Core
{
    /// <summary>A súly és az emelőerő szabályai (a specifikáció P1 pillére).</summary>
    public static class Lift
    {
        // Hangolandó értékek.
        private const float RocketBaseHeight = 1f;
        private const float SaucerHeight = 5f;

        // Két egység súly egy szint: egyetlen alkatrész nem viszi el teljesen a magasságot.
        private const float HeightPerWeight = 0.5f;

        private const float SmallestFallFactor = 0.3f;

        /// <summary>
        /// Az a magasság, amelyen a szerkezet legalsó sora lebegne. Nulla, ha nincs, ami a
        /// levegőben tartsa. Mindig egész szint, így a szerkezet sorai pontosan egy magasságban
        /// vannak az ellenfelekéivel. A szerkezet teteje nem kerülhet a harctér legfelső sora fölé.
        /// </summary>
        public static float TargetHeight(Structure structure) => Math.Max(0f, HoverLevel(structure) ?? 0f);

        /// <summary>
        /// Ugyanaz, mint a <see cref="TargetHeight"/>, de a túl nehéz szerkezetnél negatív; null,
        /// ha semmi sem emel. Talaj nélkül az ilyen szerkezet lezuhan.
        /// </summary>
        public static float? HoverLevel(Structure structure)
        {
            float? height = UnlimitedHeight(structure);
            if (height == null)
            {
                return null;
            }

            int rows = structure.HighestRow - structure.LowestRow + 1;
            float highestAllowed = GameRules.BattleRows - rows;
            float level = (float)Math.Floor(height.Value + 0.5f);
            return Math.Min(level, highestAllowed);
        }

        /// <summary>Talaj nélkül is a levegőben marad-e.</summary>
        public static bool CanHover(Structure structure) => HoverLevel(structure) >= 0f;

        /// <summary>
        /// A zuhanás sebességének szorzója. Emelőerő nélkül 1; a felszálláshoz gyenge
        /// emelőerő is lassít, annál jobban, minél kevesebb hiányzik a lebegéshez.
        /// </summary>
        public static float FallFactor(Structure structure)
        {
            float? height = UnlimitedHeight(structure);
            return height == null
                ? 1f
                : Math.Max(SmallestFallFactor, Math.Min(-height.Value / structure.TotalMass, 1f));
        }

        /// <summary>A korlátozás nélküli célmagasság; null, ha semmi sem emel.</summary>
        private static float? UnlimitedHeight(Structure structure)
        {
            bool hasRocket = false;
            bool hasSaucer = false;
            float weight = 0f;
            float weightWithoutSaucers = 0f;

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
            }

            if (hasSaucer)
            {
                // Minden csészealj a saját súlyát tartja; több csészealj sem emel magasabbra.
                return SaucerHeight - HeightPerWeight * weightWithoutSaucers;
            }

            if (hasRocket)
            {
                return RocketBaseHeight - HeightPerWeight * weight;
            }

            return null;
        }
    }
}
