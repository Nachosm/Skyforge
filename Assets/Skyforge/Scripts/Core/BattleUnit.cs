using System;
using System.Collections.Generic;
using System.Linq;

namespace Skyforge.Core
{
    /// <summary>
    /// A haladási irány, egyben a hovatartozás: a saját egységek jobbra, az ellenfelek balra
    /// haladnak. A számérték az x tengely menti előjel.
    /// </summary>
    public enum Heading
    {
        Left = -1,
        Right = 1
    }

    /// <summary>Egy önállóan mozgó szerkezet a harctéren.</summary>
    public class BattleUnit
    {
        // A ledobott szerkezet ekkora sebességre fékezve ér le; a leváló részek szabadon zuhannak. Hangolandó.
        private const float DropArrivalSpeed = 2.5f;

        // Ennyire kell megközelíteni a célmagasságot, hogy az ereszkedés véget érjen.
        private const float ArrivalTolerance = 0.1f;

        // A mélybe eső egységet az emelőereje sem fékezi. Hangolandó.
        private const float AbyssFallSpeed = 9f;

        // Ennyi játékidő után semmisül meg a talajon rekedt, hajtás nélküli egység. Hangolandó.
        private const float StrandedLifetime = 0.5f;

        /// <summary>Egyetlen szerkezet tömege legfeljebb ennyit sebez az anyahajón. Hangolandó.</summary>
        public const float MaxHullDamage = 25f;

        /// <summary>Az átjutó bomba ennyivel sebez többet. Hangolandó.</summary>
        public const float BombDamage = 10f;

        private readonly VerticalMotion vertical;
        private float strandedTime;

        // A lövedék és a főellenség nem a súlya szerint repül, hanem ezen a magasságon marad.
        private float? fixedHeight;

        // A főellenség eddig halad balra, és itt megáll.
        private float holdLeft = float.NegativeInfinity;

        public Structure Structure { get; }
        public Heading Heading { get; }

        /// <summary>A szerkezet 0. oszlopának helye a harctéren.</summary>
        public float X { get; private set; }

        /// <summary>A szerkezet legalsó sorának magassága; 0 a talajon.</summary>
        public float Height => vertical.Height;

        /// <summary>A haladási irányba eső sebesség.</summary>
        public float Speed { get; private set; }
        public bool IsOnGround => vertical.IsOnGround;

        /// <summary>
        /// Van-e a harctérnek talaja; a <see cref="BattleSimulation"/> állítja be. Talaj nélkül
        /// a túl nehéz egység a mélybe zuhan.
        /// </summary>
        public bool HasGround
        {
            get => vertical.HasGround;
            set => vertical.HasGround = value;
        }

        /// <summary>Teljes egészében eltűnt a mélyben.</summary>
        public bool HasFallen => !HasGround &&
            Height + Structure.HighestRow - Structure.LowestRow + 0.5f <= ScreenLayout.View.YMin;

        /// <summary>
        /// Az előjeles vízszintes sebesség; ütközés után a haladási iránnyal ellentétes is
        /// lehet. A függőlegesen ereszkedő szerkezet vízszintesen nem mozdul.
        /// </summary>
        public float VelocityX
        {
            get => (int)Heading * Speed;
            set => Speed = IsDropping ? 0f : (int)Heading * value;
        }

        public float VelocityY
        {
            get => vertical.Velocity;
            set => vertical.Velocity = value;
        }

        /// <summary>Az alkatrész közepének helye a harctéren.</summary>
        public float PartX(StructurePart part) => X + part.Cell.X;
        public float PartY(StructurePart part) => Height + part.Cell.Y - Structure.LowestRow;

        public void Push(float distanceX, float distanceY)
        {
            X += distanceX;
            vertical.Push(distanceY);
        }

        /// <summary>Ütközött már az ellenkező oldal egységével.</summary>
        public bool HasFought { get; set; }

        /// <summary>A főellenség magja; ha elpusztul, vele az egész hajó. Másnál null.</summary>
        public StructurePart Core { get; private set; }
        public bool IsBoss => Core != null;

        /// <summary>Köddé vált: semmivel sem ütközik, így nem is sebezhető.</summary>
        public bool IsEthereal { get; set; }

        /// <summary>A főellenség magját pajzs védi, amíg van generátora.</summary>
        public bool IsShielded => IsBoss && Structure.Has(PartTrait.ShieldGenerator);

        /// <summary>Sebezhető-e most az alkatrész.</summary>
        public bool CanBeDamaged(StructurePart part) => part != Core || !IsShielded;

        /// <summary>Kilőtt lövedék, amely a megadott sorban egyenesen repül.</summary>
        public bool IsProjectile { get; private set; }

        /// <summary>A lövedék és a főellenség a saját oldalának egységein áthalad.</summary>
        public bool PassesThroughAllies => IsProjectile || IsBoss;

        /// <summary>Nem a talajon támaszkodik, ezért a becsapódás és a túlterhelés nem törheti el.</summary>
        public bool IgnoresGroundLoad => IsReinforced || fixedHeight != null;

