using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    // Az assetek a számértéket tárolják, ezért a meglévő értékek nem változhatnak.
    /// <summary>Az eszközkészlet, amelyhez az alkatrész tartozik; egy pályán csak az egyik használható.</summary>
    public enum Toolkit
    {
        Technology = 0,
        Magic = 1
    }

    /// <summary>
    /// Egy alkatrész szerkeszthető adatai. Minden alkatrész pontosan egy mezőt foglal,
    /// ezért méretmező szándékosan nincs.
    /// </summary>
    [CreateAssetMenu(menuName = "Skyforge/Part Definition", fileName = "NewPart")]
    public class PartDefinition : ScriptableObject
    {
        private const float SmallestPositive = 0.01f;

        [SerializeField] private LocalizedText displayName;
        [SerializeField] private PartType type;

        [Tooltip("Az alkatrész megjelenését azonosítja; minden alkatrésznél egyedi.")]
        [SerializeField] private string visualId;

        [SerializeField] private Toolkit toolkit;

        [Header("Fejlődés")]
        [Tooltip("Ettől a pályától választható; az első pálya az 1.")]
        [SerializeField, Min(1)] private int unlockLevel = 1;

        [Tooltip("A továbbfejlesztett változat; amint az elérhető, ez az eszköz kikerül a készletből.")]
        [SerializeField] private PartDefinition upgrade;

        [Tooltip("Különleges képesség.")]
        [SerializeField] private PartTrait trait;

        [Header("Hangolandó értékek")]
        [Tooltip("m – előjeles effektív súly; negatív érték emel.")]
        [SerializeField] private float weight;

        [Tooltip("q – fizikai tömeg, mindig pozitív.")]
        [SerializeField, Min(SmallestPositive)] private float mass = 1f;

        [Tooltip("v – sebesség-hozzájárulás.")]
        [SerializeField, Min(0f)] private float speed;

        [Tooltip("a – ütközési támadóérték.")]
        [SerializeField, Min(0f)] private float attack;

        [Tooltip("c – teherbírás.")]
        [SerializeField, Min(0f)] private float loadCapacity;

        [Tooltip("d – tartósság.")]
        [SerializeField, Min(SmallestPositive)] private float durability = 1f;

        [Tooltip("Visszatöltési idő másodpercben; a beépítéskor indul.")]
        [SerializeField, Min(0f)] private float cooldown;

        public string DisplayName => displayName.Text;
        public PartType Type => type;
        public string VisualId => visualId;
        public Toolkit Toolkit => toolkit;
        public int UnlockLevel => unlockLevel;
        public PartDefinition Upgrade => upgrade;

        /// <summary>Az adott sorszámú pályán ez a fejlődési vonalának elérhető tagja.</summary>
        public bool IsCurrentAt(int levelNumber) =>
            unlockLevel <= levelNumber && (upgrade == null || upgrade.unlockLevel > levelNumber);

        public PartStats Stats => new PartStats(
            type, weight, mass, speed, attack, loadCapacity, durability, cooldown, trait);
    }
}
