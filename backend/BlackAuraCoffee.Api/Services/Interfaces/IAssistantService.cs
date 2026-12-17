using BlackAuraCoffee.Api.DTOs;

namespace BlackAuraCoffee.Api.Services.Interfaces;

public interface IAssistantService
{
    Task<AssistantChatResponseDto> ChatAsync(int userId, AssistantChatRequestDto request);
    Task<AssistantQuotaDto> GetQuotaAsync(int userId);
}