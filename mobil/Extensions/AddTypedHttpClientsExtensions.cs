using Microsoft.Extensions.Options;
using mobil.Clients;
using mobil.Configs;

namespace mobil.Extensions;

public static class AddTypedHttpClientsExtensions
{
    public static IServiceCollection AddTypedHttpClients(this IServiceCollection services)
    {
        services.AddHttpClient<OpenWeatherClient>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<OpenWeatherApiOptions>>().Value;
            var url = options.BaseAddress + options.Path + '/';
            client.BaseAddress = new Uri(url);
        });
        
        services.AddHttpClient<SpotifyAuthClient>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<SpotifyOptions>>().Value;
            client.BaseAddress = new Uri(options.Auth.BaseUrl + '/');
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        });
        
        services.AddHttpClient<SpotifyApiClient>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<SpotifyOptions>>().Value;
            client.BaseAddress = new Uri(options.Api.BaseUrl + '/' + options.Api.Version + '/');
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        });
        return services;
    }
}