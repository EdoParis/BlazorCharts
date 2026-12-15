using BlazorGraphs.Core;
using System.Drawing;

namespace BlazorGraphs
{
    public struct BarEventArgs
    {
        public String Serie { get; set; }
        public Color Color { get; set; }
        public Bar Bar { get; set; }

        internal BarEventArgs(Serie serie, Bar bar)
        {
            Serie = serie.Label;
            Color = serie.Color;
            Bar = bar;
        }
    }
}
