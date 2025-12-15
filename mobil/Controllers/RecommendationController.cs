using Microsoft.AspNetCore.Mvc;
using mobil.Dto;
using mobil.Response;
using mobil.Services;

[ApiController]
[Route("api/[controller]")]
public class RecommendationController : ControllerBase
{
    private readonly MusicRecommendationService _service;
    private readonly SpotifyApiService _spotifyApiService;

    public RecommendationController(MusicRecommendationService service, SpotifyApiService spotifyApiService)
    {
        _service = service;
        _spotifyApiService = spotifyApiService;
    }

    [HttpPost]
    public async Task<ActionResult<IReadOnlyList<PlayableTrackDto>>> Get(
        [FromBody] RecommendationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetRecommendationsAsync(
            request.TemperatureC,
            request.WeatherDescription,
            request.Genres,
            request.FavoriteArtists,
            cancellationToken);

        var res = await _spotifyApiService.EnrichWithSpotifyAsync(result.ToArray());
        
        return Ok(res);
    }
}

public class RecommendationRequest
{
    public double TemperatureC { get; set; }

    public string WeatherDescription { get; set; } = string.Empty;

    public List<string> Genres { get; set; } = new();

    public List<string> FavoriteArtists { get; set; } = new();
}