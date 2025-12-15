using System.Text.Json;
using Microsoft.Extensions.Options;
using mobil.Configs;
using mobil.Response;

namespace mobil.Clients;
public sealed class SpotifyAuthClient
{
    private readonly HttpClient _http;
    private readonly SpotifyOptions _options;
    private readonly JsonSerializerOptions _jsonOptions;


    public SpotifyAuthClient(HttpClient http, IOptions<SpotifyOptions> options, JsonSerializerOptions jsonOptions)
    {
        _http = http;
        _options = options.Value;
        _jsonOptions = jsonOptions;
    }

    public async Task<SpotifyTokenResponse?> GetTokenAsync(
        string clientId,
        string clientSecret,
        CancellationToken cancellationToken = default)
    {
        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = clientId,
            ["client_secret"] = clientSecret
        };

        using var content = new FormUrlEncodedContent(form);

        var response = await _http.PostAsync(_options.Auth.TokenPath, content, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<SpotifyTokenResponse>(cancellationToken: cancellationToken, options: _jsonOptions);
    }
}
