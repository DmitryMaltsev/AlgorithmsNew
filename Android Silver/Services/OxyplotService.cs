using Android_Silver.ViewModels;

using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Legends;
using OxyPlot.Series;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Android_Silver.Services
{
    internal class OxyplotService : BindableBase
    {
        internal PlotModel CreatePlot()
        {
            var model = new PlotModel() { Title = "Калибровочные точки приток/вытяжка" };
            model.Axes.Add(new LinearAxis() { Position = AxisPosition.Left, Title = "Y", AbsoluteMaximum = 40, AbsoluteMinimum = -10 });
            model.Axes.Add(new LinearAxis() { Position = AxisPosition.Bottom, Title = "X" });
            LineSeries series = new LineSeries()
            {
                Title = "Прит по умолчанию",
                MarkerType = MarkerType.Circle,
                MarkerSize = 4,
                MarkerFill = OxyColors.Blue,
                MarkerStroke = OxyColors.DarkBlue,
                MarkerStrokeThickness = 1,
                Color = OxyColors.Blue,
                LabelFormatString = "{1:0.00}",
                FontSize = 10,
                TextColor = OxyColors.DarkBlue
            };
            model.Series.Add(series);
            var series2 = new LineSeries()
            {
                Title = "Приток расчет",
                MarkerType = MarkerType.Circle,
                MarkerSize = 4,
                MarkerFill = OxyColors.Black,
                MarkerStroke = OxyColors.Black,
                MarkerStrokeThickness = 1,
                Color = OxyColors.Black,
                LabelFormatString = "{1:0.00}",
                //LabelMargin=-15,
                FontSize = 10,
                TextColor = OxyColors.DarkGreen
            };
            model.Series.Add(series2);


            var series3 = new LineSeries()
            {
                Title = "Выт по умолчанию",
                MarkerType = MarkerType.Circle,
                MarkerSize = 4,
                MarkerFill = OxyColors.Green,
                MarkerStroke = OxyColors.DarkGreen,
                MarkerStrokeThickness = 1,
                Color = OxyColors.Green,
                LabelFormatString = "{1:0.00}",
                //LabelMargin=-15,
                FontSize = 10,
                TextColor = OxyColors.DarkGreen
            };
            model.Series.Add(series3);

            var series4 = new LineSeries()
            {
                Title = "Вытяжка расчет",
                MarkerType = MarkerType.Circle,
                MarkerSize = 4,
                MarkerFill = OxyColors.Orange,
                MarkerStroke = OxyColors.Orange,
                MarkerStrokeThickness = 1,
                Color = OxyColors.Orange,
                LabelFormatString = "{1:0.00}",
                //LabelMargin=-15,
                FontSize = 10,
                TextColor = OxyColors.Orange
            };
            model.Series.Add(series4);

            model.Legends.Add(new Legend()
            {
                LegendTitle = "Обозначения",
                LegendPosition = LegendPosition.RightTop,
                LegendPlacement = LegendPlacement.Inside
            });
            return model;
        }

        internal void SetPointsByIndex(PlotModel model, int index, float[] array, int length)
        {
            LineSeries series = model.Series[index] as LineSeries;
            series.Points.Clear();
            int percent = 0;
            for (int i = 0; i < length; i++)
            {
                series.Points.Add(new DataPoint(percent, array[i]));
                percent += 20;
            }
            model.InvalidatePlot(true);
        }
    }
}
