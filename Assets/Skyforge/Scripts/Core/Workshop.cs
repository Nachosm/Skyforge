using System;
using System.Collections.Generic;

namespace Skyforge.Core
{
    /// <summary>Az építést segítő és hátráltató, ideiglenes hatások. Minden idő valós másodperc.</summary>
    public class Workshop
    {
        // Hangolandó értékek.
        public const float FastBuildDuration = 15f;
        public const float SafeLandingDuration = 20f;
        public const float JamDuration = 20f;
        public const float LockDuration = 20f;
        public const int RowsPerLock = 2;
        public const int MaxLockedRows = 6;
        private const float FastBuildFactor = 2.5f;
        private const float JamFactor = 0.5f;

        private readonly List<float> locks = new List<float>();

        public float FastBuildSeconds { get; private set; }
        public float SafeLandingSeconds { get; private set; }
        public float JamSeconds { get; private set; }

        /// <summary>Az utolsó zárolás végéig hátralévő idő.</summary>
        public float LockSeconds { get; private set; }

        /// <summary>Ennyi alsó sorba nem lehet építeni; minden zár külön jár le.</summary>
        public int LockedRows => Math.Min(locks.Count * RowsPerLock, MaxLockedRows);

        /// <summary>A cooldownok gyorsasága; 1 a szokásos.</summary>
        public float CooldownSpeed =>
            (FastBuildSeconds > 0f ? FastBuildFactor : 1f) * (JamSeconds > 0f ? JamFactor : 1f);

        /// <summary>Elindítja a csomag hatását. Az ismétlődő hatás újraindul, a zárak összeadódnak.</summary>
        public void Apply(Cargo cargo)
        {
            switch (cargo)
            {
                case Cargo.FastBuild:
                    FastBuildSeconds = FastBuildDuration;
                    break;
                case Cargo.SafeLanding:
                    SafeLandingSeconds = SafeLandingDuration;
                    break;
                case Cargo.CooldownJam:
                    JamSeconds = JamDuration;
                    break;
                case Cargo.GridLock:
                    locks.Add(LockDuration);
                    LockSeconds = LockDuration;
                    break;
            }
        }

        public void Tick(float deltaTime)
        {
            FastBuildSeconds = Math.Max(0f, FastBuildSeconds - deltaTime);
            SafeLandingSeconds = Math.Max(0f, SafeLandingSeconds - deltaTime);
            JamSeconds = Math.Max(0f, JamSeconds - deltaTime);
            LockSeconds = Math.Max(0f, LockSeconds - deltaTime);
            for (int i = locks.Count - 1; i >= 0; i--)
            {
                locks[i] -= deltaTime;
                if (locks[i] <= 0f)
                {
                    locks.RemoveAt(i);
                }
            }
        }
    }
}
