using Microsoft.AspNetCore.Components;
using System.Drawing;
using BlazorGraphs;

namespace WebApp.Pages.Charts
{
    public partial class PageHistChart : ComponentBase
    {
        private Histogram model;
        private Random random;
        private Theme theme;
        private Double offset;
        private Double aspectratio;

        protected override void OnInitialized()
        {
            random = new Random();
            aspectratio = AspectRatios.Square;
            offset = Math.Round(100 * (2 * random.NextDouble() - 1));
            model = new Histogram("Axis-X", "Axis-Y", Color.RoyalBlue, Color.Orange);

            for (int i = 0; i < 10; i++)
            {
                model.Add(new Bin()
                {
                    Min = 2 * i,
                    Max = 2 * i + 2,
                    Value = Math.Round(offset * Math.Cos(model.BinsCount / 10d))
                });
            }
        }

        private void OnChartClear()
        {
            model?.Clear();
            offset = Math.Round(100 * (2 * random.NextDouble() - 1));
        }

        private void OnBinAdd()
        {
            if (model is null)
                return;

            model.Add(new Bin()
            {
                Min = 2 * model.BinsCount,
                Max = 2 * model.BinsCount + 2,
                Value = Math.Round(offset * Math.Cos(model.BinsCount / 10d))
            });
        }

        private void OnBinClick(Bin bin)
        {
            Console.WriteLine($"Clicked bin with value: {bin.Value}");
        }
    }
}
