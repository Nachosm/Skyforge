using System;
using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Az ellenséges hullámok terve. Az idők játékidőben értendők, a csata tempójával lassulnak.</summary>
    [CreateAssetMenu(menuName = "Skyforge/Wave Plan", fileName = "WavePlan")]
    public class WavePlan : ScriptableObject
    {
        [Serializable]
        private struct Entry
        {
            [Tooltip("Az érkezés sorrendjében; a gyorsabb jöjjön előbb, különben a társába ütközik.")]
            public EnemyDesign[] enemies;

            [Tooltip("Az ellenfelek csomagjai, ugyanabban a sorrendben; a hiányzó helyeken nincs.")]
            public Cargo[] cargo;

            [Tooltip("Ennyivel az előző hullám kezdete után érkezik.")]
            [Min(1f)] public float delay;

            [Tooltip("A hullámmal érkező jutalom.")]
            public PickupType supply;

            [Tooltip("A jutalom magassága; 0 a talaj.")]
            [Range(0, 7)] public int supplyRow;
        }

        [SerializeField] private Entry[] waves;

        [Tooltip("Az egy hullámon belüli ellenfelek közötti idő.")]
        [SerializeField, Min(0.5f)] private float spacing = 3f;

        [Tooltip("Ennyi hullámonként van szünet.")]
        [SerializeField, Min(1)] private int wavesPerBreak = 4;

        [Tooltip("A szünet hossza valós másodpercben.")]
        [SerializeField, Min(1f)] private float breakSeconds = 30f;

        [Tooltip("Üres pályán legfeljebb ennyi valós másodperc múlva jön a következő hullám.")]
        [SerializeField, Min(1f)] private float idleSeconds = 10f;

        public IReadOnlyList<Wave<EnemyOrder>> Waves =>
            Array.ConvertAll(waves, entry => new Wave<EnemyOrder>(CreateOrders(entry), entry.delay));

        private static EnemyOrder[] CreateOrders(Entry entry)
        {
            var orders = new EnemyOrder[entry.enemies.Length];
            for (int i = 0; i < orders.Length; i++)
            {
                orders[i] = new EnemyOrder(entry.enemies[i], i < entry.cargo.Length ? entry.cargo[i] : Cargo.None);
            }

            return orders;
        }

        /// <summary>A hullámmal érkező jutalom és a magassága.</summary>
        /// <param name="waveIndex">A hullám sorszáma, 0-tól.</param>
        public (PickupType type, int row) GetSupply(int waveIndex) =>
            (waves[waveIndex].supply, waves[waveIndex].supplyRow);

        public WaveSchedule<EnemyOrder> CreateSchedule() =>
            new WaveSchedule<EnemyOrder>(Waves, spacing, wavesPerBreak, breakSeconds, idleSeconds);
    }
}
