namespace mobil.Response;

public sealed class SpotifyTokenResponse
{
    public string AccessToken { get; set; } = default!;
    public string TokenType { get; set; } = default!;
    public int ExpiresIn { get; set; }
}
