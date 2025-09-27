using Microsoft.AspNetCore.Mvc;
using WebApplication19.Models;

namespace WebApplication19.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherController : ControllerBase
    {
        private static List<Weather> weatherData = new List<Weather>
    {
        new Weather { City = "Kyiv", Condition = "Sunny", TemperatureCelsius = 25.5f, Humidity = 60, WindSpeed = 10 },
        new Weather { City = "Lviv", Condition = "Cloudy", TemperatureCelsius = 18.3f, Humidity = 70, WindSpeed = 5 },
        new Weather { City = "Odessa", Condition = "Rainy", TemperatureCelsius = 22.1f, Humidity = 80, WindSpeed = 20 }
    };

        // GET https://localhost:7011/api/weather/kyiv
        [HttpGet("{city}")]
        public ActionResult<Weather> GetWeatherByCity(string city)
        {
            var weather = weatherData.FirstOrDefault(
                w => w.City.Equals(city, StringComparison.OrdinalIgnoreCase));

            if (weather == null)
            {
                return NotFound(new { message = "Weather data not found for the city." });
            }

            return Ok(weather);
        }

        // GET https://localhost:7011/api/weather
        [HttpGet]
        public ActionResult<IEnumerable<Weather>> GetAllWeather()
        {
            return Ok(weatherData);
        }
    }

}
