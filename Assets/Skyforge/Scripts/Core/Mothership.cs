using System;

namespace Skyforge.Core
{
    /// <summary>Az anyahajó életereje. Ha elfogy, a játék véget ér.</summary>
    public class Mothership
    {
        // Hangolandó érték.
        public const float MaxHealth = 100f;

        public float Health { get; private set; } = MaxHealth;
        public bool IsDestroyed => Health <= 0f;

        public void TakeDamage(float damage) => Health = Math.Max(0f, Health - damage);
        public void Repair(float amount) => Health = Math.Min(MaxHealth, Health + amount);
    }
}
