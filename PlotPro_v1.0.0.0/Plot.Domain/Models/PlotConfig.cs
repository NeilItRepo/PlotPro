

namespace Plot.Domain.Models
{

    /// <summary>
    /// Represents the configuration settings used for plotting a function.
    /// </summary>
    public sealed class PlotConfig
    {
        /// <summary>
        /// Gets or sets the amplitude of the function.
        /// </summary>
        public double Amplitude { get; set; }

        /// <summary>
        /// Gets or sets the phase of the function in degrees.
        /// </summary>
        public double Phase { get; set; }

        /// <summary>
        /// Gets or sets the frequency of the function.
        /// </summary>
        public double Frequency { get; set; }

        /// <summary>
        /// Gets or sets the minimum x-value for the plot range.
        /// </summary>
        public double XMin { get; set; }

        /// <summary>
        /// Gets or sets the maximum x-value for the plot range.
        /// </summary>
        public double XMax { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the function plugin to use.
        /// Default is "sin".
        /// </summary>
        public string PluginId { get; set; }

        /// <summary>
        /// Gets or sets the viewport settings for the graph.
        /// If null, the graph will auto-fit the data.
        /// </summary>
        public GraphViewport? Viewport { get; set; }

        /// <summary>
        /// Initializes a new instance of the PlotConfig class with default values.
        /// </summary>
        public PlotConfig()
        {
            PluginId = "sin";
        }
    }

}
