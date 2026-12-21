namespace BlazorGraphs.Core
{
    internal struct Tick
    {
        public double RelativePosition { get; set; }
        public string Label { get; set; }
        public bool IsNumeric { get; set; }
        public bool HasLabel { get; set; }
        public bool IsStartTick { get => RelativePosition == 0; }
        public bool IsEndTick { get => RelativePosition == 1; }
    }
}
