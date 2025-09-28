using Plot.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Plot.Infrastructure.Serialization.Xml
{

    /// <summary>
    /// Provides XML-based serialization and deserialization for PlotConfig objects.
    /// </summary>
    public sealed class XmlConfigSerializer : Plot.Infrastructure.Serialization.Factory.IConfigSerializer
    {
        /// <summary>
        /// Gets the unique identifier of this serializer ("xml").
        /// </summary>
        public string Id
        {
            get { return "xml"; }
        }

        /// <summary>
        /// Gets the default file name used for XML configuration files.
        /// </summary>
        public string DefaultFileName
        {
            get { return "config.xml"; }
        }

        /// <summary>
        /// Gets the list of supported file extensions for XML files.
        /// </summary>
        public IReadOnlyList<string> FileExtensions
        {
            get { return new List<string> { ".xml" }; }
        }

        private static readonly XmlSerializer Ser = new XmlSerializer(typeof(PlotConfig));

        /// <summary>
        /// Deserializes a PlotConfig object from the given XML stream.
        /// </summary>
        /// <param name="stream">The input stream containing XML data.</param>
        /// <returns>The deserialized PlotConfig object, or null if deserialization fails.</returns>
        public PlotConfig? Deserialize(Stream stream)
        {
            return (PlotConfig?)Ser.Deserialize(stream);
        }

        /// <summary>
        /// Serializes the given PlotConfig object to the specified XML stream.
        /// </summary>
        /// <param name="stream">The output stream to write XML data to.</param>
        /// <param name="config">The PlotConfig object to serialize.</param>
        public void Serialize(Stream stream, PlotConfig config)
        {
            Ser.Serialize(stream, config);
        }
    }
}