        /// <summary>A főellenség kísérete vagy egy közönséges ellenfél: se nem lövedék, se nem ő maga.</summary>
        public bool IsEscort => Heading == Heading.Left && !IsProjectile && !IsBoss;

        /// <summary>Van-e alkatrésze a harctér megadott sorában.</summary>
        public bool Occupies(int row) => Structure.Parts.Any(part => Math.Abs(PartY(part) - row) < 0.5f);

        /// <summary>
        /// Igaz, ha az ellenfelet egy saját jármű a jobb szélen teljesen kilökte a harctérről.
        /// A még csak érkező, vagy a lökés ellenére is előre haladó ellenfél nem számít ide.
        /// </summary>
        public bool IsKnockedOut => Heading == Heading.Left && HasFought && !IsBoss && VelocityX > 0f &&
            X + Structure.LeftmostColumn - 0.5f >= ScreenLayout.Battle.XMax;

        /// <summary>
        /// Ennyit vesz el az anyahajótól, ha átér: minél több maradt belőle, annál többet, de
        /// legfeljebb <see cref="MaxHullDamage"/> értéket. A bombák sebzése ehhez jön.
        /// </summary>
        public float BreakthroughDamage =>
            Math.Min(Structure.TotalMass, MaxHullDamage) + BombDamage * CargoOf(Cargo.Bomb).Count();

        /// <summary>Az alkatrészek, amelyek a megadott csomagot viszik.</summary>
        public IEnumerable<StructurePart> CargoOf(Cargo cargo) =>
            Structure.Parts.Where(part => part.Cargo == cargo);

        /// <summary>Az egység összes csomagja.</summary>
        public IEnumerable<Cargo> Cargos =>
            Structure.Parts.Where(part => part.Cargo != Cargo.None).Select(part => part.Cargo);

        /// <summary>
        /// Védett érkezés: a földet érés nem sebzi, és a saját súlya alatt sem törik el, amíg
        /// egy ütközés szét nem szakítja.
        /// </summary>
        public bool IsReinforced { get; private set; }

        /// <summary>
        /// Igaz, ha az egység már egy ideje a talajon van, és nincs, ami mozgassa. Az ilyen
        /// egység működésképtelen, és megsemmisül.
        /// </summary>
        public bool IsStranded => strandedTime >= StrandedLifetime;

        /// <summary>A bevetett szerkezet még ereszkedik; ilyenkor valós időben halad.</summary>
        public bool IsDropping { get; private set; }

        /// <summary>A legutóbbi időlépésben történt földet érés sebessége, egyébként nulla.</summary>
        public float ImpactSpeed { get; private set; }

        public BattleUnit(Structure structure, Heading heading, float x, float height)
            : this(structure, heading, x, new VerticalMotion(height), 0f)
        {
        }

        private BattleUnit(Structure structure, Heading heading, float x, VerticalMotion vertical, float speed)
        {
            Structure = structure;
            Heading = heading;
            X = x;
            Speed = speed;
            this.vertical = vertical;
        }

        /// <summary>A bevetett szerkezet az építőrácson elfoglalt helyéről indul lefelé.</summary>
        public static BattleUnit Drop(Structure structure, bool isReinforced = false)
        {
            var motion = new VerticalMotion(ScreenLayout.BuildRowZeroHeight + structure.LowestRow);
            return new BattleUnit(structure, Heading.Right, 0f, motion, 0f)
            {
                IsDropping = true,
                IsReinforced = isReinforced
            };
        }

        /// <summary>
        /// Az ellenfél a képernyő jobb szélén kívülről érkezik, rögtön a repülési magasságán.
        /// </summary>
        public static BattleUnit Arrive(Structure structure)
        {
            float x = ScreenLayout.View.XMax + 0.5f - structure.LeftmostColumn;
            return new BattleUnit(structure, Heading.Left, x, Lift.TargetHeight(structure));
        }

        /// <summary>Lövedék a megadott helyről, a megadott sorban balra.</summary>
        public static BattleUnit Fire(Structure structure, float x, int row) =>
            new BattleUnit(structure, Heading.Left, x - structure.LeftmostColumn, row)
            {
                fixedHeight = row,
                IsProjectile = true
            };

        /// <summary>A főellenség a jobb szélről érkezik, és a megadott oszlopnál megáll.</summary>
        /// <param name="core">A szerkezet magja.</param>
        /// <param name="holdLeft">A bal széle legfeljebb eddig jön előre.</param>
        public static BattleUnit ArriveBoss(Structure structure, StructurePart core, float holdLeft)
        {
            float x = ScreenLayout.View.XMax + 0.5f - structure.LeftmostColumn;
            return new BattleUnit(structure, Heading.Left, x, 0f)
            {
                fixedHeight = 0f,
                holdLeft = holdLeft,
                Core = core
            };
        }

        /// <summary>
        /// A főellenség másik magasságba megy át. A megadott érték a teljes hajó alja, a már
        /// letört sorok nem számítanak.
        /// </summary>
        public void MoveBossTo(float altitude) => fixedHeight = altitude + Structure.LowestRow;

