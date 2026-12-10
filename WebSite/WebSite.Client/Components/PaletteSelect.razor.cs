using BlazorGraphs;
using Microsoft.AspNetCore.Components;

namespace WebApp.Components
{
    public partial class PaletteSelect : ComponentBase
    {
        [Parameter] public EventCallback<IColorStream> ValueChanged { get; set; }
        [Parameter] public IColorStream Value { get; set; }

        private Dictionary<int, (string Name, IColorStream Palette)> available_palettes;
        private Int32? palette_index;
        private IColorStream palette;

        public PaletteSelect()
        {
            available_palettes = new Dictionary<int, (string Name, IColorStream Palette)>()
            {
                {0, (nameof(Palettes.Primary), Palettes.Primary)},
                {1, (nameof(Palettes.Pastel), Palettes.Pastel) },
                {2, (nameof(Palettes.Light), Palettes.Light) },
                {3, (nameof(Palettes.Dark), Palettes.Dark) },
                {4, (nameof(Palettes.Red), Palettes.Red) },
                {5, (nameof(Palettes.Green), Palettes.Green) },
                {6, (nameof(Palettes.Blue), Palettes.Blue) },
                {7, (nameof(Palettes.Purple), Palettes.Purple) },
                {8, ("Random", new RandomPalette())},
            };
        }

        protected override void OnParametersSet()
        {
            palette = Value;
            palette_index = null;
            foreach (var kvp in available_palettes)
            {
                if (kvp.Value.Palette == Value)
                {
                    palette_index = kvp.Key;
                    break;
                }
            }
        }

        private async Task OnPaletteChange(ChangeEventArgs e)
        {
            if (int.TryParse(e?.Value?.ToString(), out int parsed_index))
            {
                if (available_palettes.TryGetValue(parsed_index, out var selected))
                {
                    palette = selected.Palette;
                    palette_index = parsed_index;
                    palette.Reset();
                    await ValueChanged.InvokeAsync(selected.Palette);
                }
            }
        }
    }
}
