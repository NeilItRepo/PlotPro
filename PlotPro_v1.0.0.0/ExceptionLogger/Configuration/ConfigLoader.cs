using ExceptionLogger.Interfaces;
using System.IO;
using System.Text.Json;
using System.Xml.Serialization;

namespace ExceptionLogger.Configuration
{
    public static class ConfigLoader
    {
        public static LoggerConfig LoadJson(string json) => JsonSerializer.Deserialize<LoggerConfig>(json) ?? new LoggerConfig();
        public static LoggerConfig LoadJsonFile(string path) => LoadJson(File.ReadAllText(path));


        public static LoggerConfig LoadXml(string xml)
        {
            var ser = new XmlSerializer(typeof(LoggerConfig));
            using var sr = new StringReader(xml);
            return (LoggerConfig)ser.Deserialize(sr);
        }
        public static LoggerConfig LoadXmlFile(string path) => LoadXml(File.ReadAllText(path));
    }

    public static class ConfigValidator
    {
        public static void Validate(LoggerConfig cfg)
        {
            if (cfg.MaxFileSizeBytes <= 0)
                throw new System.ArgumentException("MaxFileSizeBytes must be > 0");


            if (string.IsNullOrWhiteSpace(cfg.BaseFileName))
                throw new System.ArgumentException("BaseFileName cannot be empty");
        }
    }

    public class LoggerConfig
    {
        public string Folder { get; set; } = "log";
        public string BaseFileName { get; set; } = "logfile_1";
        public long MaxFileSizeBytes { get; set; } = 100;
        public LogLevel MinLevel { get; set; } = LogLevel.DEBUG;
    }
}
