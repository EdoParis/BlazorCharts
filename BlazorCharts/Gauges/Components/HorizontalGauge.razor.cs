using BlazorGraphs.Core;
using Microsoft.AspNetCore.Components;
using System.Runtime.CompilerServices;

namespace BlazorGraphs.Components
{
    public partial class HorizontalGauge
    {
        private const int VIEW = 1000;
        private const int PADDING = 100;

        [Parameter] public Theme Theme { get; set; }
        [Parameter] public Boolean Reverse { get; set; }
        [Parameter] public Gaugegram Model { get; set; }
        private readonly String GaugeId;
        private Int32 width = VIEW;
        private Int32 height = 3 * PADDING;
        private Int32 padding = PADDING;
        private Int32 offsetH => padding;
        private Int32 offsetV => height - padding;
        private Double scaleH => (width - 2 * padding) / Model.Axis.Size;
        private AxisLayout AxisLayout;
        private TextLayout TitleLayout;
        private TooltipLayout LayoutTooltip;

        public HorizontalGauge() : base()
        {
            GaugeId = RuntimeHelpers.GetHashCode(this).ToString("X");
        }

        protected override void OnParametersSet()
        {
            AxisLayout.WithTheme(Theme);
            TitleLayout.WithTheme(Theme);
        }

        protected override void OnInitialized()
        {
            AxisLayout = AxisLayout.HorizontalLayout()
                                   .WithTickSize(20)
                                   .WithTheme(Theme)
                                   .From(padding)
                                   .To(width - padding);

            LayoutTooltip = TooltipLayout.Default();
            TitleLayout = TextLayout.MiddleLayout().Medium().WithTheme(Theme);
        }

        private void OnGaugeEnter()
        {
            LayoutTooltip.WithoutMarker()
                         .WithoutTitle()
                         .WithLabel(Model.Value.ToString("0.0#"))
                         .Show();
        }

        private void OnBreakpointEnter(Breakpoint breakpoint)
        {
            LayoutTooltip.WithMarker(new Marker()
            {
                Symbol = Theme.Markers.Series,
                Color = breakpoint.Color
            })
            .WithoutTitle()
            .WithLabel(string.IsNullOrWhiteSpace(breakpoint.Label) ? $"< {breakpoint.Value.ToString("0.##")}" : breakpoint.Label)
            .Show();
        }
    }
}
