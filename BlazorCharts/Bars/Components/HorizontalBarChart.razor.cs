using BlazorGraphs.Core;
using Microsoft.AspNetCore.Components;

namespace BlazorGraphs.Components
{
    public partial class HorizontalBarChart
    {
        [Parameter] public Theme Theme { get; set; }
        [Parameter] public Double AspectRatio { get; set; } = AspectRatios.Square;
        [Parameter] public Bargram Model { get; set; }
        [Parameter] public EventCallback<Bar> OnClick {get; set; }
        private ViewLayout LayoutView;
        private AxisLayout LayoutAxisY;
        private AxisLayout LayoutAxisX;
        private TextLayout LayoutTitle;
        private TextLayout LayoutLabelsStart;
        private TextLayout LayoutLabelsEnd;
        private TextLayout LayoutThresholdLabel;
        private TooltipLayout LayoutTooltip;

        protected override void OnParametersSet()
        {
            LayoutView.WithAspectRatio(AspectRatio);
            LayoutAxisY.WithTheme(Theme).From(LayoutView.Height - LayoutView.Padding).To(LayoutView.Padding);
            LayoutAxisX.WithTheme(Theme).From(LayoutView.Padding).To(LayoutView.Width - LayoutView.Padding).At(LayoutView.Height - LayoutView.Padding); ;
            LayoutTitle.WithTheme(Theme).At(LayoutView.Width / 2, LayoutView.Height - LayoutView.Padding / 4);
            LayoutThresholdLabel.WithTheme(Theme);
            LayoutLabelsStart.WithTheme(Theme);
            LayoutLabelsEnd.WithTheme(Theme);
        }

        protected override void OnInitialized()
        {
            LayoutView = ViewLayout.Default();
            LayoutTooltip = TooltipLayout.Default();

            LayoutAxisY = AxisLayout.VerticalLayout()
                                    .WithTheme(Theme)
                                    .From(LayoutView.Height - LayoutView.Padding)
                                    .To(LayoutView.Padding);

            LayoutAxisX = AxisLayout.HorizontalLayout()
                                    .TicksInternal()
                                    .WithTickSize(20)
                                    .WithTheme(Theme)
                                    .From(LayoutView.Padding)
                                    .To(LayoutView.Width - LayoutView.Padding)
                                    .At(LayoutView.Height - LayoutView.Padding);

            LayoutTitle = TextLayout.MiddleLayout()
                                    .Medium()
                                    .WithTheme(Theme)
                                    .At(LayoutView.Width / 2, LayoutView.Height - LayoutView.Padding / 4);

            LayoutLabelsEnd = TextLayout.EndLayout().Medium().WithTheme(Theme);
            LayoutLabelsStart = TextLayout.StartLayout().Medium().WithTheme(Theme);
            LayoutThresholdLabel = TextLayout.MiddleLayout().Small().WithTheme(Theme);
        }

        private void OnBarEnter(Bar bar)
        {
            LayoutTooltip.WithMarker(new Marker()
            {
                Symbol = Theme.Markers.Series,
                Color = bar.Value < Model.Threshold ? Model.SecondaryColor : Model.PrimaryColor
            })
            .WithTitle(bar.Label)
            .WithLabel(bar.Value.ToString("0.0#"))
            .Show();
        }
    }
}
