using BlackAuraCoffee.Api.Entities;

namespace BlackAuraCoffee.Api.Repositories.Interfaces
{
    public interface IAssistantUsageRepository
    {
        Task<int> CountSinceAsync(int userId, DateTime sinceUtc);
        Task AddAsync(AssistantUsage usage);
    }
}
