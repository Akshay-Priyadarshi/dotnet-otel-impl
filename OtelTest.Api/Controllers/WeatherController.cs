using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OtelTest.Api.Models;

namespace OtelTest.Api.Controllers
{
    [Route("weather")]
    [ApiController]
    public class WeatherController(ILogger<WeatherController> logger) : ControllerBase
    {
        [HttpGet("forecast", Name = "GetWeatherForecast")]
        public IActionResult GetWeatherForecast()
        {
            var summaries = new[]
            {
                "Freezing",
                "Bracing",
                "Chilly",
                "Cool",
                "Mild",
                "Warm",
                "Balmy",
                "Hot",
                "Sweltering",
                "Scorching",
            };
            ActivitySource source = new("OtelTest.Api.WeatherController");
            using var activity = source.StartActivity("GenerateWeatherForecast");
            activity?.SetTag("custom.tag", "custom value");
            logger.LogInformation("Generating weather forecast");
            var forecast = Enumerable
                .Range(1, 5)
                .Select(index => new WeatherForecast(
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
                .ToArray();
            logger.LogInformation("Weather forecast generated successfully");
            activity?.SetStatus(ActivityStatusCode.Ok, "Forecast generated");
            return Ok(forecast);
        }
    }
}
