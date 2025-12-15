namespace mobil.Configs;

public class SpotifyOptions
{
    public static string Key = "Spotify";
    public string ClientId { get; set; }
    public string ClientSecret { get; set; }
    
    public AuthOptions Auth { get; set; }
    public ApiOptions Api { get; set; }
    
    public class AuthOptions
    {
        public string BaseUrl { get; set; }
        public string TokenPath { get; set; }
    }
    
    public class ApiOptions
    {
        public string BaseUrl { get; set; }
        public string Version { get; set; }
    }
}