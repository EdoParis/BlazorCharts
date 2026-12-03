using BlazorGraphs.Core;
using System.Collections;
using System.Drawing;

namespace BlazorGraphs
{
    public class Bargram : IEnumerable<Bar>, ILegend
    {
        private List<Bar> bars;
        internal CategoricAxis BinAxis { get; private set; }
        internal NumericAxis ValAxis { get; private set; }
        internal Boolean IsEmpty { get; private set; }
        public String Title { get; set; }
        public Double? Threshold { get; set; }
        public Color PrimaryColor { get; set; }
        public Color SecondaryColor { get; set; }
        public Int32 BarsCount { get => bars?.Count ?? default; }

        public Bargram(string title, Color color)
        {
            bars = new List<Bar>();
            ValAxis = new NumericAxis();
            BinAxis = new CategoricAxis();
            PrimaryColor = color;
            SecondaryColor = color;
            Threshold = null;
            IsEmpty = true;
            Title = title;
        }

        public Bargram(string title, Color primary_color, Color secondary_color)
        {
            bars = new List<Bar>();
            ValAxis = new NumericAxis();
            BinAxis = new CategoricAxis();
            PrimaryColor = primary_color;
            SecondaryColor = secondary_color;
            Threshold = null;
            IsEmpty = true;
            Title = title;
        }

        public void Clear()
        {
            bars.Clear();
            BinAxis = new CategoricAxis();
            ValAxis = new NumericAxis();
            IsEmpty = true;
        }

        public void Add(Bar bar)
        {
            ExceptionUtils.ThrowIfInvalid(bar);
            IsEmpty = false;
            bars.Add(bar);
            ValAxis.Include(0);
            ValAxis.Include(bar.Value);
            BinAxis.Include(bar.Label);
        }

        public void AddRange(IEnumerable<Bar> collection)
        {
            foreach (Bar bar in collection)
                ExceptionUtils.ThrowIfInvalid(bar);
            
            ValAxis.Include(0);
            ValAxis.Include(Interval.From(collection.Select(b => b.Value).ToArray()));
            BinAxis.IncludeMany(collection.Select(b => b.Label).ToArray());
            bars.AddRange(collection);
            IsEmpty = false;
        }

        public IEnumerator<Bar> GetEnumerator()
        {
            return bars.GetEnumerator();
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
                    Text = $"{Title} ≥ {Threshold}",
                    Color = PrimaryColor
                },
                new LegendItem()
                {
                    Text = $"{Title} < {Threshold}",
                    Color = SecondaryColor
                }];
            }
            else
            {
                return [new LegendItem()
                {
                    Text = Title,
                    Color = PrimaryColor
                }];
            }
        }
    }
}
