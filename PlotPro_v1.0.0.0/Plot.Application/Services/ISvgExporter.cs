using Plot.Domain.Models;

namespace Plot.Application.Services
{

    /// <summary>
    /// Defines a method for exporting plot data to an SVG file.
    /// </summary>
    public interface ISvgExporter
    {

        /// <summary>
        /// Exports the given plot series to an SVG file with specified dimensions and labels.
        /// </summary>
        /// <param name="path">The file path where the SVG will be saved.</param>
        /// <param name="series">The collection of plot series to export.</param>
        /// <param name="viewport">The graph viewport defining the visible area and scaling.</param>
        /// <param name="width">The width of the SVG image in pixels.</param>
        /// <param name="height">The height of the SVG image in pixels.</param>
        /// <param name="xLabel">The label for the X-axis. Optional.</param>
        /// <param name="yLabel">The label for the Y-axis. Optional.</param>
        void Export(string path,
                    IEnumerable<PlotSeries> series,
                    GraphViewport viewport,
                    int width, int height,
                    string xLabel = "", string yLabel = "");
    }
}
