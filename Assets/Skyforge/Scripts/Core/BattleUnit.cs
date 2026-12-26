namespace Skyforge.Core
{
    /// <summary>A haladási irány; a számérték az x tengely menti előjel.</summary>
    public enum Heading
    {
        Left = -1,
        Right = 1
    }

    /// <summary>Egy önállóan mozgó szerkezet a harctéren.</summary>
    public class BattleUnit
    {
        private readonly VerticalMotion vertical;

        public Structure Structure { get; }
        public Heading Heading { get; }

        /// <summary>A szerkezet 0. oszlopának helye a harctéren.</summary>
        public float X { get; private set; }

        /// <summary>A szerkezet legalsó sorának magassága; 0 a talajon.</summary>
        public float Height => vertical.Height;

        /// <summary>A haladási irányba eső sebesség.</summary>
        public float Speed { get; private set; }
        public bool IsOnGround => vertical.IsOnGround;

        public BattleUnit(Structure structure, Heading heading, float x, float height)
        {
            Structure = structure;
            Heading = heading;
            X = x;
            vertical = new VerticalMotion(height);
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
            vertical.Step(Lift.TargetHeight(Structure), deltaTime);
            Speed = Drive.Approach(Speed, Drive.TargetSpeed(Structure, IsOnGround), deltaTime);
            X += (int)Heading * Speed * deltaTime;
        }
    }
}
