using Microsoft.AspNetCore.Components;
using System.Drawing;
using BlazorGraphs;

namespace WebApp.Pages.Gauges
{
    public partial class PageHorizontalGauge : ComponentBase
    {
        private Random random;
        private Theme theme;
        private Double last_threshold;
        private Boolean reverse;
        private Gaugegram model;

        protected override void OnInitialized()
        {
            random = new Random();
            model = new Gaugegram(0, 1000, null, Color.RoyalBlue);
            model.Value = 800;
        }

        private void OnGaugeClear()
        {
            model?.Clear();
            last_threshold = default;
        }

        private void OnPaletteChange(IColorStream colorstream)
        {
            model.ApplyPalette(colorstream);
        }

        private void OnColorChanged(ChangeEventArgs e)
        {
            if (model is null)
                return;

            model.Color = ColorTranslator.FromHtml(e?.Value?.ToString());
        }

        private void OnValueChanged(ChangeEventArgs e)
        {
            if (model is null)
                return;

            if (double.TryParse(e?.Value?.ToString(), out double new_value))
            {
                model.Value = new_value;
            }
        }

        private void OnBreakPointAdd()
        {
            if (model is null)
                return;

            if (last_threshold >= 1000)
                return;

            last_threshold += Math.Round(100 + 250 * random.NextDouble());

            if (last_threshold > 1000)
                last_threshold = 1000;

            model.AddBreakpoint($"Level-{model.BreakPointsCount + 1}", last_threshold);
        }
    }
}
