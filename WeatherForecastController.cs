using Microsoft.AspNetCore.Mvc;

namespace ServiceNow_Ticket_Automation_Backend
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly MongoDbService _mongoDbService;

        public WeatherForecastController()
        {
            // Replace with your actual connection string, database, and collection names
            var connectionString = "mongodb://localhost:27017";
            var dbName = "CompassDb";
            var collectionName = "WeatherForecasts";
            _mongoDbService = new MongoDbService(connectionString, dbName, collectionName);
        }

        [HttpGet]
        public ActionResult<List<WeatherForecast>> Get() =>
            _mongoDbService.GetAll();

        [HttpGet("{id}")]
        public ActionResult<WeatherForecast> Get(string id)
        {
            var forecast = _mongoDbService.GetById(id);
            if (forecast == null) return NotFound();
            return forecast;
        }

        [HttpPost]
        public IActionResult Create([FromBody] WeatherForecast forecast)
        {
            _mongoDbService.Create(forecast);
            return CreatedAtAction(nameof(Get), new { id = forecast.Id }, forecast);
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, [FromBody] WeatherForecast forecast)
        {
            var existing = _mongoDbService.GetById(id);
            if (existing == null) return NotFound();
            forecast.Id = id;
            _mongoDbService.Update(id, forecast);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var existing = _mongoDbService.GetById(id);
            if (existing == null) return NotFound();
            _mongoDbService.Delete(id);
            return NoContent();
        }
    }
}