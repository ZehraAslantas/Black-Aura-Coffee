namespace BlackAuraCoffee.Api.External;

public interface IAiChatService
{
    Task<AiChatResult> GenerateReplyAsync(string systemPrompt, List<AiChatMessage> messages);
}