using ExceptionLogger.Interfaces;


namespace ExceptionLogger.Extensions
{
    public class TimeBasedRollingPolicy : IRollingPolicy
    {
        private readonly TimeSpan _interval;
        private DateTime _nextRoll;


        public TimeBasedRollingPolicy(TimeSpan interval)
        {
            _interval = interval;
            _nextRoll = DateTime.UtcNow.Add(_interval);
        }


        public bool ShouldRoll(string filePath, LogMessage nextMessage)
        {
            if (DateTime.UtcNow >= _nextRoll)
            {
                _nextRoll = DateTime.UtcNow.Add(_interval);
                return true;
            }
            return false;
        }


        public string GetNextFileName(string baseFileName, int index)
        {
            return $"{baseFileName}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.log";
        }
    }

    public interface IRollingPolicy
    {
        bool ShouldRoll(string filePath, LogMessage nextMessage);
        string GetNextFileName(string baseFileName, int index);
    }

    public class SizeBasedRollingPolicy : IRollingPolicy
    {
        private readonly long _maxFileSizeBytes;


        public SizeBasedRollingPolicy(long maxFileSizeBytes)
        {
            _maxFileSizeBytes = maxFileSizeBytes > 0 ? maxFileSizeBytes : 100;
        }


        public bool ShouldRoll(string filePath, LogMessage nextMessage)
        {
            if (!File.Exists(filePath)) return false;
            var fileInfo = new FileInfo(filePath);
            return fileInfo.Length >= _maxFileSizeBytes;
        }


        public string GetNextFileName(string baseFileName, int index)
        {
            return index == 0 ? $"{baseFileName}.log" : $"{baseFileName}_{index}.log";
        }
    }
}
