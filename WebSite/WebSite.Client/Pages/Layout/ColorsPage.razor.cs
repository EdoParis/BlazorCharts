using BlazorGraphs;
using Microsoft.AspNetCore.Components;

namespace WebApp.Pages.Layout
{
    public partial class ColorsPage : ComponentBase
    {
        private Circulargram model;

        protected override void OnInitialized()
        {
            model = new Circulargram();

            for (int i = 0; i < 8; i++)
            {
                model.Add($"S{i + 1}", 10);
            }
        }

        private void OnPaletteChange(IColorStream colorstream)
        {
            model.ApplyPalette(colorstream);
        }
    }
}
