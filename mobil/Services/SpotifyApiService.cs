using System.Collections.Immutable;
using Microsoft.VisualBasic;
using mobil.Clients;
using mobil.Dto;
using mobil.Response;
using SpotifyImage = mobil.Dto.SpotifyImage;

namespace mobil.Services;

public class SpotifyApiService
{
    private readonly SpotifyApiClient _client;

    public SpotifyApiService(SpotifyApiClient client)
    {
        _client = client;
    }

    public async Task<IReadOnlyList<SpotifyArtistDto>> SearchAsync(string query)
    {
        var response = await _client.GetSearchArtistsAsync(query);
        if (response == null)
        {
            return ImmutableList<SpotifyArtistDto>.Empty;
        }

        var artists = response.Artists.Items
            .Where(x => x.Popularity > 0)
            .Select(x =>
            {
                return new SpotifyArtistDto
                {
                    Id = x.Id,
                    Images = x.Images,
                    Name = x.Name,
                    Popularity = x.Popularity,
                };
            })
        .ToImmutableList();
        return artists;
    }
    
    public async Task<IReadOnlyList<PlayableTrackDto>> EnrichWithSpotifyAsync(
        IReadOnlyList<SongRecommendation> aiSongs,
        CancellationToken cancellationToken = default)
    {
        var tasks = aiSongs
            .Select(song => _client.SearchSingleTrackAsync(song, cancellationToken))
            .ToList();

        var results = await Task.WhenAll(tasks);

        return results
            .Where(x => x is not null)
            .Cast<PlayableTrackDto>()
            .ToList();
    }

}