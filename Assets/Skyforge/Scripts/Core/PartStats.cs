namespace Skyforge.Core
{
    /// <summary>
    /// Egy alkatrész értékei a szimuláció számára, a Unitytől függetlenül.
    /// A zárójeles betűk a specifikáció 2. és 3. fejezetének jelölései.
    /// </summary>
    public readonly struct PartStats
    {
        public readonly PartType Type;

        /// <summary>Előjeles effektív súly (m); negatív, ha az alkatrész emel.</summary>
        public readonly float Weight;

        /// <summary>Fizikai tömeg (q), mindig pozitív.</summary>
        public readonly float Mass;

        /// <summary>Sebesség-hozzájárulás (v).</summary>
        public readonly float Speed;

        /// <summary>Ütközési támadóérték (a).</summary>
        public readonly float Attack;

        /// <summary>Teherbírás (c).</summary>
        public readonly float LoadCapacity;

        /// <summary>Tartósság (d).</summary>
        public readonly float Durability;

        /// <summary>Visszatöltési idő másodpercben.</summary>
        public readonly float Cooldown;

        public readonly PartTrait Trait;

        public PartStats(
            PartType type, float weight, float mass, float speed,
            float attack, float loadCapacity, float durability, float cooldown,
            PartTrait trait = PartTrait.None)
        {
            Type = type;
            Weight = weight;
            Mass = mass;
            Speed = speed;
            Attack = attack;
            LoadCapacity = loadCapacity;
            Durability = durability;
            Cooldown = cooldown;
            Trait = trait;
        }
    }
}