        /// <summary>
        /// Igaz, ha a szerkezet a haladási irányában teljes egészében elhagyta a harcteret.
        /// A másik oldalon kívül lévő, még csak érkező egység nem számít kilépettnek.
        /// </summary>
        public bool HasLeftBattlefield => Heading == Heading.Right
            ? X + Structure.LeftmostColumn - 0.5f >= ScreenLayout.Battle.XMax
            : X + Structure.RightmostColumn + 0.5f <= ScreenLayout.Battle.XMin;

        /// <param name="gravityPull">Ennyi szinttel húzza lejjebb a gravitáció a szokásos magasságánál; negatív értéknél emeli.</param>
        /// <param name="speedFactor">A végsebesség szorzója.</param>
        public void Step(float deltaTime, float gravityPull = 0f, float speedFactor = 1f)
        {
            float targetHeight = fixedHeight ?? HoverHeight(gravityPull);
            float fallFactor = Lift.FallFactor(Structure);
            float arrivalSpeed = DropArrivalSpeed * fallFactor;
            float fallSpeed = HasGround ? VerticalMotion.MaxSpeed * fallFactor : AbyssFallSpeed;
            ImpactSpeed = IsDropping
                ? vertical.Descend(targetHeight, arrivalSpeed, deltaTime)
                : vertical.Step(targetHeight, deltaTime, fallSpeed);

            // A ledobott szerkezet függőlegesen érkezik, a hajtása csak utána indul el.
            bool hasArrived = IsOnGround ||
                (vertical.IsHoverable(targetHeight) && Height <= targetHeight + ArrivalTolerance);
            if (IsDropping && !hasArrived)
            {
                return;
            }

            if (IsDropping && !IsOnGround)
            {
                // A repülő szerkezet a fékezés végén ne lendüljön a célmagassága alá.
                VelocityY = Math.Max(VelocityY, -arrivalSpeed);
            }

            IsDropping = false;

            float stoppingDistance = Speed > 0f ? Drive.StoppingDistance(Speed) : 0f;
            bool isHolding = X + Structure.LeftmostColumn - stoppingDistance <= holdLeft;
            float targetSpeed = isHolding ? 0f : Drive.TargetSpeed(Structure, IsOnGround) * speedFactor;
            strandedTime = fixedHeight == null && IsOnGround && targetSpeed <= 0f ? strandedTime + deltaTime : 0f;
            Speed = Drive.Approach(Speed, targetSpeed, deltaTime);
            X += (int)Heading * Speed * deltaTime;
        }

        private float HoverHeight(float gravityPull)
        {
            float level = Lift.HoverLevel(Structure) - gravityPull ?? VerticalMotion.Falling;
            level = Math.Min(level, GameRules.BattleRows - (Structure.HighestRow - Structure.LowestRow + 1));
            return HasGround ? Math.Max(0f, level) : level >= 0f ? level : VerticalMotion.Falling;
        }

        /// <summary>A becsapódás elszámolása után hívandó, hogy ne sebezzen kétszer.</summary>
        public void ClearImpact() => ImpactSpeed = 0f;

        /// <summary>Független másolat a jelenlegi állapottal.</summary>
        public BattleUnit Clone()
        {
            Structure structure = Structure.Clone();
            var motion = new VerticalMotion(Height, VelocityY) { HasGround = HasGround };
            return new BattleUnit(structure, Heading, X, motion, Speed)
            {
                Core = IsBoss ? structure.GetPart(Core.Cell) : null,
                IsProjectile = IsProjectile,
                IsEthereal = IsEthereal,
                fixedHeight = fixedHeight,
                holdLeft = holdLeft,
                IsDropping = IsDropping,
                HasFought = HasFought,
                IsReinforced = IsReinforced,
                strandedTime = strandedTime
            };
        }

        /// <summary>
        /// Eltávolítja a megsemmisült alkatrészeket, és a megmaradt összefüggő részeket külön
        /// egységként adja vissza. Minden rész a jelenlegi helyéről, a jelenlegi sebességgel
        /// folytatja, a saját emelőerejével és hajtásával. A főellenségből csak a magot tartalmazó
        /// rész marad meg. Ez az egység utána nem használható.
        /// </summary>
        public List<BattleUnit> BreakApart(IEnumerable<StructurePart> destroyedParts)
        {
            int previousLowestRow = Structure.LowestRow;
            foreach (StructurePart part in destroyedParts)
            {
                Structure.Remove(part);
            }

            var pieces = new List<BattleUnit>();
            foreach (Structure component in Structure.FindComponents())
            {
                if (IsBoss && component.GetPart(Core.Cell) != Core)
                {
                    continue;
                }

                float rise = component.LowestRow - previousLowestRow;
                float height = Height + rise;
                var motion = new VerticalMotion(height, vertical.Velocity) { HasGround = HasGround };
                pieces.Add(new BattleUnit(component, Heading, X, motion, Speed)
                {
                    HasFought = HasFought,
                    Core = Core,
                    IsProjectile = IsProjectile,
                    fixedHeight = fixedHeight + rise,
                    holdLeft = holdLeft
                });
            }

            return pieces;
        }
    }
}
