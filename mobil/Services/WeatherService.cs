using mobil.Clients;
using mobil.Response;

public class WeatherService
{
    private readonly OpenWeatherClient _client;

    public WeatherService(OpenWeatherClient client)
    {
        _client = client;
    }

    public async Task<GetWeatherResponse?> GetCurrentWeatherAsync(double lat, double lon)
    {
        var apiResponse = await _client.GetCurrentWeatherAsync(lat, lon);
        if (apiResponse is null) return null;

        var flooredTemp = Math.Floor(apiResponse.Main.Temp);

        return new GetWeatherResponse()
        {
            City = apiResponse.Name,
            Temperature = flooredTemp,
            Description = apiResponse.Weather.FirstOrDefault()?.Description,
            Icon = apiResponse.Weather?.FirstOrDefault()?.Icon,
            UnitType = "metric"
        };
    }
}