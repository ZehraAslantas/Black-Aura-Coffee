using BlackAuraCoffee.Api.Entities;

namespace BlackAuraCoffee.Api.Repositories.Interfaces;

public interface IPasswordResetTokenRepository
{
    Task AddAsync(PasswordResetToken token);
    Task<PasswordResetToken?> GetByTokenHashAsync(string tokenHash);
    Task SaveChangesAsync();
}