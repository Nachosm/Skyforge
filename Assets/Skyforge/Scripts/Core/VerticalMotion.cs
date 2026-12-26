using System;

namespace Skyforge.Core
{
    /// <summary>
    /// Egy szerkezet függőleges mozgása. A magasság a legalsó sor helye; 0 a talajon.
    /// </summary>
    public class VerticalMotion
    {
        // Hangolandó értékek.
        public const float MaxSpeed = 4f;
        private const float Gravity = 10f;
        private const float Stiffness = 6f;
        private const float DescentSpeed = 20f;
        private const float DescentAcceleration = 100f;
        private const float DescentBraking = 120f;

        // Kritikus csillapítás: túllendülés nélkül a leggyorsabb beállás.
        private static readonly float Damping = 2f * (float)Math.Sqrt(Stiffness);

        public float Height { get; private set; }
        public float Velocity { get; set; }
        public bool IsOnGround => Height <= 0f;

        public VerticalMotion(float height, float velocity = 0f)
        {
            Height = height;
            Velocity = velocity;
        }

        /// <summary>Elmozdítja a szerkezetet; a talaj alá nem kerülhet.</summary>
        public void Push(float distance) => Height = Math.Max(0f, Height + distance);

        /// <summary>
        /// Az anyahajóról ledobott szerkezet egy időlépése: gyorsan ereszkedik, és a
        /// célmagasság előtt a megadott érkezési sebességre fékez.
        /// </summary>
        /// <returns>A becsapódás sebessége, ha most ért földet, egyébként nulla.</returns>
        public float Descend(float targetHeight, float arrivalSpeed, float deltaTime)
        {
            float distance = Math.Max(0f, Height - targetHeight);
            float brakingLimit = (float)Math.Sqrt(arrivalSpeed * arrivalSpeed + 2f * DescentBraking * distance);
            float speed = Math.Min(-Velocity + DescentAcceleration * deltaTime, DescentSpeed);
            Velocity = -Math.Min(speed, brakingLimit);
            Height += Velocity * deltaTime;
            if (Height > 0f)
            {
                return 0f;
            }

            // A fékezés az érkezési sebességet garantálja, az utolsó időlépés kerekítése nem számít.
            Height = 0f;
            Velocity = 0f;
            return arrivalSpeed;
        }

        /// <summary>
        /// Egy fix időlépés. Pozitív célmagasságnál a szerkezet simán beáll rá, nullánál
        /// fékezés nélkül zuhan, hogy a talajnak a saját sebességével csapódjon.
        /// </summary>
        /// <returns>A becsapódás sebessége, ha most ért földet, egyébként nulla.</returns>
        public float Step(float targetHeight, float deltaTime, float maxFallSpeed = MaxSpeed)
        {
            bool wasInAir = !IsOnGround;
            float acceleration = targetHeight > 0f
                ? Stiffness * (targetHeight - Height) - Damping * Velocity
                : -Gravity;

            float velocity = Velocity + acceleration * deltaTime;
            Velocity = Math.Max(-maxFallSpeed, Math.Min(velocity, MaxSpeed));
            Height += Velocity * deltaTime;

            if (Height > 0f)
            {
                return 0f;
            }

            float impactSpeed = wasInAir ? -Velocity : 0f;
            Height = 0f;
            Velocity = 0f;
            return impactSpeed;
        }
    }
}
