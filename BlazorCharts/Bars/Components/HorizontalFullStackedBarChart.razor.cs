using BlazorGraphs.Core;
using Microsoft.AspNetCore.Components;
using System.Runtime.CompilerServices;

namespace BlazorGraphs.Components
{
    public partial class HorizontalFullStackedBarChart : ComponentBase
    {
        [Parameter] public Theme Theme { get; set; }
        [Parameter] public Boolean Reverse { get; set; }
        [Parameter] public Double AspectRatio { get; set; } = AspectRatios.Square;
        [Parameter] public SeriesBargram Model { get; set; }
        [Parameter] public EventCallback<BarEventArgs> OnBarClick { get; set; }
        private readonly String ChartId;
        private ViewLayout LayoutView;
        private AxisLayout LayoutAxisY;
        private AxisLayout LayoutAxisX;
        private TextLayout LayoutTitle;
        private TooltipLayout LayoutTooltip;

        public HorizontalFullStackedBarChart() : base()
        {
            ChartId = RuntimeHelpers.GetHashCode(this).ToString("X");
        }

        protected override void OnParametersSet()
        {
            LayoutView.WithAspectRatio(AspectRatio);
            LayoutTitle.WithTheme(Theme).At(LayoutView.Width / 2, LayoutView.Padding / 2);
            LayoutAxisX.WithTheme(Theme).From(LayoutView.Padding).To(LayoutView.Width - LayoutView.Padding).At(LayoutView.Height - LayoutView.Padding);

            if (Reverse)
                LayoutAxisY.FullInternal()
                           .From(LayoutView.Padding)
                           .To(LayoutView.Height - LayoutView.Padding)
                           .At(LayoutView.Width - LayoutView.Padding)
                           .WithTheme(Theme);
            else
                LayoutAxisY.FullExternal()
                           .From(LayoutView.Padding)
                           .To(LayoutView.Height - LayoutView.Padding)
                           .At(LayoutView.Padding)
                           .WithTheme(Theme);
        }

        protected override void OnInitialized()
        {
            LayoutView = ViewLayout.Default();
            LayoutTooltip = TooltipLayout.Default();

            LayoutAxisY = AxisLayout.VerticalLayout()
                                    .FullExternal()
                                    .WithTickSize(20)
                                    .WithTheme(Theme)
                                    .From(LayoutView.Padding)
                                    .To(LayoutView.Height - LayoutView.Padding)
                                    .At(LayoutView.Padding);

            LayoutAxisX = AxisLayout.HorizontalLayout()
                                    .FullExternal()
                                    .WithTickSize(20)
                                    .WithTheme(Theme)
                                    .From(LayoutView.Padding)
                                    .To(LayoutView.Width - LayoutView.Padding)
                                    .At(LayoutView.Height - LayoutView.Padding);

            LayoutTitle = TextLayout.MiddleLayout()
                                    .Medium()
                                    .At(LayoutView.Width / 2, LayoutView.Padding / 2)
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
            .WithLabel(percentage.ToString("0.#%"))
            .Show();
        }
    }
}
