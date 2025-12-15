using System.Text.Json;
using mobil.Response;
using OpenAI.Chat;

public class MusicRecommendationService
{
    private readonly ChatClient _chatClient;

    public MusicRecommendationService(ChatClient chatClient)
    {
        _chatClient = chatClient;
    }

    public async Task<IReadOnlyList<SongRecommendation>> GetRecommendationsAsync(
        double temperatureC,
        string weatherDescription,
        IReadOnlyCollection<string> genres,
        IReadOnlyCollection<string> favoriteArtists,
        CancellationToken cancellationToken = default)
    {
        var systemMessage = new SystemChatMessage(MusicRecommendationPromptConfig.SystemPrompt);

        var userPrompt = MusicRecommendationPromptConfig.BuildUserPrompt(
            temperatureC,
            weatherDescription,
            genres,
            favoriteArtists);

        var userMessage = new UserChatMessage(userPrompt);

        var messages = new List<ChatMessage>
        {
            systemMessage,
            userMessage
        };

        var options = MusicRecommendationPromptConfig.CreateChatOptions();

        var completion = await _chatClient.CompleteChatAsync(
            messages,
            options,
            cancellationToken);

        var json = completion.Value.Content[0].Text;

        var result = JsonSerializer.Deserialize<SongRecommendationResponse>(json);

        return result?.Recommendations.ToArray() ?? [];
    }
    
}