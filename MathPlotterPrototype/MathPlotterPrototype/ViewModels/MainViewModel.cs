using MathPlotterPrototype.Models;
using MathPlotterPrototype.Services;
using OxyPlot;
using OxyPlot.Series;
using System.Collections.ObjectModel;
using System.ComponentModel;


namespace MathPlotterPrototype.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public FunctionParameters Parameters { get; set; }
        public PlotModel PlotModel { get; set; } = new PlotModel { Title = "Function Plot" };
        public ObservableCollection<string> FunctionTypes { get; } = new ObservableCollection<string> { "Sin", "Cos", "Sinc" };

        public event PropertyChangedEventHandler PropertyChanged;

        public MainViewModel()
        {
            Parameters = SettingsService.Load(); // Load last-used parameters
            UpdatePlot();
        }

        public void UpdatePlot()
        {
            var series = new LineSeries();
            for (double x = Parameters.RangeStart; x <= Parameters.RangeEnd; x += 0.1)
            {
                double y = Parameters.Amplitude * Parameters.Frequency * FunctionEvaluator.Evaluate(Parameters.FunctionType, x + Parameters.Phase);
                series.Points.Add(new DataPoint(x, y));
            }

            PlotModel.Series.Clear();
            PlotModel.Series.Add(series);
            PlotModel.InvalidatePlot(true);

            SettingsService.Save(Parameters); // Save current parameters
        }

        public void ExportPlot(string filePath)
        {
            ExportService.ExportToSvg(PlotModel, filePath);
        }
    }
}


