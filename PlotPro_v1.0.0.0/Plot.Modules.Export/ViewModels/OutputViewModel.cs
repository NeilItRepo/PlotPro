using System;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using Prism.Commands;
using Prism.Mvvm;
using Plot.Application.Services;    // ISvgExporter, IAppState
using Plot.Domain.Models;          // PlotSeries, GraphViewport
using Plot.Modules.Graph.ViewModels;

namespace Plot.Modules.Export.ViewModels
{
    public sealed class OutputViewModel : BindableBase
    {
        private readonly GraphViewModel _graphVm;
        private readonly ISvgExporter _exporter;
        private readonly IAppState _appState;

        public OutputViewModel(GraphViewModel graphVm, ISvgExporter exporter, IAppState appState)
        {
            _graphVm = graphVm;
            _exporter = exporter;
            _appState = appState;

            ExportSvgCommand = new DelegateCommand(OnExportSvg);
            AutoFitCommand = new DelegateCommand(OnAutoFit);
        }

        public DelegateCommand ExportSvgCommand { get; }
        public DelegateCommand AutoFitCommand { get; }

        private void OnExportSvg()
        {
            // no data to export
            if (_graphVm.Series == null || _graphVm.Series.Count == 0)
            {
                MessageBox.Show("Nothing to export.", "Export SVG", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // choose file
            var dlg = new SaveFileDialog
            {
                Filter = "SVG files (*.svg)|*.svg",
                FileName = $"plot_{DateTime.Now:yyyyMMdd_HHmmss}.svg",
                OverwritePrompt = true,
                AddExtension = true,
                DefaultExt = ".svg"
            };
            if (dlg.ShowDialog() != true) return;

            // get current viewport (pan/zoom) or infer from series
            var vp = _appState.LastViewport ?? InferViewportFromSeries(_graphVm.Series);

            try
            {
                // width/height: pick something reasonable; you can later bind from UI
                _exporter.Export(
                    dlg.FileName,
                    _graphVm.Series,
                    vp,
                    width: 1000,
                    height: 600,
                    xLabel: _graphVm.XLabel,
                    yLabel: _graphVm.YLabel);

                // optional: notify user
                if (File.Exists(dlg.FileName))
                    MessageBox.Show($"Exported:\n{dlg.FileName}", "Export SVG", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export failed: {ex.Message}", "Export SVG", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Quick auto-fit: reassign the same collection to trigger PlotSurface AutoFitOnSeriesChange
        private void OnAutoFit()
        {
            if (_graphVm.Series == null) return;
            var current = _graphVm.Series.ToList();
            // set through reflection to keep VM minimal (or expose a method on GraphViewModel if you prefer)
            _graphVm.GetType()
                    .GetProperty(nameof(GraphViewModel.Series))!
                    .SetValue(_graphVm, new System.Collections.ObjectModel.ObservableCollection<PlotSeries>(current));
        }

        private static GraphViewport InferViewportFromSeries(System.Collections.Generic.IEnumerable<PlotSeries> series)
        {
            var pts = series.SelectMany(s => s.Points).ToList();
            if (pts.Count == 0)
                return new GraphViewport { XMin = -10, XMax = 10, YMin = -1, YMax = 1 };

            double xmin = pts.Min(p => p.X);
            double xmax = pts.Max(p => p.X);
            double ymin = pts.Min(p => p.Y);
            double ymax = pts.Max(p => p.Y);

            // add a tiny margin to avoid touching the edges
            double dx = (xmax - xmin) * 0.03;
            double dy = (ymax - ymin) * 0.03;

            return new GraphViewport
            {
                XMin = xmin - dx,
                XMax = xmax + dx,
                YMin = ymin - dy,
                YMax = ymax + dy
            };
        }
    }
}
