using System.Text.Json;
using Microsoft.Extensions.Options;
using mobil.Configs;
using mobil.Response;
using mobil.Services;
using OpenAI.Chat;

namespace mobil.Extensions;

public static class ConfigureDependenciesExtensions
{
    public static IServiceCollection ConfigureDependencies(this IServiceCollection services)
    {
        services.AddScoped<WeatherService>();
        services.AddSingleton<ISpotifyTokenService, SpotifyTokenService>();
        services.AddTransient<GenreService>();
        services.AddTransient<SpotifyApiService>();
        services.AddSingleton(new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            DictionaryKeyPolicy = JsonNamingPolicy.SnakeCaseLower
        });
        
        services.AddSingleton<ChatClient>(sp =>
        {
            var apiKey = sp.GetRequiredService<IOptions<OpenAIOptions>>().Value.ApiKey;
            var model = "gpt-4o-mini";
            return new ChatClient(model: model, apiKey: apiKey);
        });
        services.AddTransient<MusicRecommendationService>();
        return services;
    }
}