using BlazorGraphs.Core;
using System.Collections;

namespace BlazorGraphs
{
    public class Circulargram : IEnumerable<Slice>, ILegend
    {
        private IColorStream palette;
        private List<Slice> slices;
        internal RadialAxis AxisR { get; private set; }
        internal Boolean IsEmpty { get; private set; }
        public Double Total { get; private set; }
        public Int32 SlicesCount { get => slices?.Count ?? default; }
        public String Title { get; set; }

        public Circulargram(string title = null)
        {
            palette = Palettes.Primary;
            slices = new List<Slice>();
            AxisR = new RadialAxis();
            Total = default;
            Title = title;
            IsEmpty = true;
        }

        public void Clear()
        {
            slices.Clear();
            palette.Reset();
            AxisR.Reset();
            Total = default;
            IsEmpty = true;
        }

        public void Add(string label, double value)
        {
            Add(new Slice() 
            {
                Label = label,
                Value = value,
                Color = palette.Next()
            });
        }

        public void Add(Slice slice)
        {
            ExceptionUtils.ThrowIfInvalid(slice);
            AxisR.Include(slice.Value);
            slices.Add(slice);
            Total += slice.Value;
            IsEmpty = Total == 0;
        }

        public void AddRange(IEnumerable<Slice> collection)
        {
            foreach (Slice slice in collection)
                Add(slice);
        }

        public void ApplyPalette(IColorStream colors)
        {
            ArgumentNullException.ThrowIfNull(colors);
            palette = colors.Clone();

            for (int i = 0; i < slices.Count; i++)
            {
                Slice slice = slices[i];                
                slice.Color = palette.Next();
                slices[i] = slice;
            }
        }

        public IEnumerable<LegendItem> ToLegend()
        {
            return slices.Select(s => new LegendItem(s));
        }

        public IEnumerator<Slice> GetEnumerator()
        {
            return slices.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
