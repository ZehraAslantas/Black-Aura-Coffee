namespace BlackAuraCoffee.Api.External;

public record AiChatMessage(string Role, string Text);

public record AiChatResult(bool IsSuccess, string? Reply, string? ErrorMessage);