using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Futtatja a harctér szimulációját, és az alkatrészek látványát a szimulált helyükre
    /// mozgatja. A csata a <see cref="GamePace"/> szerint lassított, a ledobás valós idejű.
    /// </summary>
    public class BattleRunner : MonoBehaviour
    {
        /// <summary>Egy alkatrész látványa és a két legutóbbi időlépésben elfoglalt helye.</summary>
        private class PartView
        {
            public PartVisual Visual;
            public Heading Heading;
            public float Durability;
            public Vector3 Previous;
            public Vector3 Current;
        }

        /// <summary>A pálya sebessége a teljes tempónál, mező/s. Hangolandó.</summary>
        private const float GroundSpeed = 5f;

        // A hologram villódzása. Hangolandó.
        private const float HologramBlinksPerSecond = 9f;

        [SerializeField] private LevelList levels;
        [SerializeField] private PartCollection partCollection;
        [SerializeField] private BattleEffects effects;

        [Tooltip("A varázsvilágban a járművek alját tartó felhő.")]
        [SerializeField] private GameObject cloudPrefab;

        private readonly Dictionary<StructurePart, PartView> partViews = new Dictionary<StructurePart, PartView>();
        private readonly HashSet<StructurePart> aliveParts = new HashSet<StructurePart>();
        private readonly List<StructurePart> removedParts = new List<StructurePart>();
        private float unsimulatedBattleTime;
        private float unsimulatedDropTime;

        private BattleSimulation simulation;
        private LevelDefinition level;

        public BattleSimulation Simulation =>
            simulation ??= new BattleSimulation(message => Debug.Log(message), Level.HasGround);

        /// <summary>A csata pályája; akkor sem változik, ha közben már egy másik pálya indul.</summary>
        public LevelDefinition Level => level != null ? level : level = GameSession.IsPrologue ? levels.Prologue : levels.Levels[GameSession.LevelIndex];

        /// <summary>A játékos által erre a pályára választott alkatrészek.</summary>
        public IReadOnlyList<PartDefinition> Parts => IsPrologue
            ? Level.Parts
            : partCollection.GetLoadout(GameSession.LevelIndex, Level);

        /// <summary>Az irányítást tanító gyakorlópálya.</summary>
        public bool IsPrologue => Level == levels.Prologue;

        /// <summary>A következő pálya új és továbbfejlesztett eszközei; üres, ha nincs ilyen.</summary>
        public string DescribeNextParts() => HasNextLevel
            ? partCollection.ListNew(GameSession.LevelIndex + 1, levels.Levels[GameSession.LevelIndex + 1])
            : string.Empty;
        public bool HasNextLevel => !IsPrologue && GameSession.LevelIndex + 1 < levels.Levels.Count;

        /// <summary>Ezzel a pályával egy fejezet is véget ér, és van következő.</summary>
        public bool EndsChapter => HasNextLevel && levels.IsLastOfChapter(GameSession.LevelIndex);

        /// <summary>A csata jelenlegi tempója a valós időhöz képest.</summary>
        public float Pace => GamePace.At(Stage, StageCount, Level.StartPace, Level.FinalPace);

        /// <summary>A szünetekkel elválasztott szakasz, 0-tól; szakaszonként gyorsul a csata.</summary>
        public int Stage { get; private set; }
        public int StageCount { get; private set; } = 1;

        /// <summary>A legutóbbi időlépés óta eltelt, még nem szimulált játékidő.</summary>
        public float UnsimulatedBattleTime => unsimulatedBattleTime;

        /// <summary>A játékos kibírta az összes hullámot.</summary>
        public bool IsWon { get; private set; }

        /// <summary>Győzelem, vagy elpusztult az anyahajó; a harctér megáll.</summary>
        public bool IsOver => IsWon || Simulation.Mothership.IsDestroyed;

        /// <summary>Az anyahajó által megtett látszólagos út; eszerint mozog a pálya.</summary>
        public float TravelledDistance { get; private set; }

        public void DeclareVictory() => IsWon = true;

        public void EnterStage(int stage, int stageCount)
        {
            Stage = stage;
            StageCount = stageCount;
        }

        /// <summary>Egységet ad a harctérhez; a látványelemek innentől ehhez az objektumhoz tartoznak.</summary>
        public void Add(BattleUnit unit, IReadOnlyDictionary<GridCell, Transform> visualsByCell)
        {
            foreach (StructurePart part in unit.Structure.Parts)
            {
                Transform visual = visualsByCell[part.Cell];
                visual.SetParent(transform, worldPositionStays: true);
                Vector3 position = PositionOf(unit, part);
                visual.position = position;
                if (Level.Toolkit == Toolkit.Magic && unit.Heading == Heading.Right && part.Cell.Y == unit.Structure.LowestRow)
                {
                    Instantiate(cloudPrefab, visual);
                }

                partViews.Add(part, new PartView
                {
                    Visual = visual.GetComponent<PartVisual>(),
                    Heading = unit.Heading,
                    Durability = part.Durability,
                    Previous = position,
                    Current = position
                });
            }

            Simulation.Add(unit);
        }

        private void Update()
        {
            if (IsOver)
            {
                return;
            }

            TravelledDistance += GroundSpeed * Pace * Time.deltaTime;
            unsimulatedDropTime += Time.deltaTime;
            while (unsimulatedDropTime >= GameRules.FixedTimeStep)
            {
                unsimulatedDropTime -= GameRules.FixedTimeStep;
                Simulation.StepDrops();
                RecordPositions(ofDroppingUnits: true);
            }

            unsimulatedBattleTime += Time.deltaTime * Pace;
            while (unsimulatedBattleTime >= GameRules.FixedTimeStep && !IsOver)
            {
                unsimulatedBattleTime -= GameRules.FixedTimeStep;
                Simulation.StepBattle();
                RecordPositions(ofDroppingUnits: false);
            }

            MoveVisuals();
            RemoveVisualsOfLostParts();
        }

        private void RecordPositions(bool ofDroppingUnits)
        {
            foreach (BattleUnit unit in Simulation.Units)
            {
                if (unit.IsDropping != ofDroppingUnits)
                {
                    continue;
                }

                foreach (StructurePart part in unit.Structure.Parts)
                {
                    PartView view = partViews[part];
                    view.Previous = view.Current;
                    view.Current = PositionOf(unit, part);
                }
            }
        }

        /// <summary>A két utolsó időlépés között simít, hogy a lassított csata se akadozzon.</summary>
        private void MoveVisuals()
        {
            float dropBlend = unsimulatedDropTime / GameRules.FixedTimeStep;
            float battleBlend = unsimulatedBattleTime / GameRules.FixedTimeStep;
            aliveParts.Clear();

            // A nagyvárosban az eltűnő főellenség helyén a villódzó hologramja látszik.
            bool isEtherealVisible = Level.Scenery == Scenery.City &&
                Mathf.Repeat(Time.time * HologramBlinksPerSecond, 1f) < 0.5f;
            foreach (BattleUnit unit in Simulation.Units)
            {
                float blend = unit.IsDropping ? dropBlend : battleBlend;

                // A saját járművek a mozgó talajhoz képest is haladnak, a kerekük gyorsabban forog.
                float visibleSpeed = unit.Heading == Heading.Right ? unit.Speed + GroundSpeed : unit.Speed;
                foreach (StructurePart part in unit.Structure.Parts)
                {
                    aliveParts.Add(part);
                    PartView view = partViews[part];
                    view.Visual.gameObject.SetActive(!unit.IsEthereal || isEtherealVisible);
                    view.Visual.transform.position = Vector3.Lerp(view.Previous, view.Current, blend);
                    view.Visual.Animate(visibleSpeed * Pace, unit.IsOnGround, Time.deltaTime);
                    ShowDamage(view, part);
                }
            }
        }

        private void ShowDamage(PartView view, StructurePart part)
        {
            if (part.Durability < view.Durability)
            {
                effects.PartHit(view.Visual.transform.position);
            }

            view.Durability = part.Durability;
            view.Visual.ShowHealth(part.Durability / part.Stats.Durability);
        }

        private void RemoveVisualsOfLostParts()
        {
            removedParts.Clear();
            foreach (StructurePart part in partViews.Keys)
            {
                if (!aliveParts.Contains(part))
                {
                    removedParts.Add(part);
                }
            }

            foreach (StructurePart part in removedParts)
            {
                // Aki a haladási irányában hagyja el a harcteret, az kilépett. A többi felrobbant,
                // a jobb szélen kilökött ellenfél is.
                PartView view = partViews[part];
                Vector3 position = view.Visual.transform.position;
                bool hasLeft = view.Heading == Heading.Right
                    ? position.x >= ScreenLayout.Battle.XMax
                    : position.x <= ScreenLayout.Battle.XMin;
                if (!hasLeft)
                {
                    effects.PartDestroyed(position);
                }

                Destroy(partViews[part].Visual.gameObject);
                partViews.Remove(part);
            }
        }

        private static Vector3 PositionOf(BattleUnit unit, StructurePart part) =>
            new Vector3(unit.PartX(part), unit.PartY(part), 0f);
    }
}
