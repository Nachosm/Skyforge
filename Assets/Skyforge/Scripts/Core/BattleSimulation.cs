using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Skyforge.Core
{
    /// <summary>A harctér összes egysége, fix időlépéssel léptetve.</summary>
    public class BattleSimulation
    {
        /// <summary>Ennyi életerőt ad egy javítókészlet. Hangolandó.</summary>
        public const float RepairAmount = 25f;

        // Talaj nélkül a kiszabadult jutalom legalább ezen a szinten lebeg, hogy elérhető maradjon. Hangolandó.
        private const float LowestAbyssReward = 2f;

        // A lézerkapu sebzése játékidő-másodpercenként. Hangolandó.
        private const float LaserDamage = 45f;

        // A gyorsforgalmi sávban haladó saját egységek végsebességének szorzója. Hangolandó.
        private const float FastLaneSpeed = 1.6f;

        private readonly List<BattleUnit> units = new List<BattleUnit>();
        private readonly List<Pickup> pickups = new List<Pickup>();
        private readonly Action<string> log;
        private int stepCount;

        /// <param name="log">Az események naplózója; elhagyható, például az előnézetnél.</param>
        /// <param name="hasGround">Van-e talaj; nélküle a túl nehéz egységek a mélybe zuhannak.</param>
        public BattleSimulation(Action<string> log = null, bool hasGround = true)
        {
            this.log = log;
            HasGround = hasGround;
        }

        public bool HasGround { get; }

        /// <summary>Most ennyi szinttel húzza lejjebb a gravitáció a saját egységeket; a negatív érték emeli.</summary>
        public float GravityPull { get; set; }

        /// <summary>A saját egységek végsebességének szorzója; az altató bűbáj és az elektromágneses impulzus csökkenti.</summary>
        public float OwnSpeedFactor { get; set; } = 1f;

        /// <summary>A gyorsforgalmi sáv alsó sora; null, ha a pályán nincs ilyen.</summary>
        public int? FastLaneRow { get; set; }

        /// <summary>A most bekapcsolt lézerkapu; null, ha nincs.</summary>
        public LaserBeam? Laser { get; set; }

        public IReadOnlyList<BattleUnit> Units => units;
        public IReadOnlyList<Pickup> Pickups => pickups;
        public Mothership Mothership { get; } = new Mothership();

        /// <summary>Egy saját jármű felszedte a jutalmat.</summary>
        public event Action<Pickup> PickupCollected;

        /// <summary>Jutalom jelent meg a harctéren.</summary>
        public event Action<Pickup> PickupSent;

        /// <summary>Egy ellenfél átjutott a bal oldalon, és megsebezte az anyahajót.</summary>
        public event Action<BattleUnit> BrokeThrough;

        /// <summary>A szimuláció kezdete óta eltelt idő másodpercben.</summary>
        public float Time => stepCount * GameRules.FixedTimeStep;

        public void Add(BattleUnit unit)
        {
            unit.HasGround = HasGround;
            units.Add(unit);
        }

        /// <summary>Jutalom indul a képernyő jobb szélén kívülről.</summary>
        public Pickup SendPickup(PickupType type, int row) =>
            AddPickup(type, ScreenLayout.View.XMax + 0.5f, row);

        private Pickup AddPickup(PickupType type, float x, float height)
        {
            var pickup = new Pickup(type, x, height);
            pickups.Add(pickup);
            PickupSent?.Invoke(pickup);
            return pickup;
        }

        /// <summary>Az elpusztult alkatrészeken szállított jutalmak kiszabadulnak.</summary>
        private void ReleaseRewards(BattleUnit unit, IEnumerable<StructurePart> destroyed)
        {
            foreach (StructurePart part in destroyed)
            {
                if (part.Cargo.IsReward())
                {
                    float x = Math.Min(unit.PartX(part), ScreenLayout.Battle.XMax);
                    float height = HasGround ? unit.PartY(part) : Math.Max(LowestAbyssReward, unit.PartY(part));
                    AddPickup((PickupType)part.Cargo, x, height);
                    Log($"Kiszabadult jutalom: {part.Cargo}.");
                }
            }
        }

        /// <summary>
        /// Független másolat napló és jutalmak nélkül; a léptetése nem hat erre a csatára.
        /// </summary>
        public BattleSimulation Clone()
        {
            var clone = new BattleSimulation(null, HasGround)
            {
                stepCount = stepCount, GravityPull = GravityPull, Laser = Laser, OwnSpeedFactor = OwnSpeedFactor,
                FastLaneRow = FastLaneRow
            };
            foreach (BattleUnit unit in units)
            {
                clone.Add(unit.Clone());
            }

            return clone;
        }

        /// <summary>Egy <see cref="GameRules.FixedTimeStep"/> hosszú időlépés minden egységnek.</summary>
        public void Step()
        {
            StepDrops();
            StepBattle();
        }

        /// <summary>
        /// Egy időlépés csak az ereszkedő szerkezeteknek. Külön hívható, így a ledobás a csata
        /// tempójától függetlenül gyors maradhat.
        /// </summary>
        public void StepDrops()
        {
            if (!units.Exists(unit => unit.IsDropping))
            {
                return;
            }

            foreach (BattleUnit unit in units)
            {
                if (unit.IsDropping)
                {
                    StepUnit(unit);
                }
            }

            ResolveGroundContact();
            ResolveCollisions();
            RemoveFallenUnits();
        }

        /// <summary>Egy időlépés a harctér többi egységének.</summary>
        public void StepBattle()
        {
            stepCount++;
            foreach (BattleUnit unit in units)
            {
                if (!unit.IsDropping)
                {
                    StepUnit(unit);
                }
            }

            ResolveGroundContact();
            ResolveCollisions();
            ApplyLaser();
            RemoveStrandedUnits();
            RemoveFallenUnits();
            RemoveKnockedOutEnemies();
            RemoveUnitsThatLeft();
            StepPickups();
        }

        private void StepUnit(BattleUnit unit) =>
            unit.Step(GameRules.FixedTimeStep, IsPulled(unit) ? GravityPull : 0f, SpeedFactorOf(unit));

        private float SpeedFactorOf(BattleUnit unit) =>
            (IsSlowed(unit) ? OwnSpeedFactor : 1f) * (IsInFastLane(unit) ? FastLaneSpeed : 1f);

        /// <summary>Saját egység, amelynek legalább egy alkatrésze a gyorsforgalmi sávban van.</summary>
        public bool IsInFastLane(BattleUnit unit) =>
            FastLaneRow is int row && unit.Heading == Heading.Right &&
            unit.Structure.Parts.Any(part => unit.PartY(part) >= row - 0.5f && unit.PartY(part) < row + TrafficLane.Height - 0.5f);

        private static bool IsSlowed(BattleUnit unit) =>
            unit.Heading == Heading.Right && !unit.Structure.Has(PartTrait.Awake);

        private static bool IsPulled(BattleUnit unit) =>
            unit.Heading == Heading.Right && !unit.Structure.Has(PartTrait.Stabilizer);

        /// <summary>A lézerkapu a sugárban lévő saját alkatrészeket sebzi; a tükör és a szomszédai épek maradnak.</summary>
        private void ApplyLaser()
        {
            if (!(Laser is LaserBeam beam))
            {
                return;
            }

            for (int i = units.Count - 1; i >= 0; i--)
            {
                BattleUnit unit = units[i];
                if (unit.Heading != Heading.Right || unit.IsDropping)
                {
                    continue;
                }

                var destroyed = new List<StructurePart>();
                foreach (StructurePart part in unit.Structure.Parts)
                {
                    if (beam.Touches(unit.PartX(part), unit.PartY(part)) && !unit.Structure.IsMirrored(part))
                    {
                        part.TakeDamage(LaserDamage * GameRules.FixedTimeStep);
                        if (part.IsDestroyed)
                        {
                            destroyed.Add(part);
                        }
                    }
                }

                if (destroyed.Count > 0)
                {
                    ReplaceWithPieces(i, destroyed, "Lézer");
                }
            }
        }

        /// <summary>
        /// A becsapódás és a túlterhelés törései. Időlépésenként egy töréshullám van: a leváló
        /// részek leesnek, és földet éréskor újra ellenőrizzük őket, így az omlás fokozatos.
        /// Minden hullám legalább egy alkatrészt elpusztít, ezért az omlás biztosan véget ér.
        /// </summary>
        private void ResolveGroundContact()
        {
            for (int i = units.Count - 1; i >= 0; i--)
            {
                BattleUnit unit = units[i];
                if (!unit.IsOnGround)
                {
                    continue;
                }

                if (unit.IgnoresGroundLoad)
                {
                    unit.ClearImpact();
                    continue;
                }

                string cause = "Becsapódás";
                List<StructurePart> destroyed = Landing.ApplyDamage(unit.Structure, unit.ImpactSpeed);
                unit.ClearImpact();
                if (destroyed.Count == 0)
                {
                    cause = "Túlterhelés";
                    destroyed = StructuralLoad.FindOverloaded(unit.Structure);
                }

                if (destroyed.Count > 0)
                {
                    ReplaceWithPieces(i, destroyed, cause);
                }
            }
        }

        /// <summary>
        /// Minden egységpárt egyszer vizsgál. A megsemmisült alkatrészek csak az összes
        /// ütközés elszámolása után esnek ki, így a sebzés kölcsönös, és nem függ a sorrendtől.
        /// </summary>
        private void ResolveCollisions()
        {
            bool anyCollision = false;
            for (int i = 0; i < units.Count; i++)
            {
                for (int j = i + 1; j < units.Count; j++)
                {
                    if (units[i].IsEthereal || units[j].IsEthereal)
                    {
                        continue;
                    }

                    bool areAllies = units[i].Heading == units[j].Heading;
                    if (areAllies && (units[i].PassesThroughAllies || units[j].PassesThroughAllies))
                    {
                        continue;
                    }

                    float speed = Collision.Resolve(units[i], units[j]);
                    if (speed > 0f)
                    {
                        anyCollision = true;
                        if (!areAllies)
                        {
                            units[i].HasFought = true;
                            units[j].HasFought = true;
                        }

                        Log($"Ütközés {speed.ToString("0.0", CultureInfo.InvariantCulture)} mező/s sebességgel.");
                    }
                }
            }

            if (!anyCollision)
            {
                return;
            }

            bool isBossLost = false;
            for (int i = units.Count - 1; i >= 0; i--)
            {
                List<StructurePart> destroyed = units[i].Structure.Parts.Where(part => part.IsDestroyed).ToList();
                if (destroyed.Count > 0)
                {
                    isBossLost |= units[i].IsBoss && units[i].Core.IsDestroyed;
                    ReplaceWithPieces(i, destroyed, "Ütközés");
                }
            }

            if (isBossLost)
            {
                // A zászlóhajó irányítása nélkül a kísérete és a lövedékei is megsemmisülnek.
                units.RemoveAll(unit => unit.Heading == Heading.Left);
                Log("A főellenség megsemmisült.");
            }
        }

        private void ReplaceWithPieces(int unitIndex, List<StructurePart> destroyed, string cause)
        {
            ReleaseRewards(units[unitIndex], destroyed);
            List<BattleUnit> pieces = units[unitIndex].BreakApart(destroyed);
            units.RemoveAt(unitIndex);
            units.InsertRange(unitIndex, pieces);
            Log($"{cause} miatt eltört {destroyed.Count} alkatrész, {pieces.Count} rész maradt.");
        }

        private void RemoveStrandedUnits()
        {
            units.RemoveAll(unit =>
            {
                if (unit.IsStranded)
                {
                    ReleaseRewards(unit, unit.Structure.Parts);
                    Log($"Egy {unit.Structure.Parts.Count} alkatrészes, mozgásképtelen rész megsemmisült.");
                }

                return unit.IsStranded;
            });
        }

        private void RemoveFallenUnits()
        {
            units.RemoveAll(unit =>
            {
                if (unit.HasFallen)
                {
                    ReleaseRewards(unit, unit.Structure.Parts);
                    Log($"Egy {unit.Structure.Parts.Count} alkatrészes egység a mélybe zuhant.");
                }

                return unit.HasFallen;
            });
        }

        private void RemoveKnockedOutEnemies()
        {
            units.RemoveAll(unit =>
            {
                if (unit.IsKnockedOut)
                {
                    ReleaseRewards(unit, unit.Structure.Parts);
                    Log($"Egy {unit.Structure.Parts.Count} alkatrészes ellenfél a pályáról kilökve megsemmisült.");
                }

                return unit.IsKnockedOut;
            });
        }

        private void RemoveUnitsThatLeft()
        {
            units.RemoveAll(unit =>
            {
                if (!unit.HasLeftBattlefield)
                {
                    return false;
                }

                int partCount = unit.Structure.Parts.Count;
                if (unit.Heading == Heading.Right)
                {
                    Log($"Egy {partCount} alkatrészes saját egység elhagyta a harcteret a jobb oldalon.");
                }
                else
                {
                    float damage = unit.BreakthroughDamage;
                    Mothership.TakeDamage(damage);
                    BrokeThrough?.Invoke(unit);
                    Log($"Egy {partCount} alkatrészes ellenfél áttört a bal oldalon, az anyahajó sebzése: {damage:0}.");
                }

                return true;
            });
        }

        private void StepPickups()
        {
            for (int i = pickups.Count - 1; i >= 0; i--)
            {
                Pickup pickup = pickups[i];
                pickup.Step(GameRules.FixedTimeStep);
                if (IsTouchedByOwnUnit(pickup))
                {
                    pickups.RemoveAt(i);
                    if (pickup.Type == PickupType.Repair)
                    {
                        Mothership.Repair(RepairAmount);
                    }

                    Log($"Felszedett jutalom: {pickup.Type}.");
                    PickupCollected?.Invoke(pickup);
                }
                else if (pickup.X + 0.5f <= ScreenLayout.Battle.XMin)
                {
                    pickups.RemoveAt(i);
                }
            }
        }

        private bool IsTouchedByOwnUnit(Pickup pickup) => units.Exists(unit =>
            unit.Heading == Heading.Right &&
            unit.Structure.Parts.Any(part =>
                Math.Abs(unit.PartX(part) - pickup.X) < 1f &&
                Math.Abs(unit.PartY(part) - pickup.Height) < 1f));

        private void Log(string message) =>
            log?.Invoke($"[{Time.ToString("0.00", CultureInfo.InvariantCulture)} s] {message}");
    }
}
