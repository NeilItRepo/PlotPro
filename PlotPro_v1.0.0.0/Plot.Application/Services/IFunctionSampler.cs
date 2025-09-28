using Plot.Plugins.Abstractions;

namespace Plot.Application.Services
{
    /// <summary>
    /// Defines a method for sampling points from a mathematical function over a specified range.
    /// </summary>
    public interface IFunctionSampler
    {
        /// <summary>
        /// Samples a set of (x, y) points from the given function plugin over the specified range.
        /// </summary>
        /// <param name="plugin">The function plugin to evaluate.</param>
        /// <param name="p">The parameters used for evaluating the function.</param>
        /// <param name="xmin">The starting value of the x-range.</param>
        /// <param name="xmax">The ending value of the x-range.</param>
        /// <param name="samples">The number of sample points to generate. Default is 1200.</param>
        /// <returns>A collection of (x, y) points representing the sampled function.</returns>
        IEnumerable<(double x, double y)> Sample(
            IFunctionPlugin plugin,
            FunctionParams p,
            double xmin,
            double xmax,
            int samples = 1200);
    }
}
