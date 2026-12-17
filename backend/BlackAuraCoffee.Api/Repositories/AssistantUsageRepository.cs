using BlackAuraCoffee.Api.Data;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlackAuraCoffee.Api.Repositories
{
    public class AssistantUsageRepository : IAssistantUsageRepository
    {
        private readonly AppDbContext _context;

        public AssistantUsageRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(AssistantUsage usage)
        {
            await _context.AssistantUsages.AddAsync(usage);
            await _context.SaveChangesAsync();
        }

        public async Task<int> CountSinceAsync(int userId, DateTime sinceUtc)
        {
            return await _context.AssistantUsages
                .CountAsync(u => u.UserId == userId && u.CreatedAt >= sinceUtc);
        }
    }
}
