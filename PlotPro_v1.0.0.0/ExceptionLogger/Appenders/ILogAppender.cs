using ExceptionLogger.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionLogger.Appenders
{
    public class ConsoleAppender : ILogAppender
    {
        private readonly ILogFormatter _formatter;


        public ConsoleAppender(ILogFormatter formatter)
        {
            _formatter = formatter;
        }


        public Task AppendAsync(LogMessage msg)
        {
            Console.WriteLine(_formatter.Format(msg));
            return Task.CompletedTask;
        }


        public void Dispose() { }
    }
    public class DatabaseAppender : ILogAppender
    {
        private readonly IDbConnection _connection;


        public DatabaseAppender(IDbConnection connection)
        {
            _connection = connection;
        }


        public Task AppendAsync(LogMessage msg)
        {
            // Example pseudo-implementation
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "INSERT INTO Logs (Timestamp, Level, LoggerName, Message) VALUES (@ts, @lvl, @name, @msg)";
            var p1 = cmd.CreateParameter(); p1.ParameterName = "@ts"; p1.Value = msg.Timestamp; cmd.Parameters.Add(p1);
            var p2 = cmd.CreateParameter(); p2.ParameterName = "@lvl"; p2.Value = msg.Level.ToString(); cmd.Parameters.Add(p2);
            var p3 = cmd.CreateParameter(); p3.ParameterName = "@name"; p3.Value = msg.LoggerName; cmd.Parameters.Add(p3);
            var p4 = cmd.CreateParameter(); p4.ParameterName = "@msg"; p4.Value = msg.Message; cmd.Parameters.Add(p4);


            cmd.ExecuteNonQuery();
            return Task.CompletedTask;
        }


        public void Dispose() => _connection?.Dispose();
    }
    public class FileAppender : ILogAppender
    {
        private readonly string _directory;
        private readonly string _baseFileName;
        private readonly long _maxFileSizeBytes;
        private readonly ILogFormatter _formatter;
        private readonly SemaphoreSlim _lock = new(1, 1);
        private StreamWriter _writer;
        private int _currentIndex = 0;
        private string _currentPath;


        public FileAppender(string directory, string baseFileName, long maxFileSizeBytes, ILogFormatter formatter)
        {
            _directory = directory ?? "log";
            _baseFileName = baseFileName ?? "logfile_1";
            _maxFileSizeBytes = maxFileSizeBytes > 0 ? maxFileSizeBytes : 100;
            _formatter = formatter;


            Directory.CreateDirectory(_directory);
            InitializeWriter();
        }


        private void InitializeWriter()
        {
            _currentIndex = 0;
            _currentPath = Path.Combine(_directory, BuildName(_currentIndex));

            _writer = new StreamWriter(
                new FileStream(_currentPath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite)
            )
            { AutoFlush = true };
        }


        private string BuildName(int index) => index == 0 ? $"{_baseFileName}.log" : $"{_baseFileName}_{index}.log";


        public async Task AppendAsync(LogMessage msg)
        {
            var text = _formatter.Format(msg);
            var bytes = Encoding.UTF8.GetBytes(text + "\n");


            await _lock.WaitAsync().ConfigureAwait(false);
            try
            {
                if (_writer.BaseStream.Length + bytes.Length > _maxFileSizeBytes)
                {
                    Rotate();
                }
                await _writer.WriteLineAsync(text).ConfigureAwait(false);
            }
            finally
            {
                _lock.Release();
            }
        }


        private void Rotate()
        {
            _writer?.Dispose();
            _currentIndex++;
            _currentPath = Path.Combine(_directory, BuildName(_currentIndex));
            _writer = new StreamWriter(new FileStream(_currentPath, FileMode.Create, FileAccess.Write, FileShare.Read)) { AutoFlush = true };
        }


        public void Dispose()
        {
            _writer?.Dispose();
            _lock.Dispose();
        }
    }
    public interface ILogAppender : IDisposable
    {
        Task AppendAsync(LogMessage msg);
    }
    public class HttpAppender : ILogAppender
    {
        private readonly HttpClient _client;
        private readonly string _endpoint;
        private readonly ILogFormatter _formatter;


        public HttpAppender(string endpoint, ILogFormatter formatter)
        {
            _client = new HttpClient();
            _endpoint = endpoint;
            _formatter = formatter;
        }


        public async Task AppendAsync(LogMessage msg)
        {
            var content = new StringContent(_formatter.Format(msg), Encoding.UTF8, "application/json");
            await _client.PostAsync(_endpoint, content);
        }


        public void Dispose() => _client.Dispose();
    }
}
