namespace BlazorGraphs.Core
{
    internal class CategoricAxis : AxisBase
    {
        private readonly List<String> labels;
        public IEnumerable<String> Labels { get => labels.AsReadOnly(); }
        public Int32 LabelsCount { get => labels?.Count ?? default; }

        public CategoricAxis()
        {
            range = new Interval(0, 0);
            labels = new List<String>();
        }

        public override void Reset()
        {
            range = new Interval(0, 0);
            labels.Clear();
        }

        public void Include(string category)
        {
            range = new Interval(Min, Max + 1);
            labels.Add(category);
        }

        public void IncludeMany(string[] categories)
        {
            labels.AddRange(categories);
            range = new Interval(Min, Max + categories.Length);
        }

        public override IEnumerable<Tick> Ticks()
        {
            List<Tick> ticks = new List<Tick>();

            ticks.Add(new Tick()
            {
                RelativePosition = 0,
                IsMaster = true
            });

            for (int i = 0; i < labels.Count; i++)
            {
                ticks.Add(new Tick()
                {
                    RelativePosition = (i + 0.5) / labels.Count,
                    Label = labels[i],
                    OnlyLabel = true,
                    IsMaster = true
                });

                ticks.Add(new Tick()
                {
                    RelativePosition = (i + 1.0) / labels.Count,
                    IsMaster = true
                });
            }
            return ticks;
        }
    }
}
