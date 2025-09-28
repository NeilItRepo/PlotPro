using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plot.Infrastructure.Serialization.Factory
{
    /// <summary>
    /// Provides access to available configuration serializers and selects one based on file extension.
    /// </summary>
    public sealed class ConfigSerializerFactory : IConfigSerializerFactory
    {
        private readonly IReadOnlyList<IConfigSerializer> _serializers;


        /// <summary>
        /// Initializes a new instance of the ConfigSerializerFactory class.
        /// </summary>
        /// <param name="serializers">A collection of available configuration serializers.</param>
        public ConfigSerializerFactory(IEnumerable<IConfigSerializer> serializers)
            => _serializers = serializers.ToList();

        /// <summary>
        /// Gets all registered configuration serializers.
        /// </summary>
        public IEnumerable<IConfigSerializer> All
        {
            get { return _serializers; }
        }

        /// <summary>
        /// Gets the default configuration serializer.
        /// </summary>
        /// <returns>The first registered serializer, or throws if none are available.</returns>
        public IConfigSerializer GetDefault()
        {
            if (_serializers.Count > 0)
            {
                return _serializers[0];
            }
            throw new InvalidOperationException("No config serializers registered.");
        }

        /// <summary>
        /// Gets a configuration serializer based on the file extension of the given path.
        /// </summary>
        /// <param name="path">The file path to check for extension.</param>
        /// <returns>A matching serializer or the default if none match.</returns>
        public IConfigSerializer GetByExtension(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();

            foreach (var serializer in _serializers)
            {
                foreach (var supportedExt in serializer.FileExtensions)
                {
                    if (supportedExt == ext)
                    {
                        return serializer;
                    }
                }
            }
            return GetDefault();
        }

    }
}
