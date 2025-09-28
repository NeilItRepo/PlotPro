using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plot.Domain.Models
{

    /// <summary>
    /// Represents a single point on a plot with X and Y coordinates.
    /// </summary>
    public sealed class PlotPoint
    {
        /// <summary>
        /// Gets the X-coordinate of the point.
        /// </summary>
        public double X { get; }

        /// <summary>
        /// Gets the Y-coordinate of the point.
        /// </summary>
        public double Y { get; }

        /// <summary>
        /// Initializes a new instance of the PlotPoint class with specified coordinates.
        /// </summary>
        /// <param name="x">The X-coordinate of the point.</param>
        /// <param name="y">The Y-coordinate of the point.</param>
        public PlotPoint(double x, double y)
        {
            X = x;
            Y = y;
        }
    }

}
