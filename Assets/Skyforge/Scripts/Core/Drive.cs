using System;

namespace Skyforge.Core
{
    /// <summary>A vízszintes sebesség szabályai (a specifikáció P2 pillére).</summary>
    public static class Drive
    {
        // Hangolandó értékek.
        private const float MassDrag = 0.1f;
        private const float Acceleration = 4f;

        /// <summary>
        /// A szerkezet végsebessége. Kerék csak akkor hajt, ha a talajhoz ér, vagyis a
        /// talajon álló szerkezet legalsó sorában van.
        /// </summary>
        public static float TargetSpeed(Structure structure, bool isOnGround)
        {
            float activeSpeed = 0f;
            foreach (StructurePart part in structure.Parts)
            {
                bool isActive = part.Stats.Type != PartType.Wheel ||
                    (isOnGround && part.Cell.Y == structure.LowestRow);
                if (isActive)
                {
                    activeSpeed += part.Stats.Speed;
                }
            }

            return activeSpeed / (1f + MassDrag * structure.TotalMass);
        }

        /// <summary>Ennyi út alatt áll meg a hajtás nélkül maradt egység.</summary>
        public static float StoppingDistance(float speed) => speed * speed / (2f * Acceleration);

        /// <summary>A sebesség egy időlépés után: egyenletesen közelít a végsebességhez.</summary>
        public static float Approach(float speed, float targetSpeed, float deltaTime)
        {
            float maxChange = Acceleration * deltaTime;
            float change = targetSpeed - speed;
            return speed + Math.Max(-maxChange, Math.Min(change, maxChange));
        }
    }
}
