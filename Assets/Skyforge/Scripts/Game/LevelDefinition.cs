using System;
using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    public enum Difficulty
    {
        Easy,
        Medium,
        Hard,
        VeryHard,
        Extreme
    }

    // Az assetek a számértéket tárolják, ezért a meglévő értékek nem változhatnak.
    /// <summary>A pálya látványvilága.</summary>
    public enum Scenery
    {
        Planet = 0,
        Wormhole = 1,
        Station = 2,
        Magic = 3,
        City = 4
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

        [Tooltip("Talaj nélkül a túl nehéz egységek a mélybe zuhannak, és kereket sem lehet vinni.")]
        [SerializeField] private bool hasGround = true;

        [Header("A csata tempója az első és az utolsó szakaszban; minden szünet után nő")]
        [SerializeField, Range(0.1f, 2f)] private float startPace = 0.4f;
        [SerializeField, Range(0.1f, 2f)] private float finalPace = 1f;

        [Header("Lövések az egész pályán; lövedék nélkül nincsenek")]
        [Tooltip("A menekülő főellenség vagy a hasadékok lövedéke.")]
        [SerializeField] private EnemyDesign bossProjectile;

        [Tooltip("Két lövés közötti játékidő.")]
        [SerializeField, Min(1.5f)] private float shotInterval = 7f;

        [Tooltip("Ezekre a sorokra lő felváltva; 0 a talaj.")]
        [SerializeField] private int[] shotRows;

        [Tooltip("A távolban repülő főellenség modellje; nélküle a pályán nincs főellenség.")]
        [SerializeField] private GameObject distantBoss;

        [Tooltip("Ha nem üres, a lövések ezekben az oszlopokban nyíló hasadékokból jönnek, felváltva.")]
        [SerializeField] private int[] riftColumns = Array.Empty<int>();

        [Header("A főellenség, amikor szembefordul")]
        [SerializeField] private EnemyDesign fightProjectile;
        [SerializeField, Min(1.5f)] private float fightShotInterval = 5f;

        [Tooltip("Ezeket a kisebb építményeket készíti, felváltva.")]
        [SerializeField] private EnemyDesign[] escorts;

        [Tooltip("A kíséret csomagjai, ugyanabban a sorrendben.")]
        [SerializeField] private Cargo[] escortCargo;

        [Tooltip("Két építmény közötti játékidő.")]
        [SerializeField, Min(1f)] private float escortInterval = 8f;
        [SerializeField, Min(1)] private int maxEscorts = 3;

        [Header("Gravitációs hullám; 0 szintnél nincs")]
        [Tooltip("Ennyi szinttel húzza lejjebb a játékos egységeit; a negatív érték feláramlás. Főellenségnél csak a harc alatt.")]
        [SerializeField, Range(-4, 4)] private int gravityPull;

        [Tooltip("Két hullám kezdete közötti játékidő.")]
        [SerializeField, Min(5f)] private float gravityInterval = 14f;
        [SerializeField, Min(0.5f)] private float gravityDuration = 3f;

        [Tooltip("Minden hullám után a következő magasságba megy át; 0 a legalsó szint.")]
        [SerializeField] private int[] bossAltitudes = Array.Empty<int>();

        [Header("Lézerkapu; oszlop nélkül nincs")]
        [Tooltip("Ezekben az oszlopokban zár el, felváltva.")]
        [SerializeField] private int[] gateColumns = Array.Empty<int>();

        [Tooltip("A sugár legalsó sora, felváltva; 0 a talaj.")]
        [SerializeField] private int[] gateRows = Array.Empty<int>();
        [SerializeField, Range(1, 7)] private int gateHeight = 2;
        [SerializeField, Min(5f)] private float gateInterval = 11f;
        [SerializeField, Min(0.5f)] private float gateDuration = 4f;

        [Header("Gyorsforgalmi sáv; sor nélkül nincs")]
        [Tooltip("A két sor magas sáv alsó sorai, felváltva; 0 a talaj.")]
        [SerializeField] private int[] laneRows = Array.Empty<int>();
        [SerializeField, Min(5f)] private float laneInterval = 18f;

        [Header("Varázslatok, a városban impulzusok és hologramok; 0 köznél nincsenek")]
        [Tooltip("Két altató bűbáj vagy elektromágneses impulzus kezdete közötti játékidő.")]
        [SerializeField, Min(0f)] private float sleepInterval;
        [SerializeField, Min(0.5f)] private float sleepDuration = 4f;

        [Tooltip("A főellenség két eltűnése közötti játékidő; utána másik magasságban jelenik meg.")]
        [SerializeField, Min(0f)] private float vanishInterval;
        [SerializeField, Min(0.5f)] private float vanishDuration = 3f;

        [Header("A kapitány mondatai")]
        [SerializeField] private CaptainLine introLine = CaptainLine.Intro;
        [SerializeField] private CaptainLine bossLine = CaptainLine.BossArrives;

        [Tooltip("Ezt mondja győzelemkor; az alapérték a szokásos mondatokat jelenti.")]
        [SerializeField] private CaptainLine victoryLine = CaptainLine.Victory;

        [Header("Befejezés")]
        [Tooltip("A győzelem feliratában a történet folytatása; elhagyható.")]
        [SerializeField] private LocalizedText epilogue;

        [Tooltip("Győzelem után a megkímélt főellenség kaput nyit, és az anyahajó azon át távozik.")]
        [SerializeField] private bool opensPortalHome;

        [Header("Pályaválasztó")]
        [Tooltip("A pálya képe az ellenfeleivel, 16:9 arányban.")]
        [SerializeField] private Texture2D picture;

        [Tooltip("A pálya bolygója vagy örvénye az útvonalon.")]
        [SerializeField] private Material mapIcon;

        [Header("Hangulat")]
        [SerializeField] private Scenery scenery;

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
        public bool HasGround => hasGround;

        /// <summary>Vihető-e a pályára; talaj nélkül semmi sem, ami a talajon hajt.</summary>
        public bool Allows(PartDefinition part) =>
            part.Toolkit == Toolkit && (hasGround || part.Type != PartType.Wheel);

        /// <summary>A varázsvilágban csak a varázseszközök működnek, másutt csak a többi.</summary>
        public Toolkit Toolkit => scenery == Scenery.Magic ? Toolkit.Magic : Toolkit.Technology;
        public float StartPace => startPace;
        public float FinalPace => finalPace;
        public bool HasBoss => distantBoss != null;
        public bool HasShots => bossProjectile != null;
        public bool HasGravityPulses => gravityPull != 0;
        public EnemyDesign BossProjectile => bossProjectile;
        public IonCannon CreateCannon() => new IonCannon(shotRows, shotInterval);

        /// <summary>A harctéren erősebb lövedékkel, sűrűbben lő.</summary>
        public EnemyDesign FightProjectile => fightProjectile;
        public IonCannon CreateFightCannon() => new IonCannon(shotRows, fightShotInterval);
        public EscortYard<EnemyOrder> CreateEscortYard() => new EscortYard<EnemyOrder>(
            escorts.Select((design, i) => new EnemyOrder(design, escortCargo[i])).ToArray(), escortInterval, maxEscorts);
        public GameObject DistantBoss => distantBoss;
        public IReadOnlyList<int> RiftColumns => riftColumns;

        public int GravityPull => gravityPull;
        public TimedEffect CreateGravityPulse() => new TimedEffect(gravityInterval, gravityDuration);
        public IReadOnlyList<int> BossAltitudes => bossAltitudes;

        public bool HasLaserGates => gateColumns.Length > 0;
        public LaserGate CreateLaserGate() =>
            new LaserGate(gateColumns, gateRows, gateHeight, gateInterval, gateDuration);

        public bool HasFastLane => laneRows.Length > 0;
        public IReadOnlyList<int> LaneRows => laneRows;
        public TrafficLane CreateFastLane() => new TrafficLane(laneRows, laneInterval);

        public bool HasSleepSpells => sleepInterval > 0f;
        public TimedEffect CreateSleepSpell() => new TimedEffect(sleepInterval, sleepDuration);
        public bool HasVanishingBoss => vanishInterval > 0f;
        public TimedEffect CreateVanishing() => new TimedEffect(vanishInterval, vanishDuration);

        public CaptainLine IntroLine => introLine;
        public CaptainLine BossLine => bossLine;
        public CaptainLine VictoryLine => victoryLine;
        public string Epilogue => epilogue.Text;
        public bool OpensPortalHome => opensPortalHome;
        public IReadOnlyList<AudioClip> Music => music;
        public Texture2D Picture => picture;
        public Material MapIcon => mapIcon;
        public Scenery Scenery => scenery;
        public Color SkyColor => skyColor;
        public Color BackgroundTint => backgroundTint;
    }
}
