using ExceptionLogger.Appenders;
using ExceptionLogger.Core;
using ExceptionLogger.Interfaces;
using Plot.Application.Services;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Plot.Infrastructure.Logging
{
    public sealed class AppLoggerFactory : IAppLoggerFactory, IDisposable
    {
        private readonly LoggerFactory _factory; // from your DLL

        public AppLoggerFactory()
        {
            _factory = new LoggerFactory(
                LogLevel.DEBUG,
                () => new ILogAppender[]
                {
                    new FileAppender("logs", "plotpro", 500, new DefaultLogFormatter()),
                    new ConsoleAppender(new DefaultLogFormatter())
                });
        }

        public IAppLogger Create(string name)
        {
            var inner = _factory.CreateLogger(name); // from your DLL
            return new AppLogger(inner);
        }

        public void Dispose()
        {
            if (_factory is IDisposable d) d.Dispose();
        }

        private sealed class AppLogger : IAppLogger
        {
            private readonly ILogger _inner; // from your DLL
            public AppLogger(ILogger inner) => _inner = inner;

            public Task Info(string m) => _inner.InfoAsync(m);
            public Task Warn(string m) => _inner.WarnAsync(m);
            public Task Error(string m) => _inner.ErrorAsync(m);

            public Task Error(Exception ex, string? m = null)
            {
                var msg = m is null ? ex.ToString() : $"{m}: {ex}";
                return _inner.ErrorAsync(msg);
            }
        }
    }

    public sealed class BindingTraceListener : TraceListener
    {
        private readonly IAppLogger _log;
        public BindingTraceListener(IAppLoggerFactory lf) => _log = lf.Create("Binding");
        public override void Write(string? message) { }
        public override void WriteLine(string? message)
        {
            if (!string.IsNullOrWhiteSpace(message))
                _ = _log.Warn("[Binding] " + message);
        }
    }
}
