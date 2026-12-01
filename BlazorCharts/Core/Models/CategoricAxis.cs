namespace BlazorGraphs.Core
{
    internal class CategoricAxis : AxisBase
    {
        private List<Tick> ticks;

        public CategoricAxis()
        {
            range = new Interval(0, 0.5);
            ticks = new List<Tick>();
        }

        public void Include(string category)
        {
            range = new Interval(Min, Max + 1);
            UpdateTicks();
            AddTick(category);
        }

        public void IncludeMany(string[] categories)
        {
            range = new Interval(Min, Max + categories.Count());
            UpdateTicks();

            foreach (string category in categories)
            {
                AddTick(category);
            }
        }

        public override IEnumerable<Tick> Ticks()
        {
            return ticks.AsEnumerable();
        }

        private void UpdateTicks()
        {
            for (int t = 0; t < ticks.Count; t++)
            {
                Tick tick = ticks[t];
                tick.RelativePosition = (t + 1 - range.Min) / range.Size;
                ticks[t] = tick;
            }
        }

        private void AddTick(string category)
        {
            ticks.Add(new Tick()
            {
                RelativePosition = (range.Max - 1) / range.Size,
                Label = category,
                IsMaster = true
            });
        }
    }
}
