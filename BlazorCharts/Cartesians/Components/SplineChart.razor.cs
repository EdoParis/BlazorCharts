using Microsoft.AspNetCore.Components;
using BlazorGraphs.Core;
using System.Drawing;

namespace BlazorGraphs.Components
{
    public partial class SplineChart
    {
        [Parameter] public Theme Theme { get; set; }
        [Parameter] public Double AspectRatio { get; set; } = AspectRatios.Square;
        [Parameter] public Boolean HidePoints { get; set; }
        [Parameter] public Boolean DashedLines { get; set; }
        [Parameter] public Cartesiangram Model { get; set; }
        [Parameter] public EventCallback<SerieEventArgs> OnSerieClick { get; set; }
        [Parameter] public EventCallback<PointEventArgs> OnPointClick { get; set; }
        private ViewLayout LayoutView;
        private AxisLayout LayoutAxisY;
        private AxisLayout LayoutAxisX;
        private TextLayout LayoutTitleX;
        private TextLayout LayoutTitleY;
        private TooltipLayout LayoutTooltip;

        protected override void OnParametersSet()
        {
            LayoutView.WithAspectRatio(AspectRatio);
            LayoutAxisX.WithTheme(Theme).From(LayoutView.Padding).To(LayoutView.Width - LayoutView.Padding).At(LayoutView.Height - LayoutView.Padding);
            LayoutAxisY.WithTheme(Theme).From(LayoutView.Height - LayoutView.Padding).To(LayoutView.Padding).At(LayoutView.Padding);
            LayoutTitleX.WithTheme(Theme).At(LayoutView.Width / 2, LayoutView.Height - LayoutView.Padding / 4);
            LayoutTitleY.WithTheme(Theme).At(LayoutView.Padding / 2, LayoutView.Padding / 2);
        }

        protected override void OnInitialized()
        {
            LayoutView = ViewLayout.Default();
            LayoutTooltip = TooltipLayout.Default();
            LayoutAxisX = AxisLayout.HorizontalLayout()
                                    .TicksInternal()
                                    .WithTickSize(20)
                                    .WithTheme(Theme)
                                    .From(LayoutView.Padding)
                                    .To(LayoutView.Width - LayoutView.Padding)
                                    .At(LayoutView.Height - LayoutView.Padding);

            LayoutAxisY = AxisLayout.VerticalLayout()
                                    .TicksInternal()
                                    .WithTickSize(20)
                                    .WithTheme(Theme)
                                    .From(LayoutView.Height - LayoutView.Padding)
                                    .To(LayoutView.Padding)
                                    .At(LayoutView.Padding);

            LayoutTitleX = TextLayout.MiddleLayout()
                                     .WithTheme(Theme)
                                     .Medium()
                                     .At(LayoutView.Width / 2, LayoutView.Height - LayoutView.Padding / 4);

            LayoutTitleY = TextLayout.StartLayout()
                                     .WithTheme(Theme)
                                     .Medium()
                                     .At(LayoutView.Padding / 2, LayoutView.Padding / 2);
        }

        private string SplinePath(Serie<Datapoint> serie)
        {
            PathBuilder builder = PathBuilder.CreateBuilder();

            if (!serie.IsEmpty)
            {
                Point starting_point = new Point()
                {
                    X = LayoutAxisX.StartingPoint.X + (int)((serie.FirstData().X - Model.AxisX.Min) * LayoutAxisX.Amplitude / Model.AxisX.Size),
                    Y = LayoutAxisY.StartingPoint.Y + (int)((serie.FirstData().Y - Model.AxisY.Min) * LayoutAxisY.Amplitude / Model.AxisY.Size)
                };
                builder.MoveTo(starting_point.X, starting_point.Y);

                for (int i = 0; i < serie.Length - 1; i++)
                {
                    Point p0 = new Point()
                    {
                        X = LayoutAxisX.StartingPoint.X + (int)((serie.At(i - 1 >= 0 ? i - 1 : 0).X - Model.AxisX.Min) * LayoutAxisX.Amplitude / Model.AxisX.Size),
                        Y = LayoutAxisY.StartingPoint.Y + (int)((serie.At(i - 1 >= 0 ? i - 1 : 0).Y - Model.AxisY.Min) * LayoutAxisY.Amplitude / Model.AxisY.Size)
                    };
                    Point p1 = new Point()
                    {
                        X = LayoutAxisX.StartingPoint.X + (int)((serie.At(i).X - Model.AxisX.Min) * LayoutAxisX.Amplitude / Model.AxisX.Size),
                        Y = LayoutAxisY.StartingPoint.Y + (int)((serie.At(i).Y - Model.AxisY.Min) * LayoutAxisY.Amplitude / Model.AxisY.Size)
                    };
                    Point p2 = new Point()
                    {
                        X = LayoutAxisX.StartingPoint.X + (int)((serie.At(i + 1).X - Model.AxisX.Min) * LayoutAxisX.Amplitude / Model.AxisX.Size),
                        Y = LayoutAxisY.StartingPoint.Y + (int)((serie.At(i + 1).Y - Model.AxisY.Min) * LayoutAxisY.Amplitude / Model.AxisY.Size)
                    };
                    Point p3 = new Point()
                    {
                        X = LayoutAxisX.StartingPoint.X + (int)((serie.At(i + 2 < serie.Length ? i + 2 : serie.Length - 1).X - Model.AxisX.Min) * LayoutAxisX.Amplitude / Model.AxisX.Size),
                        Y = LayoutAxisY.StartingPoint.Y + (int)((serie.At(i + 2 < serie.Length ? i + 2 : serie.Length - 1).Y - Model.AxisY.Min) * LayoutAxisY.Amplitude / Model.AxisY.Size)
                    };
                    Point c1 = new Point()
                    {
                        X = p1.X + (p2.X - p0.X) / 6,
                        Y = p1.Y + (p2.Y - p0.Y) / 6
                    };
                    Point c2 = new Point()
                    {
                        X = p2.X - (p3.X - p1.X) / 6,
                        Y = p2.Y - (p3.Y - p1.Y) / 6
                    };
                    builder.Cubic(c1.X, c1.Y, c2.X, c2.Y, p2.X, p2.Y);
                }
            }
            return builder.Build();
        }

        private void OnPointEnter(Datapoint point, Color color)
        {
            LayoutTooltip.WithMarker(new Marker()
            {
                Symbol = (SeriesMarker)Theme.Markers.Data,
                Color = color
            })
            .WithLabel($"{point.X.ToString("0.##")} | {point.Y.ToString("0.##")}")
            .Show();
        }

        private void OnSerieEnter(Serie<Datapoint> serie)
        {
            LayoutTooltip.WithMarker(new Marker()
            {
                Symbol = Theme.Markers.Series,
                Color = serie.Color
            })
            .WithLabel(serie.Label)
            .Show();
        }
    }
}
