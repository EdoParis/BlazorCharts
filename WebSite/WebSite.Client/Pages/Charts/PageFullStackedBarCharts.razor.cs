using BlazorGraphs;
using Microsoft.AspNetCore.Components;

namespace WebApp.Pages.Charts
{
    public partial class PageFullStackedBarCharts : ComponentBase
    {
        private SeriesBargram model1;
        private Theme theme;
        private Random random;
        private Double range;
        private Double aspectratio;
        private Boolean reverse;

        protected override void OnInitialized()
        {
            range = 100;
            aspectratio = AspectRatios.Square;
            model1 = new SeriesBargram("Axis-2", "group-1", "group-2", "group-3", "group-4");
            OnSerieAdd();
            OnSerieAdd();
        }

        private double NextRandomValue()
        {
            if (random is null)
                random = new Random();

            return range * 0.5 * (1 + random.NextDouble());
        }

        private void OnChartClear()
        {
            model1?.Clear();
        }

        private void OnSeriesClear()
        {
            model1?.ClearSeries();
        }

        private void OnCategoryAdd()
        {
            if (model1 is null)
                return;

            double[] values = new double[model1.SeriesCount];

            for (int i = 0; i < values.Length; i++)
            {
                values[i] = NextRandomValue();
            }

            model1.AddCategory($"group-{model1.GroupsCount + 1}", values);
        }

        private void OnSerieAdd()
        {
            if (model1 is null)
                return;

            double[] values = new double[model1.GroupsCount];

            for (int i = 0; i < values.Length; i++)
                values[i] = NextRandomValue();

            model1.AddSerie($"serie-{model1.SeriesCount + 1}", values);
        }

        private void OnPaletteChange(IColorStream colorstream)
        {
            model1.ApplyPalette(colorstream);
        }

        private void OnBarClick(BarEventArgs e)
        {
            Console.WriteLine($"clicked serie: {e.Serie}");
            Console.WriteLine($"clicked bar of category: {e.Bar.Label}");
            Console.WriteLine($"clicked bar with value: {e.Bar.Value}");
        }
    }
}
