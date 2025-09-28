using Plot.Application.Services;
using Plot.Domain.Models;
using Plot.Infrastructure.Serialization.Factory;

namespace Plot.Infrastructure.Config
{
    public sealed class ConfigService : IConfigService
    {
        private readonly IConfigSerializerFactory _factory;

        public ConfigService(IConfigSerializerFactory factory) => _factory = factory;

        private static string RootDir() => AppContext.BaseDirectory; // <- app folder
        
        public string GetConfigPath()
        {
            // Force XML file name; the factory will still pick the right serializer by extension
            return Path.Combine(RootDir(), "config.xml");
        }

        public async Task<PlotConfig?> LoadAsync()
        {
            var path = GetConfigPath();
            if (!File.Exists(path)) return null;

            var ser = _factory.GetByExtension(path);
            await using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            return ser.Deserialize(fs);
        }

        // async: serialize to memory → write once (no deadlocks)
        public async Task SaveAsync(PlotConfig config)
        {
            var path = GetConfigPath();
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);

            var ser = _factory.GetByExtension(path);
            await using var ms = new MemoryStream();
            ser.Serialize(ms, config);
            await File.WriteAllBytesAsync(path, ms.ToArray()).ConfigureAwait(false);
        }

        // sync: write-through + atomic replace (safe on shutdown)
        public void SaveSync(PlotConfig config)
        {
            var path = GetConfigPath();
            var dir = Path.GetDirectoryName(path)!;
            Directory.CreateDirectory(dir);

            var tmp = path + ".tmp";
            var ser = _factory.GetByExtension(path);

            using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None,
                                           bufferSize: 4096, options: FileOptions.WriteThrough))
            {
                ser.Serialize(fs, config);
                fs.Flush(true);
            }
            File.Copy(tmp, path, overwrite: true);
            File.Delete(tmp);
        }
    }
}
