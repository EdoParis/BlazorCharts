namespace BlazorGraphs
{
    public struct MarkerSettings : IEquatable<MarkerSettings>
    {
        public DataMarker Data { get; set; }
        public SeriesMarker Series { get; set; }

        #region EQUALITY

        public override int GetHashCode()
        {
            return HashCode.Combine(Data, Series);
        }

        public override bool Equals(object obj)
        {
            return obj is MarkerSettings other && Equals(other);
        }

        public bool Equals(MarkerSettings other)
        {
            return Data == other.Data &&
                   Series == other.Series;
        }

        public static bool operator ==(MarkerSettings left, MarkerSettings right) => left.Equals(right);
        public static bool operator !=(MarkerSettings left, MarkerSettings right) => !left.Equals(right);

        #endregion

        public static MarkerSettings Circle
        {
            get => new MarkerSettings()
            {
                Data = DataMarker.Circle,
                Series = SeriesMarker.Circle
            };
        }

        public static MarkerSettings Square
        {
            get => new MarkerSettings()
            {
                Data = DataMarker.Square,
                Series = SeriesMarker.Square
            };
        }

        public static MarkerSettings Diamond
        {
            get => new MarkerSettings()
            {
                Data = DataMarker.Diamond,
                Series = SeriesMarker.Diamond
            };
        }

        public static MarkerSettings Triangle
        {
            get => new MarkerSettings()
            {
                Data = DataMarker.Triangle,
                Series = SeriesMarker.Triangle
            };
        }

        public static MarkerSettings Cross
        {
            get => new MarkerSettings()
            {
                Data = DataMarker.Cross,
                Series = SeriesMarker.Cross
            };
        }

        public static MarkerSettings Plus
        {
            get => new MarkerSettings()
            {
                Data = DataMarker.Plus,
                Series = SeriesMarker.Plus
            };
        }

        public static MarkerSettings Sparkle
        {
            get => new MarkerSettings()
            {
                Data = DataMarker.Sparkle,
                Series = SeriesMarker.Sparkle
            };
        }
    }
}
