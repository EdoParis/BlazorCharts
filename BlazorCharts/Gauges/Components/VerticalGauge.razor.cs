using BlazorGraphs.Core;
using Microsoft.AspNetCore.Components;
using System.Runtime.CompilerServices;

namespace BlazorGraphs.Components
{
    public partial class VerticalGauge
    {
        private const int VIEW = 1000;
        private const int PADDING = 100;

        [Parameter] public Theme Theme { get; set; }
        [Parameter] public bool Reverse { get; set; }
        [Parameter] public Gaugegram Model { get; set; }
        private readonly String GaugeId;
        private Int32 width = 3 * PADDING;
        private Int32 height = VIEW;
        private Int32 padding = PADDING;
        private Int32 offsetV => height - padding;
        private Double scaleV => (height - 2 * padding) / Model.Axis.Size;
        private AxisLayout AxisLayout;
        private TextLayout TitleLayout;
        private TooltipLayout LayoutTooltip;

        public VerticalGauge() : base()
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
            AxisLayout = AxisLayout.VerticalLayout()
                                   .FullExternal()
                                   .WithTickSize(20)
                                   .WithTheme(Theme)
                                   .From(height - padding)
                                   .To(padding)
                                   .At(width / 2);

            TitleLayout = TextLayout.MiddleLayout()
                                    .Medium()
                                    .WithTheme(Theme)
                                    .At(width / 2, padding / 2);

            LayoutTooltip = TooltipLayout.Default();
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
