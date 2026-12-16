using BlazorGraphs.Core;
using System.Drawing;

namespace BlazorGraphs
{
    public class BarSeriesgram : ILegend
    {
        private IColorStream palette;
        private List<Serie<Bar>> series;
        private List<Double> positive_cumulative;
        private List<Double> negative_cumulative;
        internal CategoricAxis LabelAxis { get; private set; }
        internal NumericAxis GroupedAxis { get; private set; }
        internal NumericAxis StackedAxis { get; private set; }
        internal NormalizedAxis PercentAxis { get; private set; }
        internal Boolean IsEmpty { get; private set; }
        internal IEnumerable<Serie<Bar>> Series { get => series.AsReadOnly(); }
        public Int32 SeriesCount { get => series?.Count ?? default; }
        public Int32 GroupsCount { get; private set; }
        public String Title { get; set; }

        public BarSeriesgram(string title)
        {
            palette = Palettes.Primary;
            positive_cumulative = new List<double>();
            negative_cumulative = new List<double>();
            series = new List<Serie<Bar>>();
            LabelAxis = new CategoricAxis();
            GroupedAxis = new NumericAxis();
            StackedAxis = new NumericAxis();
            PercentAxis = new NormalizedAxis();
            Title = title;
            IsEmpty = true;
        }

        public BarSeriesgram(string title, params string[] categories) : this(title)
        {
            ArgumentNullException.ThrowIfNull(categories);
            ArgumentOutOfRangeException.ThrowIfEqual(categories.Length, 0);
            LabelAxis.IncludeMany(categories);
            positive_cumulative.AddRange(Enumerable.Repeat(0.0, categories.Length));
            negative_cumulative.AddRange(Enumerable.Repeat(0.0, categories.Length));
            GroupsCount = categories.Length;
        }

        internal double TotalAt(int group_id)
        {
            double total = 0;

            foreach(Serie<Bar> serie in series)
            {
                total += Math.Abs(serie.At(group_id).Value);
            }
            return total;
        }

        public void Clear()
        {
            series.ForEach(s => s.Clear());
            series.Clear();
            palette.Reset();
            positive_cumulative.Clear();
            negative_cumulative.Clear();
            LabelAxis.Reset();
            GroupedAxis.Reset();
            StackedAxis.Reset();
            PercentAxis.Reset();
            GroupsCount = default;
            IsEmpty = true;
        }

        public void AddCategory(string category, params double[] values)
        {
            ArgumentNullException.ThrowIfNull(values);

            double max_cumulative = 0;
            double min_cumulative = 0;

            int serie_index = 0;
            foreach (Serie<Bar> serie in series)
            {
                double value = serie_index < values.Length ? values[serie_index] : default;

                serie.AddValue(new Bar()
                {
                    Label = category,
                    Value = value
                });

                if (value >= 0)
                    max_cumulative += value;
                else
                    min_cumulative += value;

                GroupedAxis.Include(value);
                serie_index++;
            }
            positive_cumulative.Add(max_cumulative);
            negative_cumulative.Add(min_cumulative);
            StackedAxis.Include(min_cumulative);
            StackedAxis.Include(max_cumulative);
            PercentAxis.Include(0);
            GroupedAxis.Include(0);
            LabelAxis.Include(category);

            if (max_cumulative - min_cumulative > 0)
            {
                PercentAxis.Include(max_cumulative / (max_cumulative - min_cumulative));
                PercentAxis.Include(min_cumulative / (max_cumulative - min_cumulative));
            }
            GroupsCount++;
            IsEmpty = false;
        }

        public void AddSerie(string label, params double[] values) => AddSerie(label, palette.Next(), values);

        public void AddSerie(string label, Color color, params double[] values)
        {
            ArgumentNullException.ThrowIfNull(values);
            PercentAxis.Reset();
            Serie<Bar> serie = new Serie<Bar>()
            {
                Label = label,
                Color = color
            };

            int label_index = 0;
            foreach (string category in LabelAxis.Categories())
            {
                double value = label_index < values.Length ? values[label_index] : default;

                serie.AddValue(new Bar()
                {
                    Label = category,
                    Value = value
                });

                if (value >= 0)
                    positive_cumulative[label_index] += value;
                else
                    negative_cumulative[label_index] += value;

                GroupedAxis.Include(value);
                StackedAxis.Include(positive_cumulative[label_index]);
                StackedAxis.Include(negative_cumulative[label_index]);
                PercentAxis.Include(positive_cumulative[label_index] / (positive_cumulative[label_index] - negative_cumulative[label_index]));
                PercentAxis.Include(negative_cumulative[label_index] / (positive_cumulative[label_index] - negative_cumulative[label_index]));
                label_index++;
            }
            GroupedAxis.Include(0);
            StackedAxis.Include(0);
            PercentAxis.Include(0);
            series.Add(serie);
            IsEmpty = false;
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
