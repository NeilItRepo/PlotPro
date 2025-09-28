using System.Reflection;
using System.Runtime.Loader;
using Plot.Application.Services;
using Plot.Plugins.Abstractions;

namespace Plot.Infrastructure.Plugins
{

    // <summary>
    /// Manages discovery and instantiation of function plugins from a specified directory.
    /// </summary>
    public sealed class PluginCatalog : IPluginCatalog
    {

        /// <summary>
        /// Gets the directory where plugin DLLs are stored.
        /// </summary>
        public string PluginsDirectory { get; }

        private readonly Dictionary<string, (PluginDescriptor desc, Type type)> _cache = new();


        /// <summary>
        /// Initializes a new instance of the PluginCatalog class.
        /// Loads plugins from the specified directory or defaults to "Plugins" folder.
        /// </summary>
        /// <param name="dir">Optional directory path for plugins.</para
        public PluginCatalog(string? dir = null)
        {
            PluginsDirectory = dir ?? Path.Combine(AppContext.BaseDirectory, "Plugins");
            Directory.CreateDirectory(PluginsDirectory);
            //LoadAll();
            Refresh();
        }


        /// <summary>
        /// Lists all available plugin descriptors.
        /// </summary>
        /// <returns>A collection of PluginDescriptor objects.</returns>
        public IEnumerable<PluginDescriptor> List()
        {
            List<PluginDescriptor> list = new List<PluginDescriptor>();
            foreach (var item in _cache.Values)
            {
                list.Add(item.Item1);
            }
            return list;
        }

        /// <summary>
        /// Reloads all plugins from the plugin directory.
        /// </summary>
        public void Refresh()
        {
            _cache.Clear();
            LoadAll();
            System.Diagnostics.Debug.WriteLine($"[PluginCatalog] dir={PluginsDirectory}, found={_cache.Count}: {string.Join(", ", _cache.Keys)}");
        }



        /// <summary>
        /// Creates an instance of a plugin by its identifier.
        /// </summary>
        /// <param name="id">The plugin ID.</param>
        /// <returns>An instance of the corresponding IFunctionPlugin.</returns>
        public IFunctionPlugin Create(string id)
        {
            if (!_cache.TryGetValue(id.ToLowerInvariant(), out var info))
                throw new InvalidOperationException($"Plugin '{id}' not found.");
            return (IFunctionPlugin)Activator.CreateInstance(info.type)!;
        }


        /// <summary>
        /// Loads all plugin DLLs from the plugin directory and caches their descriptors.
        /// </summary>
        private void LoadAll()
        {
            var files = Directory.EnumerateFiles(PluginsDirectory, "*.dll");
            foreach (var file in files)
            {
                try
                {
                    var asm = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(file));
                    foreach (var t in asm.GetTypes())
                    {
                        if (t.IsAbstract || t.IsInterface) continue;
                        if (!typeof(IFunctionPlugin).IsAssignableFrom(t)) continue;

                        var inst = (IFunctionPlugin)Activator.CreateInstance(t)!;
                        var id = inst.Id.Trim().ToLowerInvariant();

                        _cache[id] = (new PluginDescriptor(inst.Id, inst.DisplayName, file), t);
                        System.Diagnostics.Debug.WriteLine($"[PluginCatalog] + {inst.Id} ({inst.DisplayName}) from {Path.GetFileName(file)}");
                    }
                }
                catch (ReflectionTypeLoadException rtle)
                {
                    var msgs = string.Join(" | ", rtle.LoaderExceptions.Select(e => e.Message));
                    System.Diagnostics.Debug.WriteLine($"[PluginCatalog] Reflection load error {Path.GetFileName(file)}: {msgs}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PluginCatalog] Load error {Path.GetFileName(file)}: {ex.Message}");
                }
            }
        }
    }
}

