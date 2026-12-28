namespace Skyforge.Core
{
    // Az assetek a számértéket tárolják, ezért a meglévő értékek nem változhatnak.
    public enum PickupType
    {
        None = 0,

        /// <summary>Életerőt ad az anyahajónak.</summary>
        Repair = 1,

        /// <summary>Egy ideig gyorsabban járnak le a cooldownok.</summary>
        FastBuild = 2,

        /// <summary>Egy ideig a ledobott szerkezetek érkezéskor nem sérülnek és nem törnek el.</summary>
        SafeLanding = 3
    }

    /// <summary>Balra sodródó jutalom, amelyet a saját járművek szedhetnek fel.</summary>
    public class Pickup
    {
        /// <summary>Mező/s, játékidőben. Hangolandó.</summary>
        public const float Speed = 2.5f;

        public PickupType Type { get; }
        public float X { get; private set; }
        public float Height { get; }

        public Pickup(PickupType type, float x, float height)
        {
            Type = type;
            X = x;
            Height = height;
        }

        public void Step(float deltaTime) => X -= Speed * deltaTime;
    }
}
