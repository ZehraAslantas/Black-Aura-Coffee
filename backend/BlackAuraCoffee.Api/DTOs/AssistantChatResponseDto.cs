namespace BlackAuraCoffee.Api.DTOs;

public record AssistantChatResponseDto(string Reply, int RemainingMessages, List<SuggestedProductDto> SuggestedProducts);