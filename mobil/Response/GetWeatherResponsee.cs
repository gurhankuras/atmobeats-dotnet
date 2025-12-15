namespace mobil.Response;

public class GetWeatherResponse
{
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public string? City { get; set; }
    public string? UnitType { get; set; }
    public double? Temperature { get; set; }
}