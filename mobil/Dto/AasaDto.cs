namespace mobil.Dto;

using System.Text.Json.Serialization;

public sealed class AasaRoot
{
    [JsonPropertyName("applinks")]
    public AasaAppLinks Applinks { get; set; } = new();
}

public sealed class AasaAppLinks
{
    [JsonPropertyName("apps")]
    public List<string> Apps { get; set; } = new();

    [JsonPropertyName("details")]
    public List<AasaDetail> Details { get; set; } = new();
}

public sealed class AasaDetail
{
    [JsonPropertyName("appID")]
    public string AppID { get; set; } = "";

    [JsonPropertyName("paths")]
    public List<string> Paths { get; set; } = new();
}
