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

            [Tooltip("Ennyivel az előző hullám kezdete után érkezik.")]
            [Min(1f)] public float delay;
        }

        [SerializeField] private Entry[] waves;

        [Tooltip("Az egy hullámon belüli ellenfelek közötti idő.")]
        [SerializeField, Min(0.5f)] private float spacing = 3f;

        [Tooltip("Ennyi hullámonként van szünet.")]
        [SerializeField, Min(1)] private int wavesPerBreak = 4;

        [Tooltip("A szünet hossza valós másodpercben.")]
        [SerializeField, Min(1f)] private float breakSeconds = 30f;

        public IReadOnlyList<Wave<EnemyDesign>> Waves =>
            Array.ConvertAll(waves, entry => new Wave<EnemyDesign>(entry.enemies, entry.delay));

        public WaveSchedule<EnemyDesign> CreateSchedule() => 
            new WaveSchedule<EnemyDesign>(Waves, spacing, wavesPerBreak, breakSeconds);
    }
}
