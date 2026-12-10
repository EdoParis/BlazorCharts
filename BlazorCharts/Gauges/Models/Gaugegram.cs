using BlazorGraphs.Core;
using System.Collections;
using System.Drawing;

namespace BlazorGraphs
{
    public class Gaugegram : IEnumerable<Breakpoint>, ILegend
    {
        private IColorStream palette;
        private List<Breakpoint> breakpoints;
        internal NumericAxis Axis { get; private set; }
        public Color Color { get; set; }
        public string Title { get; set; }
        public double Value { get; set; }
        public double Minimum { get => Axis.Min; }
        public double Maximum { get => Axis.Max; }
        public double Percentage { get => (Value - Axis.Min) / Axis.Size; }
        public bool HasBreakPoints { get => breakpoints?.Count > 0; }
        public int BreakPointsCount { get => breakpoints?.Count ?? default; }
        public double? LastBreakpointValue { get => breakpoints?.Count > 0 ? breakpoints[breakpoints.Count - 1].Value : null; }

        public Gaugegram(double min, double max, string title, Color color)
        {
            palette = Palettes.Primary;
            Axis = new NumericAxis(new Interval(min, max));
            breakpoints = new List<Breakpoint>();
            Color = color;
            Value = min;
            Title = title;
        }

        public Gaugegram(double min, double max, string title)
        {
            palette = Palettes.Primary;
            Axis = new NumericAxis(new Interval(min, max));
            breakpoints = new List<Breakpoint>();
            Color = palette.Next();
            Value = min;
            Title = title;
        }

        public void AddBreakpoint(string label, double value)
        {
            AddBreakpoint(new Breakpoint()
            {
                Label = label,
                Value = value,
                Color = palette.Next()
            });
        }

        public void AddBreakpoint(Breakpoint breakpoint)
        {
            ExceptionUtils.ThrowIfInvalid(breakpoint);
            ArgumentOutOfRangeException.ThrowIfLessThan(breakpoint.Value, Axis.Min);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(breakpoint.Value, Axis.Max);

            for (int i = 0; i < breakpoints.Count; i++)
            {
                if (breakpoints[i].Value == breakpoint.Value)
                    throw new ArgumentException($"breakpoint already present with value: {breakpoint.Value}");

                if (breakpoints[i].Value > breakpoint.Value)
                {
                    breakpoints.Insert(i, breakpoint);
                    return;
                }
            }
            breakpoints.Add(breakpoint);
        }

        public void Clear()
        {
            breakpoints.Clear();
            palette.Reset();
        }

        public void ApplyPalette(IColorStream colors)
        {
            ArgumentNullException.ThrowIfNull(colors);
            palette = colors.Clone();
            Color = palette.Next();

            for (int i = 0; i < breakpoints.Count; i++)
            {
                Breakpoint breakpoint = breakpoints[i];
                breakpoint.Color = palette.Next();
                breakpoints[i] = breakpoint;
            }
        }

        public IEnumerable<LegendItem> ToLegend()
        {
            if (breakpoints.Any())
            {
                return breakpoints.Select(t => new LegendItem(t));
            }
            else
            {
                return [new LegendItem()
                {
                    Color = Color,
                    Text = Title
                }];
            }
        }

        public IEnumerator<Breakpoint> GetEnumerator()
        {
            return breakpoints.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
