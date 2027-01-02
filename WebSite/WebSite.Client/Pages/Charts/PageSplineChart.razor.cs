using BlazorGraphs;
using Microsoft.AspNetCore.Components;

namespace WebApp.Pages.Charts
{
    public partial class PageSplineChart : ComponentBase
    {
        private Cartesiangram model;
        private Theme theme;
        private Random random;
        private Double aspectratio;
        private Boolean hidepoints;
        private Boolean dashedlines;

        protected override void OnInitialized()
        {
            random = new Random();
            aspectratio = AspectRatios.Square;
            model = new Cartesiangram("AxisX", "AxisY");
            OnSeriesAdd();
            OnSeriesAdd();
            OnSeriesAdd();
        }

        private void OnChartClear()
        {
            model?.Clear();
        }

        private void OnSeriesAdd()
        {
            if (model is null)
                return;

            List<Datapoint> points = new();
            int n_points = 10;
            int offset_x = -20;
            int offset_y = (int)(100 * random.NextDouble());

            for (int i = 0; i < n_points; i++)
            {
                points.Add(new Datapoint() { X = 5 * i + offset_x, Y = offset_y + (int)(50 * random.NextDouble()) });
            }
            model.AddSerie($"Fn-{model.SeriesCount + 1}", points);
        }

        private void OnPointClick(PointEventArgs args)
        {
            Console.WriteLine($"Clicked point of serie {args.Serie} with coordinates ({args.Point.X} | {args.Point.Y})");
        }

        private void OnPaletteChange(IColorStream colorstream)
        {
            model.ApplyPalette(colorstream);
        }

        private void OnSerieClick(SerieEventArgs args)
        {
            Console.WriteLine($"Clicked line {args.Serie}");
        }
    }
}
