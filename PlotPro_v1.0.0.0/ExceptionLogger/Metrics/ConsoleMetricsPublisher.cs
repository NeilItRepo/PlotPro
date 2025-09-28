//using ExceptionLogger.Factory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionLogger.Metrics
{
    public class LoggerMetrics
    {
        public int EnqueuedCount { get; private set; }
        public int FailedCount { get; private set; }
        public TimeSpan AverageLatency =>
        _count == 0 ? TimeSpan.Zero : TimeSpan.FromMilliseconds(_totalLatency / _count);


        private long _totalLatency;
        private int _count;


        public void RecordEnqueue() => EnqueuedCount++;


        public void RecordFailure() => FailedCount++;


        public void RecordLatency(TimeSpan latency)
        {
            _totalLatency += (long)latency.TotalMilliseconds;
            _count++;
        }
    }

    public interface IMetricsPublisher
    {
        void Publish(LoggerMetrics metrics);
    }
    public class ConsoleMetricsPublisher : IMetricsPublisher
    {
        public void Publish(LoggerMetrics metrics)
        {
            Console.WriteLine($"[Metrics] Enqueued={metrics.EnqueuedCount}, Failed={metrics.FailedCount}, AvgLatency={metrics.AverageLatency.TotalMilliseconds:F2} ms");
        }
    }
}
