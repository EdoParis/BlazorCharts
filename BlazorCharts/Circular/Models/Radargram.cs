using System.Collections;
using System.Drawing;
using BlazorGraphs.Core;

namespace BlazorGraphs
{
    public class Radargram : IEnumerable<Rating>, ILegend
    {
        private List<Rating> Data;
        internal RadialAxis AxisR { get; private set; }
        internal Boolean IsEmpty { get; private set; }
        public Color Color { get; set; }
        public String Title { get; set; }
        public Int32 Categories { get => Data?.Count ?? default; }

        public Radargram(string title, Color color)
        {
            Data = new();
            Color = color;
            AxisR = new RadialAxis();
            Title = title;
            IsEmpty = true;
        }

        public void Clear()
        {
            Data.Clear();
            AxisR.Reset();
            IsEmpty = true;
        }

        public void Add(Rating rating)
        {
            ExceptionUtils.ThrowIfInvalid(rating);
            Data.Add(rating);
            AxisR.Include(rating.Value);
            IsEmpty = false;
        }

        public void AddRange(IEnumerable<Rating> collection)
        {
            foreach (Rating rating in collection)
                Add(rating);
        }

        public IEnumerator<Rating> GetEnumerator()
        {
            return Data.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public IEnumerable<LegendItem> ToLegend()
        {
            return [new LegendItem() {
                Text = Title,
                Color = Color
            }];
        }
    }
}
