using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plot.Infrastructure.Serialization.Factory
{

    /// <summary>
    /// Provides access to configuration serializers and allows selection based on file extension.
    /// </summary>
    public interface IConfigSerializerFactory
    {
        /// <summary>
        /// Gets the default configuration serializer.
        /// </summary>
        /// <returns>The default serializer instance.</returns>
        IConfigSerializer GetDefault();

        /// <summary>
        /// Gets a configuration serializer based on the file extension of the given path.
        /// </summary>
        /// <param name="path">The file path to check for extension.</param>
        /// <returns>A matching serializer or the default if none match.</returns>
        IConfigSerializer GetByExtension(string path);

        /// <summary>
        /// Gets all registered configuration serializers.
        /// </summary>
        IEnumerable<IConfigSerializer> All { get; }
    }

}
