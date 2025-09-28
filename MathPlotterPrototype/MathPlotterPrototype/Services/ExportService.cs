using OxyPlot;
using System.IO;


namespace MathPlotterPrototype.Services
{
    public static class ExportService
    {
        public static void ExportToSvg(PlotModel model, string filePath)
        {
            using (var stream = File.Create(filePath))
            {
                var exporter = new SvgExporter { Width = 600, Height = 400 };
                exporter.Export(model, stream);
            }
        }
    }
}
