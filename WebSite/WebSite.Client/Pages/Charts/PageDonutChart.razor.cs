using BlazorGraphs;
using Microsoft.AspNetCore.Components;

namespace WebApp.Pages.Charts
{
    public partial class PageDonutChart : ComponentBase
    {
        private Circulargram model;
        private Random random;
        private Theme theme;
        private Boolean percentage;

        protected override void OnInitialized()
        {
            random = new Random();
            model = new Circulargram();
            model.Add("S1", 5);
            model.Add("S2", 30);
            model.Add("S3", 5);
            model.Add("S4", 40);
            model.Add("S5", 15);
        }

        private void OnChartClear()
        {
            model?.Clear();
        }

        private void OnSliceAdd()
        {
            model.Add($"S{model.SlicesCount + 1}", Math.Round(90 * random.NextDouble() + 10));
        }

        private void OnPaletteChange(IColorStream colorstream)
        {
            model.ApplyPalette(colorstream);
        }

        private void OnSliceClick(Slice slice)
        {
            Console.WriteLine($"Clicked slice {slice.Label} with value {slice.Value}");
        }
    }
}
