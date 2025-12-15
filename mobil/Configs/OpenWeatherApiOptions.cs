namespace mobil.Configs;

public sealed class OpenWeatherApiOptions
{
    public static string Key => "OpenWeatherApi";
    public string ApiKey { get; set; }
    public string BaseAddress { get; set; }
    public string Path  { get; set; }
}