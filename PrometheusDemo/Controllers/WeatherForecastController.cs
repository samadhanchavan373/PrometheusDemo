using Microsoft.AspNetCore.Mvc;

namespace PrometheusDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly MetricsService _metrics;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, MetricsService metrics)
        {
            _logger = logger;
            _metrics = metrics;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            // Track request with histogram (duration)
            using (_metrics.TrackRequestDuration("/WeatherForecast"))
            // Track request with summary (latency)
            using (_metrics.TrackRequestLatency("/WeatherForecast"))
            {
                // Increment request counter
                _metrics.IncrementRequestCounter("/WeatherForecast", "GET", 200);

                // Simulate active users
                _metrics.IncreaseActiveUsers();

                // Update memory usage
                _metrics.UpdateMemoryUsage();

                var forecast = Enumerable.Range(1, 5).Select(index => new WeatherForecast
                {
                    Date = DateTime.Now.AddDays(index),
                    TemperatureC = Random.Shared.Next(-20, 55),
                    Summary = Summaries[Random.Shared.Next(Summaries.Length)]
                })
                .ToArray();

                // Simulate response size tracking
                _metrics.ObserveResponseSize(1024); // Example: 1KB response

                // Simulate queue operations
                _metrics.SetQueueSize("processing_queue", Random.Shared.Next(0, 100));

                _metrics.DecreaseActiveUsers();

                return forecast;
            }
        }

        [HttpGet("error")]
        public IActionResult SimulateError()
        {
            _metrics.IncrementRequestCounter("/WeatherForecast/error", "GET", 500);
            _metrics.IncrementErrorCounter("simulated_error");

            return StatusCode(500, "Simulated error");
        }

        [HttpPost]
        public IActionResult Post([FromBody] WeatherForecast forecast)
        {
            using (_metrics.TrackRequestDuration("/WeatherForecast"))
            {
                _metrics.IncrementRequestCounter("/WeatherForecast", "POST", 201);
                return CreatedAtRoute("GetWeatherForecast", forecast);
            }
        }
    }
}
