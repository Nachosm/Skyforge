using System.Collections.Generic;

namespace Skyforge.Core
{
    /// <summary>A földet érés sebzése (a specifikáció D_land képlete).</summary>
    public static class Landing
    {
        // Hangolandó érték.
        private const float DamageFactor = 0.15f;

        /// <summary>
        /// A teljes sebzés 0,15 · Q · v², egyenlően elosztva a talajt érő alsó alkatrészek között.
        /// </summary>
        /// <returns>A becsapódáskor megsemmisült alkatrészek.</returns>
        public static List<StructurePart> ApplyDamage(Structure structure, float impactSpeed)
        {
            var destroyed = new List<StructurePart>();
            if (impactSpeed <= 0f)
            {
                return destroyed;
            }

            var touching = new List<StructurePart>();
            foreach (StructurePart part in structure.Parts)
            {
                if (part.Cell.Y == structure.LowestRow)
                {
                    touching.Add(part);
                }
            }

            float damage = DamageFactor * structure.TotalMass * impactSpeed * impactSpeed / touching.Count;
            foreach (StructurePart part in touching)
            {
                part.TakeDamage(damage);
                if (part.IsDestroyed)
                {
                    destroyed.Add(part);
                }
            }

            return destroyed;
        }
    }
}
