using BlazorGraphs.Core;
using System.Drawing;

namespace BlazorGraphs
{
    public class Bubblegram : ILegend
    {
        private IColorStream palette;
        private List<Serie<Bubblepoint>> series;
        internal bool IsEmpty { get; private set; }
        internal NumericAxis AxisX { get; private set; }
        internal NumericAxis AxisY { get; private set; }
        internal NumericAxis AxisB { get; private set; }
        internal IEnumerable<Serie<Bubblepoint>> Series { get => series.AsReadOnly(); }
        public int SeriesCount { get => series?.Count ?? default; }
        public string TitleX { get; set; }
        public string TitleY { get; set; }

        public Bubblegram(string title_x, string title_y)
        {
            palette = Palettes.Primary;
            series = new List<Serie<Bubblepoint>>();
            AxisX = new NumericAxis();
            AxisY = new NumericAxis();
            AxisB = new NumericAxis();
            IsEmpty = true;
            TitleX = title_x;
            TitleY = title_y;
        }

        public void Clear()
        {
            series.ForEach(s => s?.Clear());
            series.Clear();
            palette.Reset();
            AxisX = new NumericAxis();
            AxisY = new NumericAxis();
            AxisB = new NumericAxis();
            IsEmpty = true;
        }

        public void AddSerie(string label, IEnumerable<Bubblepoint> points) => AddSerie(label, palette.Next(), points);

        public void AddSerie(string label, Color color, IEnumerable<Bubblepoint> points)
        {
            Serie<Bubblepoint> serie = new Serie<Bubblepoint>()
            {
                Label = label,
                Color = color
            };
            serie.AddRange(points);
            if (!serie.IsEmpty)
            {
                AxisX.Include(Interval.From(serie.Data.Select(p => p.X).ToArray()));
                AxisY.Include(Interval.From(serie.Data.Select(p => p.Y).ToArray()));
                AxisB.Include(Interval.From(serie.Data.Select(p => p.Radius).ToArray()));
                IsEmpty = false;
            }
            series.Add(serie);
        }

        public void ApplyPalette(IColorStream colors)
        {
            ArgumentNullException.ThrowIfNull(colors);
            palette = colors.Clone();
            series.ForEach(s => s.Color = palette.Next());
        }

        public IEnumerable<LegendItem> ToLegend()
        {
            return series.Select(s => new LegendItem(s));
        }
    }
}
