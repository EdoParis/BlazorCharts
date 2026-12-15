using BlazorGraphs.Core;
using Microsoft.AspNetCore.Components;
using System.Runtime.CompilerServices;

namespace BlazorGraphs.Components
{
    public partial class HorizontalFullStackedBarChart : ComponentBase
    {
        [Parameter] public Theme Theme { get; set; }
        [Parameter] public Double AspectRatio { get; set; } = AspectRatios.Square;
        [Parameter] public BarSeriesgram Model { get; set; }
        [Parameter] public EventCallback<BarEventArgs> OnBarClick { get; set; }
        private readonly String ChartId;
        private ViewLayout LayoutView;
        private AxisLayout LayoutAxisY;
        private AxisLayout LayoutAxisX;
        private TextLayout LayoutLabels;
        private TooltipLayout LayoutTooltip;

        public HorizontalFullStackedBarChart() : base()
        {
            ChartId = RuntimeHelpers.GetHashCode(this).ToString("X");
        }

        protected override void OnParametersSet()
        {
            LayoutView.WithAspectRatio(AspectRatio);
            LayoutAxisX.WithTheme(Theme).From(LayoutView.Padding).To(LayoutView.Width - LayoutView.Padding).At(LayoutView.Height - LayoutView.Padding);
            LayoutAxisY.WithTheme(Theme).From(LayoutView.Height - LayoutView.Padding).To(LayoutView.Padding).At(LayoutView.Padding);
            LayoutLabels.WithTheme(Theme);
        }

        protected override void OnInitialized()
        {
            LayoutView = ViewLayout.Default();
            LayoutTooltip = TooltipLayout.Default();

            LayoutAxisY = AxisLayout.VerticalLayout()
                                    .FullExternal()
                                    .WithTickSize(20)
                                    .WithTheme(Theme)
                                    .From(LayoutView.Height - LayoutView.Padding)
                                    .To(LayoutView.Padding)
                                    .At(LayoutView.Padding);

            LayoutAxisX = AxisLayout.HorizontalLayout()
                                    .FullExternal()
                                    .WithTickSize(20)
                                    .WithTheme(Theme)
                                    .From(LayoutView.Padding)
                                    .To(LayoutView.Width - LayoutView.Padding)
                                    .At(LayoutView.Height - LayoutView.Padding);

            LayoutLabels = TextLayout.BottomLayout()
                                     .Small()
                                     .WithTheme(Theme);
        }

        private void OnBarEnter(Serie serie, double percentage)
        {
            LayoutTooltip.WithMarker(new Marker()
            {
                Symbol = (SeriesMarker)Theme.Markers.Data,
                Color = serie.Color
            })
            .WithTitle(serie.Label)
            .WithLabel($"{percentage.ToString("0.#")}%")
            .Show();
        }
    }
}
