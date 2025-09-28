using System;
using Plot.Plugins.Abstractions;

namespace CosPlugin
{

    /// <summary>
    /// Represents a cosine function plugin used for plotting.
    /// </summary>
    public sealed class CosFunction : IFunctionPlugin
    {
        /// <summary>
        /// Gets the unique identifier for the cosine function.
        /// </summary>
        public string Id
        {
            get { return "cos"; }
        }

        /// <summary>
        /// Gets the display name of the function.
        /// </summary>
        public string DisplayName
        {
            get { return "Cosine"; }
        }

        /// <summary>
        /// Returns the visual style used to render the cosine function.
        /// </summary>
        /// <returns>A FunctionStyle object with color and thickness.</returns>
        public FunctionStyle GetStyle()
        {
            return new FunctionStyle("#1E88E5", 2.0); // Blue color, thickness 2.0
        }

        /// <summary>
        /// Evaluates the cosine function at a given x value using the provided parameters.
        /// </summary>
        /// <param name="x">The input value at which to evaluate the function.</param>
        /// <param name="p">The parameters for the function, including amplitude, frequency, and phase.</param>
        /// <returns>The result of the cosine function.</returns>
        public double Evaluate(double x, in FunctionParams p)
        {
            double phaseRadians = p.PhaseDeg * Math.PI / 180.0;
            double angle = 2.0 * Math.PI * p.Frequency * x + phaseRadians;
            return p.Amplitude * Math.Cos(angle);
        }
    }
}
