using System;
using System.Collections.Generic;

namespace Skyforge.Core
{
    /// <summary>A földet érés sebzése (a specifikáció D_land képlete).</summary>
    public static class Landing
    {
        // Hangolandó értékek.
        private const float DamageFactor = 0.15f;

        // A talajt érő kerekek rugózása ennyit nyel el a becsapódás sebességéből. Nagyobb a
        // bevetett szerkezet érkezési sebességénél, így az kerékre érkezve sértetlen marad.
        private const float WheelAbsorption = 3f;

        /// <summary>
        /// A teljes sebzés 0,15 · Q · v², egyenlően elosztva a talajt érő alsó alkatrészek között.
        /// Ha kerék is éri a talajt, a rugózása az egész szerkezetet védi.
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

            if (touching.Exists(part => part.Stats.Type == PartType.Wheel))
            {
                impactSpeed = Math.Max(0f, impactSpeed - WheelAbsorption);
            }

            float damage = DamageFactor * structure.TotalMass * impactSpeed * impactSpeed / touching.Count;
            if (damage <= 0f)
            {
                return destroyed;
            }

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
