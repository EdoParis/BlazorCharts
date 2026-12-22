using Microsoft.AspNetCore.Components;
using BlazorGraphs;

namespace WebApp.Pages.Layout
{
    public partial class LegendPage : ComponentBase
    {
        private Theme theme;
        private Circulargram model;
        private Boolean flip_items;

        protected override void OnInitialized()
        {
            model = new Circulargram();

            for (int i = 0; i < 5; i++)
            {
                OnSliceAdd();
            }
        }

        private void OnChartClear()
        {
            model?.Clear();
        }

        private void OnSliceAdd()
        {
            model.Add($"S{model.SlicesCount + 1}", 100 + 25 * model.SlicesCount);
        }

        private void OnPaletteChange(IColorStream colorstream)
        {
            model.ApplyPalette(colorstream);
        }
    }
}
