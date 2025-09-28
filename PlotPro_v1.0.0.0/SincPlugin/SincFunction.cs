using System;
using Plot.Plugins.Abstractions;

namespace SincPlugin
{

    /// <summary>
    /// Represents a sinc function plugin used for plotting.
    /// The sinc function is defined as sin(t)/t, where t is a transformed input.
    /// </summary>
    public sealed class SincFunction : IFunctionPlugin
    {
        /// <summary>
        /// Gets the unique identifier for the sinc function.
        /// </summary>
        public string Id
        {
            get { return "sinc"; }
        }

        /// <summary>
        /// Gets the display name of the function.
        /// </summary>
        public string DisplayName
        {
            get { return "Sinc"; }
        }

        /// <summary>
        /// Returns the visual style used to render the sinc function.
        /// </summary>
        /// <returns>A FunctionStyle object with color and thickness.</returns>
        public FunctionStyle GetStyle()
        {
            return new FunctionStyle("#2E7D32", 2.0); // Green color, thickness 2.0
        }        

        /// <summary>
        /// Evaluates the sinc function at a given x value using the provided parameters.
        /// </summary>
        /// <param name="x">The input value at which to evaluate the function.</param>
        /// <param name="p">The parameters for the function, including amplitude, frequency, and phase.</param>
        /// <returns>The result of the sinc function.</returns>
        public double Evaluate(double x, in FunctionParams p)
        {
            double phaseRadians = p.PhaseDeg * Math.PI / 180.0;
            double t = 2.0 * Math.PI * p.Frequency * x + phaseRadians;

            if (Math.Abs(t) < 1e-12)
            {
                return p.Amplitude;
            }

            return p.Amplitude * Math.Sin(t) / t;
        }
    }
}
