using System.Xml.Serialization;
using Plot.Domain.Models;
using Plot.Infrastructure.Serialization.Factory;


namespace Plot.Serialization.Xml
{

    /// <summary>
    /// A serializer class that handles saving and loading PlotConfig objects in XML format.
    /// </summary>

    public sealed class XmlConfigSerializer : IConfigSerializer
    {

        // <summary>
        /// Gets the identifier for this serializer.
        /// </summary>

        public string Id
        {
            get { return "xml"; }
        }


        /// <summary>
        /// Gets the default file name used for saving configuration.
        /// </summary>

        public string DefaultFileName
        {
            get { return "config.xml"; }
        }


        /// <summary>
        /// Gets the list of supported file extensions for this serializer.
        /// </summary>

        public IReadOnlyList<string> FileExtensions => new[] { ".xml" };


        /// <summary>
        /// A static XmlSerializer instance used for serializing and deserializing PlotConfig objects.
        /// </summary>

        private static XmlSerializer serializer = new XmlSerializer(typeof(PlotConfig));


        /// <summary>
        /// Deserializes a PlotConfig object from the given stream.
        /// </summary>
        /// <param name="stream">The input stream containing XML data.</param>
        /// <returns>The deserialized PlotConfig object.</returns>

        public PlotConfig Deserialize(Stream stream)
        {
            return (PlotConfig)serializer.Deserialize(stream);
        }


        /// <summary>
        /// Deserializes a PlotConfig object from the given stream.
        /// </summary>
        /// <param name="stream">The input stream containing XML data.</param>
        /// <returns>The deserialized PlotConfig object.</returns>

        public void Serialize(Stream stream, PlotConfig config)
        {
            serializer.Serialize(stream, config);
        }
    }
}
