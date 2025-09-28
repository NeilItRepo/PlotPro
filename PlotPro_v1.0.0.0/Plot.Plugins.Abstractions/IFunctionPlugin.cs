using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plot.Plugins.Abstractions
{
    /// <summary>
    /// Defines the interface for function plugins such as Sin, Cos, Sinc, and Linear.
    /// Each plugin provides metadata and evaluation logic for a mathematical function.
    /// </summary>
    public interface IFunctionPlugin
    {
        /// <summary>
        /// Gets the unique identifier of the function (e.g., "sin", "cos", "sinc", "linear").
        /// </summary>
        string Id { get; }


        /// <summary>
        /// Gets the display name of the function for UI representation.
        /// </summary>
        string DisplayName { get; }


        /// <summary>
        /// Returns the visual style used to render the function (color, thickness, dash style).
        /// </summary>
        /// <returns>A FunctionStyle object containing rendering details.</returns>
        FunctionStyle GetStyle();


        /// <summary>
        /// Evaluates the function at a given x-value using the provided parameters.
        /// </summary>
        /// <param name="x">The input value for the function.</param>
        /// <param name="p">The parameters used for evaluation (amplitude, phase, frequency).</param>
        /// <returns>The computed y-value of the function.</returns>
        double Evaluate(double x, in FunctionParams p);
    }

    /// <summary>
    /// Represents the parameters used to evaluate a function.
    /// </summary>
    public readonly record struct FunctionParams(double Amplitude, double PhaseDeg, double Frequency);

    // <summary>
    /// Represents the visual style used to render a function.
    /// </summary>
    public readonly record struct FunctionStyle(string ColorHex, double Thickness = 2.0, string? Dash = null);
}
