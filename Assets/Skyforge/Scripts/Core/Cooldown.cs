using System;

namespace Skyforge.Core
{
    /// <summary>Egyetlen alkatrésztípus visszatöltési időzítője.</summary>
    public class Cooldown
    {
        private float duration;

        public float Remaining { get; private set; }
        public bool IsReady => Remaining <= 0f;

        /// <summary>1 közvetlenül az indítás után, 0, ha az alkatrész újra használható.</summary>
        public float RemainingFraction => IsReady ? 0f : Remaining / duration;

        public void Start(float seconds)
        {
            duration = seconds;
            Remaining = seconds;
        }

        public void Tick(float deltaTime) => Remaining = Math.Max(0f, Remaining - deltaTime);
    }
}
