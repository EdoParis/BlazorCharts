namespace BlazorGraphs.Core
{
    internal class NormalizedAxis : AxisBase
    {
        private readonly int multiple;
        private bool is_default;

        public NormalizedAxis()
        {
            range = default;
            is_default = true;
            multiple = 5;
        }

        public NormalizedAxis(double min, double max) : this()
        {
            range = new Interval(min, max);
            is_default = false;
        }

        public NormalizedAxis(Interval interval) : this()
        {
            range = interval;
            is_default = false;
        }

        public override void Reset()
        {
            range = default;
            is_default = true;
        }

        public bool Contains(double value)
        {
            return range.Contains(value);
        }

        public void Include(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new ArgumentOutOfRangeException(nameof(value));

            if (is_default)
            {
                range = new Interval(value, value);
            }
            else
            {
                range = new Interval(Math.Min(range.Min, value), 
                                     Math.Max(range.Max, value));
            }
            is_default = false;
        }

        public void Include(Interval r)
        {
            if (is_default)
                range = r;
            else
            {
                range = Interval.Merge(range, r);
            }
            is_default = false;
        }

        public override List<Tick> Ticks()
        {
            List<Tick> ticks = new List<Tick>();

            if (Max != Min)
            {
                double step = 100 * Size / multiple;

                if (step % multiple > multiple / 2)
                    step = step - step % multiple + multiple;
                else
                    step = step - step % multiple;

                if (step <= 0)
                    step = 100;

                double ending_ticks = Max;
                double starting_ticks = Min < 0 ? Min - Min % (step / 100) - (step / 100) : 
                                                  Min - Min % (step / 100);

                for (double t = starting_ticks; t <= ending_ticks; t += step / 100)
                {
                    double? last_tick = null;

                    for (int i = 0; i < multiple; i++)
                    {
                        double tick_value = t + i * step / multiple / 100;
                        double tick_position = (tick_value - Min) / Size;

                        if (tick_value != last_tick && range.Contains(tick_value))
                        {
                            ticks.Add(new Tick()
                            {
                                RelativePosition = tick_position,
                                IsNumeric = true,
                                HasLabel = i == 0,
                                Label = i == 0 ? tick_value.ToString("0%; -0%; 0%") : null
                            });
                            last_tick = tick_value;
                        }
                    }
                }
            }
            return ticks;
        }
    }
}
