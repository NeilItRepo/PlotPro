using System;
using Plot.Plugins.Abstractions;

namespace SinPlugin
{

    // <summary>
    /// Represents a sine function plugin used for plotting.
    /// </summary>
    public sealed class SinFunction : IFunctionPlugin
    {
        /// <summary>
        /// Gets the unique identifier for the sine function.
        /// </summary>
        public string Id
        {
            get { return "sin"; }
        }

        /// <summary>
        /// Gets the display name of the function.
        /// </summary>
        public string DisplayName
        {
            get { return "Sine"; }
        }

        /// <summary>
        /// Returns the visual style used to render the sine function.
        /// </summary>
        /// <returns>A FunctionStyle object with color and thickness.</returns>
        public FunctionStyle GetStyle()
        {
            return new FunctionStyle("#FF3B30", 2.0); // Red color, thickness 2.0
        }
        
        /// <summary>
        /// Evaluates the sine function at a given x value using the provided parameters.
        /// </summary>
        /// <param name="x">The input value at which to evaluate the function.</param>
        /// <param name="p">The parameters for the function, including amplitude, frequency, and phase.</param>
        /// <returns>The result of the sine function.</returns>
        public double Evaluate(double x, in FunctionParams p)
        {
            double phaseRadians = p.PhaseDeg * Math.PI / 180.0;
            double angle = 2.0 * Math.PI * p.Frequency * x + phaseRadians;
            return p.Amplitude * Math.Sin(angle);
        }
    }
}
