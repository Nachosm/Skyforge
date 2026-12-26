namespace Skyforge.Core
{
    /// <summary>Tengelyekkel párhuzamos téglalap világegységben (1 mező = 1 egység).</summary>
    public readonly struct Area
    {
        public readonly float XMin;
        public readonly float YMin;
        public readonly float XMax;
        public readonly float YMax;

        public Area(float xMin, float yMin, float xMax, float yMax)
        {
            XMin = xMin;
            YMin = yMin;
            XMax = xMax;
            YMax = yMax;
        }

        public float Width => XMax - XMin;
        public float Height => YMax - YMin;
        public float CenterX => (XMin + XMax) / 2f;
        public float CenterY => (YMin + YMax) / 2f;

        public bool Overlaps(Area other) =>
            XMin < other.XMax && other.XMin < XMax &&
            YMin < other.YMax && other.YMin < YMax;

        public bool Contains(Area other) =>
            XMin <= other.XMin && other.XMax <= XMax &&
            YMin <= other.YMin && other.YMax <= YMax;
    }
}
