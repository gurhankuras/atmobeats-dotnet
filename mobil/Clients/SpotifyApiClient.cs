using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using mobil.Dto;
using mobil.Response;
using mobil.Services;

namespace mobil.Clients;

public sealed class SpotifyApiClient
{
    private readonly HttpClient _http;
    private readonly ISpotifyTokenService _spotifyTokenService;
    private readonly JsonSerializerOptions _jsonOptions;
    
    public SpotifyApiClient(HttpClient http, ISpotifyTokenService spotifyTokenService, JsonSerializerOptions options)
    {
        _http = http;
        _spotifyTokenService = spotifyTokenService;
        _jsonOptions = options;
    }
    
    public async Task<SpotifySearchResponse?> GetSearchArtistsAsync(
        string query,
        CancellationToken cancellationToken = default)
    {
        var token = await _spotifyTokenService.GetAccessTokenAsync(cancellationToken);
        var url = QueryHelpers.AddQueryString("search", new Dictionary<string, string?>
        {
            ["q"] = query,
            ["type"] = "artist"
        });
        
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var response = await _http.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<SpotifySearchResponse>(cancellationToken: cancellationToken, options: _jsonOptions);
    }
    
    public async Task<PlayableTrackDto?> SearchSingleTrackAsync(
        SongRecommendation song,
        CancellationToken cancellationToken)
    {
        var query = $"track:{song.Title} artist:{song.Artist}";
        var url = $"search?q={Uri.EscapeDataString(query)}&type=track&limit=1";

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        var token = await _spotifyTokenService.GetAccessTokenAsync(cancellationToken);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await _http.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var searchResponse =
            await response.Content.ReadFromJsonAsync<SpotifySearchResponse>(cancellationToken: cancellationToken, options: _jsonOptions);

        var track = searchResponse?
            .Tracks?
            .Items
            .FirstOrDefault();

        if (track == null)
            return null;

        var artistName = track.Artists.FirstOrDefault()?.Name ?? song.Artist;
        var imageUrl = track.Album.Images.FirstOrDefault()?.Url;

        return new PlayableTrackDto
        {
            Title = track.Name,
            Artist = artistName,
            SpotifyUrl = track.ExternalUrls.Spotify,
            SpotifyUri = track.Uri,
            AlbumImageUrl = imageUrl
        };
    }

}
