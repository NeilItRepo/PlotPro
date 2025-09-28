using Plot.Plugins.Abstractions;

namespace Plot.Application.Services
{
    /// <summary>
    /// Defines a catalog for managing and accessing available function plugins.
    /// </summary>
    public interface IPluginCatalog
    {
        /// <summary>
        /// Lists all available function plugins in the catalog.
        /// </summary>
        /// <returns>A collection of PluginDescriptor objects representing available plugins.</returns>
        IEnumerable<PluginDescriptor> List();

        /// <summary>
        /// Creates an instance of a function plugin based on its unique identifier.
        /// </summary>
        /// <param name="id">The identifier of the plugin to create.</param>
        /// <returns>An instance of the corresponding IFunctionPlugin.</returns>
        IFunctionPlugin Create(string id);

        /// <summary>
        /// Gets the directory path where plugins are stored.
        /// </summary>
        string PluginsDirectory { get; }

        void Refresh();
    }

    public readonly record struct PluginDescriptor(string Id, string DisplayName, string AssemblyPath);
}
