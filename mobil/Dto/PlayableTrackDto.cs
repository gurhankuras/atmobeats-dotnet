namespace mobil.Dto;

public class PlayableTrackDto
{
    public string Title { get; set; } = string.Empty;
    public string Artist { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public int MatchScore { get; set; }  
    public string SpotifyUrl { get; set; } = string.Empty;
    public string SpotifyUri { get; set; } = string.Empty;
    public string? AlbumImageUrl { get; set; }
}
