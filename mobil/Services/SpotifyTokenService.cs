using mobil.Clients;
using mobil.Configs;

namespace mobil.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

public interface ISpotifyTokenService
{
    Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default);
}

public sealed class SpotifyTokenService : ISpotifyTokenService
{
    private const string CacheKey = "spotify_access_token";
    private readonly IMemoryCache _cache;
    private readonly SpotifyAuthClient _authAuthClient;
    private readonly SpotifyOptions _settings;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public SpotifyTokenService(
        IMemoryCache cache,
        SpotifyAuthClient authAuthClient,
        IOptions<SpotifyOptions> options)
    {
        _cache = cache;
        _authAuthClient = authAuthClient;
        _settings = options.Value;
    }

    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue<string>(CacheKey, out var tokenFromCache))
        {
            return tokenFromCache!;
        }

        // 2. Aynı anda birden fazla request’in token almak için çakışmaması için lock
        await _lock.WaitAsync(cancellationToken);
        try
        {
            // Lock'ı alana kadar başka biri token alıp cache'e koymuş olabilir
            if (_cache.TryGetValue<string>(CacheKey, out tokenFromCache))
            {
                return tokenFromCache!;
            }

            // 3. Spotify’dan yeni token al
            var tokenResponse = await _authAuthClient.GetTokenAsync(
                _settings.ClientId,
                _settings.ClientSecret,
                cancellationToken);

            var accessToken = tokenResponse.AccessToken;

            // 4. Expire süresini biraz erken bitirecek şekilde ayarla
            var expiresInSeconds = tokenResponse.ExpiresIn;
            var cacheDuration = TimeSpan.FromSeconds(
                Math.Max(expiresInSeconds - 60, 30)); // güvenlik marjı

            _cache.Set(CacheKey, accessToken, cacheDuration);

            return accessToken;
        }
        finally
        {
            _lock.Release();
        }
    }
}
