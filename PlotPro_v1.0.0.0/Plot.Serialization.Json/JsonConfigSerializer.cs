using System.Text.Json;
using Plot.Domain.Models;
using Plot.Infrastructure.Serialization.Factory;

namespace Plot.Serialization.Json
{

    /// <summary>
    /// A serializer class that handles saving and loading PlotConfig objects in JSON format.
    /// </summary>
    public sealed class JsonConfigSerializer : IConfigSerializer
    {

        /// <summary>
        /// Gets the identifier for this serializer.
        /// </summary>
        public string Id
        {
            get { return "json"; }
        }


        /// <summary>
        /// Gets the default file name used for saving configuration.
        /// </summary>
        public string DefaultFileName
        {
            get { return "config.json"; }
        }


        /// <summary>
        /// Gets the list of supported file extensions for this serializer.
        /// </summary>
        public IReadOnlyList<string> FileExtensions => new[] { ".json" };


        /// <summary>
        /// A static JsonSerializerOptions instance used to configure JSON formatting and naming.
        /// </summary>
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };


        /// <summary>
        /// Deserializes a PlotConfig object from the given stream containing JSON data.
        /// </summary>
        /// <param name="stream">The input stream containing JSON data.</param>
        /// <returns>The deserialized PlotConfig object.</returns>
        public PlotConfig Deserialize(Stream stream)
        {
            return JsonSerializer.Deserialize<PlotConfig>(stream, Options);
        }


        /// <summary>
        /// Serializes a PlotConfig object to the given stream in JSON format.
        /// </summary>
        /// <param name="stream">The output stream to write JSON data to.</param>
        /// <param name="config">The PlotConfig object to serialize.</param>
        public void Serialize(Stream stream, PlotConfig config)
        {
            MemoryStream memoryStream = new MemoryStream();
            JsonSerializer.Serialize(memoryStream, config, Options);
            memoryStream.Position = 0;
            memoryStream.CopyTo(stream);
        }
    }
}
