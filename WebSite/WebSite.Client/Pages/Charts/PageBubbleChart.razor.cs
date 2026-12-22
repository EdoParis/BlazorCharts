using BlazorGraphs;
using Microsoft.AspNetCore.Components;

namespace WebApp.Pages.Charts
{
    public partial class PageBubbleChart : ComponentBase
    {
        private Bubblegram model;
        private Random random;
        private Theme theme;
        private Double aspectratio;

        protected override void OnInitialized()
        {
            random = new Random();
            aspectratio = AspectRatios.Square;
            model = new Bubblegram("AxisX", "AxisY");
            List<Bubblepoint> bubbles1 = new();
            List<Bubblepoint> bubbles2 = new();
            List<Bubblepoint> bubbles3 = new();
            List<Bubblepoint> bubbles4 = new();

            for (int i = 0; i <= 5; i++)
            {
                bubbles1.Add(new Bubblepoint() { X = 10 * random.NextDouble(), Y = 10 * random.NextDouble(), Value = 10 * random.NextDouble() });
                bubbles2.Add(new Bubblepoint() { X = 5 + 10 * random.NextDouble(), Y = 5 + 10 * random.NextDouble(), Value = 10 * random.NextDouble() });
                bubbles3.Add(new Bubblepoint() { X = 10 + 10 * random.NextDouble(), Y = 10 + 10 * random.NextDouble(), Value = 10 * random.NextDouble() });
                bubbles4.Add(new Bubblepoint() { X = 25 + 10 * random.NextDouble(), Y = 25 + 10 * random.NextDouble(), Value = 10 * random.NextDouble() });
            }

            model.AddSerie("Fn-1", bubbles1);
            model.AddSerie("Fn-2", bubbles2);
            model.AddSerie("Fn-3", bubbles3);
            model.AddSerie("Fn-4", bubbles4);
        }

        private void OnChartClear()
        {
            model?.Clear();
        }

        private void OnSeriesAdd()
        {
            if (model is null)
                return;

            List<Bubblepoint> bubbles = new();
            int n_points = (int)(1 + 5 * random.NextDouble());
            int offset_x = (int)(50 * random.NextDouble() - 25);
            int offset_y = (int)(50 * random.NextDouble() - 25);

            for (int i = 0; i < n_points; i++)
            {
                bubbles.Add(new Bubblepoint()
                {
                    X = offset_x + 10 * random.NextDouble(),
                    Y = offset_y + 10 * random.NextDouble(),
                    Value = 10 * random.NextDouble()
                });
            }
            model.AddSerie($"Fn-{model.SeriesCount + 1}", bubbles);
        }

        private void OnPaletteChange(IColorStream colorstream)
        {
            model.ApplyPalette(colorstream);
        }

        private void OnBubbleClick(BubbleEventArgs args)
        {
            Console.WriteLine($"Clicked bubble of serie {args.Serie} with value {args.Bubble.Value}");
        }
    }
}
