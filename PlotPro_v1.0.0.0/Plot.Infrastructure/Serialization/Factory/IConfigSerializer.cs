using Plot.Domain.Models;

namespace Plot.Infrastructure.Serialization.Factory
{

    /// <summary>
    /// Defines methods for serializing and deserializing plot configuration data.
    /// </summary>
    public interface IConfigSerializer
    {
        /// <summary>
        /// Gets the unique identifier of the serializer (e.g., "xml", "json").
        /// </summary>
        string Id { get; }

        /// <summary>
        /// Gets the default file name used by this serializer (e.g., "config.xml").
        /// </summary>
        string DefaultFileName { get; }

        /// <summary>
        /// Gets the list of supported file extensions (e.g., ".xml", ".json").
        /// </summary>
        IReadOnlyList<string> FileExtensions { get; }

        /// <summary>
        /// Deserializes plot configuration data from the given stream.
        /// </summary>
        /// <param name="stream">The input stream containing serialized data.</param>
        /// <returns>The deserialized PlotConfig object, or null if deserialization fails.</returns>
        PlotConfig? Deserialize(Stream stream);

        /// <summary>
        /// Serializes the given plot configuration data to the specified stream.
        /// </summary>
        /// <param name="stream">The output stream to write serialized data to.</param>
        /// <param name="config">The PlotConfig object to serialize.</param>
        void Serialize(Stream stream, PlotConfig config);
    }

}
