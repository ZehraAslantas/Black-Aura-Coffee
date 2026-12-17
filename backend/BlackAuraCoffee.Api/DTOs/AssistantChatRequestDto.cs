namespace BlackAuraCoffee.Api.DTOs;

public record AssistantChatRequestDto(string Message, List<AssistantMessageDto>? History);