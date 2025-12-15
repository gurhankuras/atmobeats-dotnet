namespace mobil.Response;
using System.Text.Json.Serialization;

public class SongRecommendation
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("artist")]
    public string Artist { get; set; } = string.Empty;

    [JsonPropertyName("reason")]
    public string? Reason { get; set; }

    [JsonPropertyName("match_score")]
    public int MatchScore { get; set; }
}

public class SongRecommendationResponse
{
    [JsonPropertyName("recommendations")]
    public List<SongRecommendation> Recommendations { get; set; } = new();
}
