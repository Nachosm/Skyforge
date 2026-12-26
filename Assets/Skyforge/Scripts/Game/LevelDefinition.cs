using System.Collections.Generic;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Egy pálya: hullámok, tempó és hangulat.</summary>
    [CreateAssetMenu(menuName = "Skyforge/Level", fileName = "NewLevel")]
    public class LevelDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string description;
        [SerializeField] private WavePlan plan;

        [Tooltip("A pályán használható alkatrészek, építőoszloponként egy.")]
        [SerializeField] private PartDefinition[] parts;

        [Header("A csata tempója: a játékidő és a valós idő aránya")]
        [SerializeField, Range(0.1f, 2f)] private float startPace = 0.4f;
        [SerializeField, Range(0.1f, 2f)] private float finalPace = 1f;
        [SerializeField, Min(1f)] private float secondsUntilFinalPace = 240f;

        [Header("Hangulat")]
        [SerializeField] private Color skyColor = Color.black;
        [SerializeField] private Color backgroundTint = Color.white;

        public string DisplayName => displayName;
        public string Description => description;
        public WavePlan Plan => plan;
        public IReadOnlyList<PartDefinition> Parts => parts;
        public float StartPace => startPace;
        public float FinalPace => finalPace;
        public float SecondsUntilFinalPace => secondsUntilFinalPace;
        public Color SkyColor => skyColor;
        public Color BackgroundTint => backgroundTint;
    }
}
