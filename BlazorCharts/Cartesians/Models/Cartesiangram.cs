using BlazorGraphs.Core;
using System.Drawing;

namespace BlazorGraphs
{
    public class Cartesiangram : ILegend
    {
        private IColorStream palette;
        private List<Serie<Datapoint>> series;
        internal Boolean IsEmpty { get; private set; }
        internal NumericAxis AxisX { get; private set; }
        internal NumericAxis AxisY { get; private set; }
        internal IEnumerable<Serie<Datapoint>> Series { get => series.AsReadOnly(); }
        public Int32 SeriesCount { get => series?.Count ?? default; }
        public String TitleX { get; set; }
        public String TitleY { get; set; }

        public Cartesiangram(string title_x, string title_y)
        {
            palette = Palettes.Primary;
            series = new List<Serie<Datapoint>>();
            AxisX = new NumericAxis();
            AxisY = new NumericAxis();
            IsEmpty = true;
            TitleX = title_x;
            TitleY = title_y;
        }

        public void Clear()
        {
            AxisX = new NumericAxis();
            AxisY = new NumericAxis();
            series.ForEach(s => s?.Clear());
            series.Clear();
            palette.Reset();
            IsEmpty = true;
        }

        public void AddSerie(string label, IEnumerable<Datapoint> points) => AddSerie(label, palette.Next(), points);

        public void AddSerie(string label, Color color, IEnumerable<Datapoint> points)
        {
            Serie<Datapoint> serie = new Serie<Datapoint>()
            {
                Label = label,
                Color = color
            };
            serie.AddRange(points);
            if (!serie.IsEmpty)
            {
                AxisX.Include(Interval.From(serie.Data.Select(p => p.X).ToArray()));
                AxisY.Include(Interval.From(serie.Data.Select(p => p.Y).ToArray()));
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
