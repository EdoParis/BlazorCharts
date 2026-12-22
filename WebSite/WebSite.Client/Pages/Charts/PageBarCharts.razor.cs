using BlazorGraphs;
using Microsoft.AspNetCore.Components;
using System;
using System.Drawing;

namespace WebApp.Pages.Charts
{
    public partial class PageBarCharts : ComponentBase
    {
        private Bargram model;
        private Random random;
        private Theme theme;
        private Double offset;
        private Double aspectratio;

        protected override void OnInitialized()
        {
            random = new Random();
            aspectratio = AspectRatios.Square;
            offset = Math.Round(50 * (2 * random.NextDouble() - 1));
            model = new Bargram("Axis-2", Color.MediumPurple, Color.CadetBlue);

            for (int i = 0; i < 10; i++)
            {
                model.Add(new Bar()
                {
                    Label = DateOnly.FromDateTime(DateTime.Now).AddDays(i).ToString("dd/MM"),
                    Value = Math.Round(offset * Math.Cos(model.BarsCount / 3d))
                });
            }
        }

        private void OnChartClear()
        {
            model?.Clear();
            offset = Math.Round(50 * (2 * random.NextDouble() - 1));
        }

        private void OnBarAdd()
        {
            if (model is null)
                return;

            model.Add(new Bar()
            {
                Value = Math.Round(offset * Math.Cos(model.BarsCount / 3d)),
                Label = DateOnly.FromDateTime(DateTime.Now).AddDays(model.BarsCount).ToString("dd/MM")
            });
        }

        private void OnBarClick(Bar bar)
        {
            Console.WriteLine($"Clicked bar with label: {bar.Label}");
        }
    }
}
