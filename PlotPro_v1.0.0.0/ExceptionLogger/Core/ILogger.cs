using ExceptionLogger.Appenders;
using ExceptionLogger.Extensions;
//using ExceptionLogger.Factory;
using ExceptionLogger.Interfaces;
using ExceptionLogger.Metrics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Threading.Tasks;

namespace ExceptionLogger.Core
{
    public interface ILogger
    {
        Task LogAsync(LogLevel level, string message,
           [CallerMemberName] string caller = "",
           [CallerFilePath] string file = "",
           [CallerLineNumber] int line = 0);

        Task DebugAsync(string message,
            [CallerMemberName] string caller = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0);

        Task InfoAsync(string message,
            [CallerMemberName] string caller = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0);

        Task WarnAsync(string message,
            [CallerMemberName] string caller = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0);

        Task ErrorAsync(string message,
            [CallerMemberName] string caller = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0);

        Task FatalAsync(string message,
            [CallerMemberName] string caller = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0);
    }

    public class Logger : ILogger, IDisposable
    {
        private readonly string _name;
        private readonly LogLevel _minLevel;
        private readonly IEnumerable<ILogAppender> _appenders;
        private readonly ILogAppender _appender;
        private readonly IRollingPolicy _rollingPolicy;
        private readonly IMetricsPublisher _metricsPublisher;
        private readonly LoggerMetrics _metrics = new();


        private readonly Channel<LogMessage> _channel;
        private readonly CancellationTokenSource _cts = new();
        private readonly Task _worker;
        private int _fileIndex = 0;
        private string _currentFile;
        public LogLevel LogLevel { get; set; } = LogLevel.INFO;
        public Logger(string name, IEnumerable<ILogAppender> appenders, LogLevel minLevel,
        IRollingPolicy rollingPolicy = null, IMetricsPublisher metricsPublisher = null)
        {
            _name = name ?? throw new ArgumentNullException(nameof(name));
            _minLevel = minLevel;
            _appenders = appenders ?? throw new ArgumentNullException(nameof(appenders));
            _rollingPolicy = rollingPolicy;
            _metricsPublisher = metricsPublisher;

            _channel = Channel.CreateUnbounded<LogMessage>(new UnboundedChannelOptions
            {
                SingleReader = true,
                SingleWriter = false
            });

            _worker = Task.Run(ProcessQueueAsync);
        }


        private async Task ProcessQueueAsync()
        {
            await foreach (var log in _channel.Reader.ReadAllAsync(_cts.Token).ConfigureAwait(false))
            {
                var sw = Stopwatch.StartNew();
                try
                {
                    foreach (var appender in _appenders)
                    {
                        await appender.AppendAsync(log).ConfigureAwait(false);
                    }
                    sw.Stop();
                    _metrics.RecordLatency(sw.Elapsed);
                }
                catch
                {
                    _metrics.RecordFailure();
                }

                _metricsPublisher?.Publish(_metrics);
            }
        }


        public void Dispose()
        {
            _cts.Cancel();
            _channel.Writer.TryComplete();
            try { _worker.Wait(); } catch { }
            _appender?.Dispose();
            _cts.Dispose();
        }

        public Task DebugAsync(string message,
            [CallerMemberName] string caller = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0) =>
            LogAsync(LogLevel.DEBUG, message, caller, file, line);

        public Task InfoAsync(string message,
            [CallerMemberName] string caller = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0) =>
            LogAsync(LogLevel.INFO, message, caller, file, line);

        public Task WarnAsync(string message,
            [CallerMemberName] string caller = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0) =>
            LogAsync(LogLevel.WARN, message, caller, file, line);

        public Task ErrorAsync(string message,
            [CallerMemberName] string caller = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0) =>
            LogAsync(LogLevel.ERROR, message, caller, file, line);

        public Task FatalAsync(string message,
            [CallerMemberName] string caller = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0) =>
            LogAsync(LogLevel.FATAL, message, caller, file, line);

        public async Task LogAsync(LogLevel level, string message,
            [CallerMemberName] string caller = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0)
        {
            if (level < _minLevel) return;

            var log = new LogMessage
            {
                Timestamp = DateTime.UtcNow,
                Level = level,
                LoggerName = _name,
                Message = message,
                ThreadId = Thread.CurrentThread.ManagedThreadId.ToString(),
                CallerMember = caller,
                CallerFile = file,
                CallerLine = line,
                Context = new Dictionary<string, string>(LoggerContext.GetAll())
            };

            _metrics.RecordEnqueue();
            await _channel.Writer.WriteAsync(log).ConfigureAwait(false);
        }

    }

    public static class LoggerContext
    {
        private static readonly AsyncLocal<Dictionary<string, string>> _state = new();


        public static void Put(string key, string value)
        {
            if (_state.Value == null) _state.Value = new Dictionary<string, string>();
            _state.Value[key] = value;
        }


        public static void Remove(string key) => _state.Value?.Remove(key);
        public static IReadOnlyDictionary<string, string> GetAll() => _state.Value ?? new Dictionary<string, string>();
        public static void Clear() => _state.Value = null;
    }

    public class LoggerFactory : IDisposable
    {
        private readonly Dictionary<string, Logger> _loggers = new();
        private readonly object _sync = new();
        private readonly Func<IEnumerable<ILogAppender>> _defaultAppendersFactory;
        private readonly LogLevel _defaultMinLevel;


        public LoggerFactory(LogLevel defaultMinLevel, Func<IEnumerable<ILogAppender>> defaultAppendersFactory)
        {
            _defaultMinLevel = defaultMinLevel;
            _defaultAppendersFactory = defaultAppendersFactory;
        }

        public ILogger CreateLogger(string name, LogLevel? minLevel = null, IEnumerable<ILogAppender> appenders = null)
        {
            lock (_sync)
            {
                if (_loggers.TryGetValue(name, out var existing)) return existing;

                var apps = appenders ?? _defaultAppendersFactory?.Invoke() ?? new List<ILogAppender>();
                var logger = new Logger(name, apps, minLevel ?? _defaultMinLevel);
                _loggers[name] = logger;
                return logger;
            }
        }


        public void Dispose()
        {
            foreach (var kv in _loggers) kv.Value.Dispose();
            _loggers.Clear();
        }
    }
}
