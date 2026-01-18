using Prometheus;
using PrometheusDemo;

var builder = WebApplication.CreateBuilder(args);



// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<MetricsService>();


var app = builder.Build();


    app.UseSwagger();
    app.UseSwaggerUI();


app.UseHttpsRedirection();

// Use Prometheus middleware to expose metrics
app.UseMetricServer(); // Exposes /metrics endpoint
app.UseHttpMetrics(); // Collects HTTP metrics automatically

app.UseAuthorization();
app.MapControllers();

app.Run();
