using Plot.Domain.Models;
using System.Threading.Tasks;

namespace Plot.Application.Services
{

    /// <summary>
    /// Defines methods for loading and saving plot configuration settings.
    /// </summary>
    public interface IConfigService
    {
        /// <summary>
        /// Loads the plot configuration from the configuration file.
        /// </summary>
        /// <returns>The loaded PlotConfig object, or null if loading fails.</returns>
        Task<PlotConfig?> LoadAsync();

        /// <summary>
        /// Saves the given plot configuration to the configuration file.
        /// </summary>
        /// <param name="config">The configuration to save.</param>
        Task SaveAsync(PlotConfig config);

        /// <summary>
        /// Saves the given plot configuration synchronously.
        /// </summary>
        /// <param name="config">The configuration to save.</param>
        void SaveSync(PlotConfig config);

        /// <summary>
        /// Gets the full path to the configuration file.
        /// </summary>
        /// <returns>The file path as a string.</returns>
        string GetConfigPath();
    }
}
