using System.Collections.Generic;
using UnityEngine;

namespace Skyforge.Game
{
    public enum Difficulty
    {
        Easy,
        Medium,
        Hard,
        VeryHard
    }

    /// <summary>Egy pálya: hullámok, tempó és hangulat.</summary>
    [CreateAssetMenu(menuName = "Skyforge/Level", fileName = "NewLevel")]
    public class LevelDefinition : ScriptableObject
    {
        [SerializeField] private LocalizedText displayName;
        [SerializeField] private LocalizedText description;
        [SerializeField] private WavePlan plan;

        [Tooltip("Rövid tanács az eszközválasztóba: mire érdemes készülni.")]
        [SerializeField] private LocalizedText advice;

        [Tooltip("A pályára ajánlott alkatrészek, építőoszloponként egy; a játékos eltérhet tőle.")]
        [SerializeField] private PartDefinition[] parts;

        [Tooltip("A pálya ellenfelei ellen különösen jó tervrajzok; kettő fér ki.")]
        [SerializeField] private BlueprintDefinition[] blueprints;

        [SerializeField] private Difficulty difficulty;

        [Header("A csata tempója az első és az utolsó szakaszban; minden szünet után nő")]
        [SerializeField, Range(0.1f, 2f)] private float startPace = 0.4f;
        [SerializeField, Range(0.1f, 2f)] private float finalPace = 1f;

        [Header("Hangulat")]
        [Tooltip("A pálya zenéi, a nyugodttól a feszültig.")]
        [SerializeField] private AudioClip[] music;
        [SerializeField] private Color skyColor = Color.black;
        [SerializeField] private Color backgroundTint = Color.white;

        public string DisplayName => displayName.Text;
        public string Description => description.Text;
        public string Advice => advice.Text;
        public WavePlan Plan => plan;
        public IReadOnlyList<PartDefinition> Parts => parts;
        public IReadOnlyList<BlueprintDefinition> Blueprints => blueprints;
        public Difficulty Difficulty => difficulty;
        public float StartPace => startPace;
        public float FinalPace => finalPace;
        public IReadOnlyList<AudioClip> Music => music;
        public Color SkyColor => skyColor;
        public Color BackgroundTint => backgroundTint;
    }
}
