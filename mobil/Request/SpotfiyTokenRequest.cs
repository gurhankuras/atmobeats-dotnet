namespace mobil.Request;

public sealed class SpotifyTokenRequest
{
    public string GrantType { get; set; } = "client_credentials";
    public string ClientId { get; set; } = default!;
    public string ClientSecret { get; set; } = default!;
}
