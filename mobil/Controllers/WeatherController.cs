using Microsoft.AspNetCore.Mvc;
using mobil.Clients;
using mobil.Request;
using mobil.Response;

namespace mobil.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherController : ControllerBase
{
    private readonly WeatherService _service;

    public WeatherController(WeatherService service)
    {
        _service = service;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<GetWeatherResponse>> GetWeather([FromQuery] double latitude, [FromQuery] double longitude)
    {
        var request = new OpenWeatherRequest()
        {
            Latitude = latitude,
            Longitude = longitude
        };
        var response = await _service.GetCurrentWeatherAsync(request.Latitude, request.Longitude);
        return Ok(response);
    }
}