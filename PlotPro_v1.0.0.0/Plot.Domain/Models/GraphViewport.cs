using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plot.Domain.Models
{

    /// <summary>
    /// Represents the visible area of the graph, defined by X and Y axis boundaries.
    /// </summary>
    public sealed class GraphViewport
    {
        /// <summary>
        /// Gets or sets the minimum value on the X-axis.
        /// </summary>
        public double XMin { get; set; }

        /// <summary>
        /// Gets or sets the maximum value on the X-axis.
        /// </summary>
        public double XMax { get; set; }

        /// <summary>
        /// Gets or sets the minimum value on the Y-axis.
        /// </summary>
        public double YMin { get; set; }

        /// <summary>
        /// Gets or sets the maximum value on the Y-axis.
        /// </summary>
        public double YMax { get; set; }
    }

}
