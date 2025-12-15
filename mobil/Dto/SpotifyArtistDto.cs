namespace mobil.Dto;

public class SpotifyArtistDto
{
    public string Id { get; set; }
    public List<SpotifyImage> Images { get; set;  }
    public string Name { get; set; }
    public int? Popularity { get; set; }
}

public class SpotifyImage
{
    public string Url { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
}