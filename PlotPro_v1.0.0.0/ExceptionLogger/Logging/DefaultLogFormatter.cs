using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ExceptionLogger.Interfaces
{
    public class LogMessage
    {
        public Exception Exception { get; set; }
        public DateTime Timestamp { get; set; }
        public LogLevel Level { get; set; }
        public string LoggerName { get; set; }
        public string Message { get; set; }
        public string ThreadId { get; set; }
        public string CallerMember { get; set; }
        public string CallerFile { get; set; }
        public int CallerLine { get; set; }
        public Dictionary<string, string> Context { get; set; } = new();
    }
    public enum LogLevel
    {
        DEBUG = 1,
        INFO = 2,
        WARN = 3,
        ERROR = 4,
        FATAL = 5
    }
    public class JsonLogFormatter : ILogFormatter
    {
        public string Format(LogMessage message)
        {
            return JsonSerializer.Serialize(message);
        }
    }
    public interface ILoggerFactory
    {
        DefaultLogFormatter CreateLogger(string name = null);
    }
    public interface ILogFormatter
    {
        string Format(LogMessage message);
    }
    public class DefaultLogFormatter : ILogFormatter
    {
        public string Format(LogMessage message)
        {
            var ctx = message.Context == null || message.Context.Count == 0
            ? string.Empty
            : " | " + string.Join(",", message.Context);


            return $"[{message.Timestamp:O}] [{message.ThreadId}] [{message.Level}] [{message.LoggerName}] {message.Message}{ctx} (at {message.CallerMember} in {Path.GetFileName(message.CallerFile)}:{message.CallerLine})";
        }
    }
}
