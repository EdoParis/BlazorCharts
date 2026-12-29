namespace BlazorGraphs.Core
{
    internal class RadialAxis : AxisBase
    {
        private readonly int multiple;

        public RadialAxis()
        {
            range = default;
            multiple = 5;
        }

        public override void Reset()
        {
            range = default;
        }

        public bool Contains(double value)
        {
            return range.Contains(value);
        }

        public void Include(double value)
        {
            if (value < 0 || double.IsNaN(value) || double.IsInfinity(value))
                throw new ArgumentOutOfRangeException(nameof(value));

            double multiplied_value = (int)(value / (multiple * multiple) + 1) * multiple * multiple;
            range = new Interval(0, Math.Max(range.Max, multiplied_value));
        }

        public override List<Tick> Ticks()
        {
            List<Tick> ticks = new List<Tick>();

            if (Size != 0)
            {
                for (double t = Max; t > Min; t -= Size / multiple)
                {
                    double tick_position = (t - Min) / Size;

                    ticks.Add(new Tick()
                    {
                        RelativePosition = tick_position,
                        IsNumeric = true,
                        HasLabel = true,
                        Label = t.ToString("0.####; -0.####; 0.####")
                    });
                }
            }
            return ticks;
        }
    }
}
