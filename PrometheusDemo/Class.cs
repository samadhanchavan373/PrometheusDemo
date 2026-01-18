using Prometheus;

namespace PrometheusDemo
{
    public class MetricsService
    {
        // COUNTER: Monotonically increasing value
        // Use for: Request counts, error counts, tasks completed
        private readonly Counter _requestCounter = Metrics.CreateCounter(
            "myapp_requests_total",
            "Total number of requests",
            new CounterConfiguration
            {
                LabelNames = new[] { "endpoint", "method", "status" }
            });

        private readonly Counter _errorCounter = Metrics.CreateCounter(
            "myapp_errors_total",
            "Total number of errors",
            new CounterConfiguration
            {
                LabelNames = new[] { "error_type" }
            });

        // GAUGE: Value that can go up or down
        // Use for: Current memory usage, active connections, queue size
        private readonly Gauge _activeUsers = Metrics.CreateGauge(
            "myapp_active_users",
            "Number of currently active users");

        private readonly Gauge _queueSize = Metrics.CreateGauge(
            "myapp_queue_size",
            "Current queue size",
            new GaugeConfiguration
            {
                LabelNames = new[] { "queue_name" }
            });

        private readonly Gauge _memoryUsage = Metrics.CreateGauge(
            "myapp_memory_usage_bytes",
            "Current memory usage in bytes");

        // HISTOGRAM: Samples observations and counts them in buckets
        // Use for: Request durations, response sizes
        private readonly Histogram _requestDuration = Metrics.CreateHistogram(
            "myapp_request_duration_seconds",
            "Histogram of request durations",
            new HistogramConfiguration
            {
                LabelNames = new[] { "endpoint" },
                Buckets = Histogram.LinearBuckets(start: 0.01, width: 0.01, count: 10)
            });

        private readonly Histogram _responseSizeBytes = Metrics.CreateHistogram(
            "myapp_response_size_bytes",
            "Histogram of response sizes",
            new HistogramConfiguration
            {
                Buckets = Histogram.ExponentialBuckets(start: 100, factor: 2, count: 8)
            });

        // SUMMARY: Similar to histogram but calculates quantiles on client side
        // Use for: Request latencies, response times when you need precise percentiles
        private readonly Summary _requestLatency = Metrics.CreateSummary(
            "myapp_request_latency_seconds",
            "Summary of request latencies",
            new SummaryConfiguration
            {
                LabelNames = new[] { "endpoint" },
                Objectives = new[]
                {
                new QuantileEpsilonPair(0.5, 0.05),  // 50th percentile (median) with 5% error
                new QuantileEpsilonPair(0.9, 0.01),  // 90th percentile with 1% error
                new QuantileEpsilonPair(0.99, 0.001) // 99th percentile with 0.1% error
                }
            });

        // Methods to interact with metrics
        public void IncrementRequestCounter(string endpoint, string method, int status)
        {
            _requestCounter.WithLabels(endpoint, method, status.ToString()).Inc();
        }

        public void IncrementErrorCounter(string errorType)
        {
            _errorCounter.WithLabels(errorType).Inc();
        }

        public void SetActiveUsers(double count)
        {
            _activeUsers.Set(count);
        }

        public void IncreaseActiveUsers()
        {
            _activeUsers.Inc();
        }

        public void DecreaseActiveUsers()
        {
            _activeUsers.Dec();
        }

        public void SetQueueSize(string queueName, double size)
        {
            _queueSize.WithLabels(queueName).Set(size);
        }

        public void UpdateMemoryUsage()
        {
            var memoryUsed = GC.GetTotalMemory(false);
            _memoryUsage.Set(memoryUsed);
        }

        public IDisposable TrackRequestDuration(string endpoint)
        {
            return _requestDuration.WithLabels(endpoint).NewTimer();
        }

        public void ObserveResponseSize(double bytes)
        {
            _responseSizeBytes.Observe(bytes);
        }

        public IDisposable TrackRequestLatency(string endpoint)
        {
            return _requestLatency.WithLabels(endpoint).NewTimer();
        }
    }

}
