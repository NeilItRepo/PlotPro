using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plot.Domain.Models
{

    /// <summary>
    /// Represents a series of points to be plotted on a graph, along with styling and title information.
    /// </summary>
    public sealed class PlotSeries
    {
        /// <summary>
        /// Gets or sets the title of the plot series.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the color of the plot line in hexadecimal format.
        /// </summary>
        public string? ColorHex { get; set; }

        /// <summary>
        /// Gets or sets the thickness of the plot line.
        /// </summary>
        public double Thickness { get; set; }

        /// <summary>
        /// Gets the list of points that make up the plot series.
        /// </summary>
        public List<PlotPoint> Points { get; }

        /// <summary>
        /// Initializes a new instance of the PlotSeries class with a specified title.
        /// </summary>
        /// <param name="title">The title of the plot series.</param>
        public PlotSeries(string title)
        {
            Title = title;
            ColorHex = "#000000"; // Default to black
            Thickness = 2.0;      // Default thickness
            Points = new List<PlotPoint>();
        }
    }
}
