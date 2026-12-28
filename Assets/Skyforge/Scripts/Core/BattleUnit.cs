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

        // Ennyi játékidő után semmisül meg a talajon rekedt, hajtás nélküli egység. Hangolandó.
        private const float StrandedLifetime = 0.5f;

        /// <summary>Egyetlen szerkezet tömege legfeljebb ennyit sebez az anyahajón. Hangolandó.</summary>
        public const float MaxHullDamage = 25f;

        /// <summary>Az átjutó bomba ennyivel sebez többet. Hangolandó.</summary>
        public const float BombDamage = 10f;

        private readonly VerticalMotion vertical;
        private float strandedTime;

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

        /// <summary>
        /// Igaz, ha az ellenfelet egy saját jármű a jobb szélen teljesen kilökte a harctérről.
        /// A még csak érkező, vagy a lökés ellenére is előre haladó ellenfél nem számít ide.
        /// </summary>
        public bool IsKnockedOut => Heading == Heading.Left && HasFought && VelocityX > 0f &&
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

        /// <summary>
        /// Igaz, ha a szerkezet a haladási irányában teljes egészében elhagyta a harcteret.
        /// A másik oldalon kívül lévő, még csak érkező egység nem számít kilépettnek.
        /// </summary>
        public bool HasLeftBattlefield => Heading == Heading.Right
            ? X + Structure.LeftmostColumn - 0.5f >= ScreenLayout.Battle.XMax
            : X + Structure.RightmostColumn + 0.5f <= ScreenLayout.Battle.XMin;

        public void Step(float deltaTime)
        {
            float targetHeight = Lift.TargetHeight(Structure);
            float fallFactor = Lift.FallFactor(Structure);
            float arrivalSpeed = DropArrivalSpeed * fallFactor;
            ImpactSpeed = IsDropping
                ? vertical.Descend(targetHeight, arrivalSpeed, deltaTime)
                : vertical.Step(targetHeight, deltaTime, VerticalMotion.MaxSpeed * fallFactor);

            // A ledobott szerkezet függőlegesen érkezik, a hajtása csak utána indul el.
            bool hasArrived = targetHeight > 0f ? Height <= targetHeight + ArrivalTolerance : IsOnGround;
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

            float targetSpeed = Drive.TargetSpeed(Structure, IsOnGround);
            strandedTime = IsOnGround && targetSpeed <= 0f ? strandedTime + deltaTime : 0f;
            Speed = Drive.Approach(Speed, targetSpeed, deltaTime);
            X += (int)Heading * Speed * deltaTime;
        }

        /// <summary>A becsapódás elszámolása után hívandó, hogy ne sebezzen kétszer.</summary>
        public void ClearImpact() => ImpactSpeed = 0f;

        /// <summary>Független másolat a jelenlegi állapottal.</summary>
        public BattleUnit Clone() =>
            new BattleUnit(Structure.Clone(), Heading, X, new VerticalMotion(Height, VelocityY), Speed)
            {
                IsDropping = IsDropping,
                HasFought = HasFought,
                IsReinforced = IsReinforced,
                strandedTime = strandedTime
            };

        /// <summary>
        /// Eltávolítja a megsemmisült alkatrészeket, és a megmaradt összefüggő részeket külön
        /// egységként adja vissza. Minden rész a jelenlegi helyéről, a jelenlegi sebességgel
        /// folytatja, a saját emelőerejével és hajtásával. Ez az egység utána nem használható.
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
                float height = Height + component.LowestRow - previousLowestRow;
                var motion = new VerticalMotion(height, vertical.Velocity);
                pieces.Add(new BattleUnit(component, Heading, X, motion, Speed) { HasFought = HasFought });
            }

            return pieces;
        }
    }
}
