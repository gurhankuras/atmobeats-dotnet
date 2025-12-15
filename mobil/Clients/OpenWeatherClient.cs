using System.Globalization;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using mobil.Configs;
using mobil.Extensions;
using mobil.Request;
using mobil.Response;

namespace mobil.Clients;

public class OpenWeatherClient
{
    private readonly HttpClient _httpClient;
    private readonly OpenWeatherApiOptions _openWeatherApiOptions;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public OpenWeatherClient(HttpClient httpClient, IOptions<OpenWeatherApiOptions> openWeatherApiOptions, IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _openWeatherApiOptions = openWeatherApiOptions.Value;
    }

    public async Task<OpenWeatherResponse?> GetCurrentWeatherAsync(double latitude, double longitude)
    {
        string lang = _httpContextAccessor.GetRequestLanguage();
        string path = GetCurrentWeatherPath(latitude, longitude, lang);
        var response = await _httpClient.GetAsync(path);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<OpenWeatherResponse>();
    }

    private String GetCurrentWeatherPath(double latitude, double longitude, string language = "en")
    {
        var queryParams = new Dictionary<string, string?>
        {
            ["lat"] = latitude.ToString(CultureInfo.InvariantCulture),
            ["lon"] = longitude.ToString(CultureInfo.InvariantCulture),
            ["appid"] = _openWeatherApiOptions.ApiKey,
            ["lang"] = language,
            ["units"] = "metric"
        };
        return QueryHelpers.AddQueryString("weather", queryParams);
    }
}
