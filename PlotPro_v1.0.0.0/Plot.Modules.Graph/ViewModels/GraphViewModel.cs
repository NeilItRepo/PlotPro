using Plot.Application.Services;
using Plot.Domain.Events;
using Plot.Domain.Models;

using Plot.Plugins.Abstractions;
using Prism.Events;
using Prism.Mvvm;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using DContracts = Plot.Plugins.Abstractions; // IFunctionPlugin, FunctionParams  (or Plot.Plugins.Abstractions)
using DEvents = Plot.Domain.Events;       // PlotRequest
// usings / aliases at top of GraphViewModel.cs:
using DModels = Plot.Domain.Models;       // PlotSeries, PlotPoint


namespace Plot.Modules.Graph.ViewModels
{
    public sealed class GraphViewModel : BindableBase
    {
        private readonly IEventAggregator _ea;
        private readonly IPluginCatalog _catalog;
        private readonly IFunctionSampler _sampler;

        public GraphViewModel(IEventAggregator ea, IPluginCatalog catalog, IFunctionSampler sampler)
        {
            _ea = ea; _catalog = catalog; _sampler = sampler;
            XLabel = "x"; YLabel = "y";

            _ea.GetEvent<DEvents.PlotRequestEvent>()
              .Subscribe(r =>
              {
                  var s = BuildSeries(r);
                  Series = new ObservableCollection<DModels.PlotSeries>(new[] { s });
              }, ThreadOption.PublisherThread, true);
        }

        private ObservableCollection<DModels.PlotSeries> _series = new();
        public ObservableCollection<DModels.PlotSeries> Series
        {
            get => _series; private set => SetProperty(ref _series, value);
        }

        private string _xLabel; public string XLabel { get => _xLabel; set => SetProperty(ref _xLabel, value); }
        private string _yLabel; public string YLabel { get => _yLabel; set => SetProperty(ref _yLabel, value); }


        // ================== plugin-based builder ==================
        private DModels.PlotSeries BuildSeries(DEvents.PlotRequest r, int samples = 1200)
        {
            var plugin = _catalog.Create(r.PluginId);              // throws if not found
            var sty = plugin.GetStyle();

            var series = new DModels.PlotSeries(plugin.DisplayName)
            {
                ColorHex = string.IsNullOrWhiteSpace(sty.ColorHex) ? "#000000" : sty.ColorHex,
                Thickness = sty.Thickness > 0 ? sty.Thickness : 2.0
            };

            var fp = new FunctionParams(r.Amplitude, r.PhaseDeg, r.Frequency);
            foreach (var (x, y) in _sampler.Sample(plugin, fp, r.XMin, r.XMax, samples))
                series.Points.Add(new DModels.PlotPoint(x, y));

            return series;
        }

        // ================== fallback (built-in eval) ==================
        
    }
}
