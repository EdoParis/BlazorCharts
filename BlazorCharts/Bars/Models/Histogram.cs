using BlazorGraphs.Core;
using System.Collections;
using System.Drawing;

namespace BlazorGraphs
{
    public class Histogram : IEnumerable<Bin>, ILegend
    {
        private List<Bin> bins;
        internal NumericAxis AxisX { get; private set; }
        internal NumericAxis AxisY { get; private set; }
        internal Boolean IsEmpty { get; private set; }
        public Color PrimaryColor { get; set; }
        public Color SecondaryColor { get; set; }
        public Double? Threshold { get; set; }
        public String TitleX { get; set; }
        public String TitleY { get; set; }
        public Int32 BinsCount { get => bins?.Count ?? default; }

        public Histogram(string title_x, string title_y, Color color)
        {
            bins = new List<Bin>();
            AxisX = new NumericAxis();
            AxisY = new NumericAxis();
            PrimaryColor = color;
            SecondaryColor = color;
            TitleX = title_x;
            TitleY = title_y;
            IsEmpty = true;
            Threshold = null;
        }

        public Histogram(string title_x, string title_y, Color primary_color, Color secondary_color)
        {
            bins = new List<Bin>();
            AxisX = new NumericAxis();
            AxisY = new NumericAxis();
            PrimaryColor = primary_color;
            SecondaryColor = secondary_color;
            TitleX = title_x;
            TitleY = title_y;
            IsEmpty = true;
            Threshold = null;
        }

        public void Clear()
        {
            bins.Clear();
            AxisX = new NumericAxis();
            AxisY = new NumericAxis();
            IsEmpty = true;
        }

        public void Add(Bin bin)
        {
            ExceptionUtils.ThrowIfInvalid(bin);
            IsEmpty = false;
            bins.Add(bin);
            AxisX.Include(bin.Min);
            AxisX.Include(bin.Max);
            AxisY.Include(0);
            AxisY.Include(bin.Value);
        }

        public void AddRange(IEnumerable<Bin> collection)
        {
            foreach (Bin bin in collection)
                Add(bin);
        }

        public IEnumerator<Bin> GetEnumerator()
        {
            return bins.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public IEnumerable<LegendItem> ToLegend()
        {
            if (Threshold.HasValue)
            {
                return [new LegendItem()
                {
                    Text = $"{TitleY} ≥ {Threshold}",
                    Color = PrimaryColor
                },
                new LegendItem()
                {
                    Text = $"{TitleY} < {Threshold}",
                    Color = SecondaryColor
                }];
            }
            else
            {
                return [new LegendItem()
                {
                    Text = TitleY,
                    Color = PrimaryColor
                }];
            }
        }
    }
}
