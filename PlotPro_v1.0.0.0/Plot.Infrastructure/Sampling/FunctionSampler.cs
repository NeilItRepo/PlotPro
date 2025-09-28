using Plot.Application.Services;
using Plot.Plugins.Abstractions;


namespace Plot.Infrastructure.Sampling
{

    /// <summary>
    /// Samples a mathematical function over a specified range and returns a set of (x, y) points.
    /// </summary>
    public sealed class FunctionSampler : IFunctionSampler
    {

        /// <summary>
        /// Samples the given function plugin over a specified x-range.
        /// </summary>
        /// <param name="plugin">The function plugin to evaluate.</param>
        /// <param name="p">The parameters used for evaluating the function.</param>
        /// <param name="xmin">The starting value of the x-range.</param>
        /// <param name="xmax">The ending value of the x-range.</param>
        /// <param name="samples">The number of sample points to generate. Default is 1200.</param>
        /// <returns>A collection of (x, y) points representing the sampled function.</returns>
        public IEnumerable<(double x, double y)> Sample(
            IFunctionPlugin plugin,
            FunctionParams p,          // <- no 'in'
            double xmin, double xmax, int samples = 1200)
        {
            if (samples < 2) samples = 2;
            var dx = (xmax - xmin) / (samples - 1);
            for (int i = 0; i < samples; i++)
            {
                var x = xmin + i * dx;
                double y;
                try { y = plugin.Evaluate(x, p); }
                catch { y = double.NaN; }                 // mark discontinuity
                if (!double.IsFinite(y)) y = double.NaN;  // unify ∞ as NaN
                yield return (x, y);
            }
        }
    }
}
