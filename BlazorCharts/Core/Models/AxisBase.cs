namespace BlazorGraphs.Core
{
    internal abstract class AxisBase
    {
        protected Interval range;

        public double Min { get => range.Min; }
        public double Max { get => range.Max; }
        public double Size { get => range.Size; }
        public double Origin { get => -range.Min / range.Size; }

        public abstract void Reset();
        public abstract IEnumerable<Tick> Ticks();
    }
}
