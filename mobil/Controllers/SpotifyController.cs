using Microsoft.AspNetCore.Mvc;
using mobil.Clients;
using mobil.Dto;
using mobil.Response;
using mobil.Services;

namespace mobil.Controllers;

[ApiController]
[Route("[controller]")]
public class SpotifyController: ControllerBase
{
    private readonly ILogger<SpotifyController> _logger;
    private readonly SpotifyApiService _spotifyApiService;

    public SpotifyController(ILogger<SpotifyController> logger, SpotifyApiService spotifyApiService)
    {
        _logger = logger;
        _spotifyApiService = spotifyApiService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<SpotifyArtistDto>>> SearchArtists([FromQuery] string query)
    {
        var response = await _spotifyApiService.SearchAsync(query);
        return Ok(response);
    }
}