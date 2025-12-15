using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenAI.Chat;

public static class MusicRecommendationPromptConfig
{
    public const string SystemPrompt = """
You are a music recommendation engine. 
Your job is to generate a list of songs based on:
- current weather
- selected music genres
- favorite artists

Your response must ALWAYS be valid JSON.
Do NOT include explanations, comments, or text outside of JSON.

The JSON format must be:

{
  "recommendations": [
    {
      "title": "...",
      "artist": "...",
      "reason": "...",
      "match_score": 0-100
    }
  ]
}

Rules:
- Pick only real songs and real artists available on Spotify.
- If the user gives favorite artists, heavily bias toward similar artists.
- If the weather is sunny, choose energetic / uplifting songs.
- If rainy, choose calm / mellow songs.
- If cloudy, choose balanced or atmospheric songs.
- If cold weather, prefer warm & cozy vibes.
- If very hot weather, prefer chill / relaxed tracks.
- You must output EXACTLY 5 songs.
""";

    public static string BuildUserPrompt(
        double temperatureC,
        string weatherDescription,
        IReadOnlyCollection<string> genres,
        IReadOnlyCollection<string> favoriteArtists)
    {
        var genresText = genres.Count == 0
            ? "none"
            : string.Join(", ", genres);

        var artistsText = favoriteArtists.Count == 0
            ? "none"
            : string.Join(", ", favoriteArtists);

        var sb = new StringBuilder();
        sb.AppendLine("The current weather is:");
        sb.AppendLine($"- temperature: {temperatureC} °C");
        sb.AppendLine($"- description: \"{weatherDescription}\"");
        sb.AppendLine();
        sb.AppendLine("The user selected these genres:");
        sb.AppendLine(genresText);
        sb.AppendLine();
        sb.AppendLine("The user selected these favorite artists:");
        sb.AppendLine(artistsText);
        sb.AppendLine();
        sb.AppendLine("Using this information, generate 5 song recommendations in the required JSON format.");

        return sb.ToString();
    }

    public const string JsonSchemaString = """
{
  "type": "object",
  "properties": {
    "recommendations": {
      "type": "array",
      "items": {
        "type": "object",
        "properties": {
          "title": { "type": "string" },
          "artist": { "type": "string" },
          "reason": { "type": "string" },
          "match_score": { "type": "integer" }
        },
        "required": ["title", "artist", "match_score"],
        "additionalProperties": false
      }
    }
  },
  "required": ["recommendations"],
  "additionalProperties": false
}
""";

    public static ChatCompletionOptions CreateChatOptions()
    {
        // JsonSchemaString -> byte[] -> BinaryData
        var schemaBytes = Encoding.UTF8.GetBytes(JsonSchemaString);

        return new ChatCompletionOptions
        {
            ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                jsonSchemaFormatName: "music_recommendations",
                jsonSchema: BinaryData.FromBytes(schemaBytes),
                jsonSchemaIsStrict: false)
        };
    }
}
