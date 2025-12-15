using mobil.Configs;

namespace mobil.Extensions;

public static class AppSettingsExtensions
{
    public static IServiceCollection ConfigureAppSettingsOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<OpenWeatherApiOptions>(
            configuration.GetSection(key: OpenWeatherApiOptions.Key)
        );
        services.Configure<SpotifyOptions>(
            configuration.GetSection(key: SpotifyOptions.Key)
        );
        services.Configure<OpenAIOptions>(
            configuration.GetSection(key: OpenAIOptions.Key)
        );
        return services;
    }
}