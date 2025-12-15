using mobil.Dto;

namespace mobil.Response;

public class SpotifySearchResponse
{
    public SpotifyTracks Tracks { get; set; }
    public Artists Artists { get; set; }
}

public class Artists
{
    public string Href { get; set; }
    public int? Limit { get; set; }
    public string Next { get; set; }
    public int? Offset { get; set; }
    public object Previous { get; set; }
    public int? Total { get; set; }
    public List<Item> Items { get; set; }
}

public class ExternalUrls
{
    public string Spotify { get; set; }
}

public class Followers
{
    public object Href { get; set; }
    public int? Total { get; set; }
}


public class Item
{
    public ExternalUrls ExternalUrls { get; set; }
    public Followers Followers { get; set; }
    public List<string> Genres { get; set; }
    public string Href { get; set; }
    public string Id { get; set; }
    public List<SpotifyImage> Images { get; set; }
    public string Name { get; set; }
    public int? Popularity { get; set; }
    public string Type { get; set; }
    public string Uri { get; set; }
}



public class SpotifyTracks
{
    public List<SpotifyTrack> Items { get; set; } = new();
}

public class SpotifyTrack
{
    public string Name { get; set; } = string.Empty;

    public string Uri { get; set; } = string.Empty;

    public SpotifyExternalUrls ExternalUrls { get; set; } = new();

    public List<SpotifyArtist> Artists { get; set; } = new();

    public SpotifyAlbum Album { get; set; } = new();
}

public class SpotifyExternalUrls
{
    public string Spotify { get; set; }
}

public class SpotifyArtist
{
    public string Name { get; set; } = string.Empty;
}

public class SpotifyAlbum
{
    public List<SpotifyImage> Images { get; set; } = new();
}

