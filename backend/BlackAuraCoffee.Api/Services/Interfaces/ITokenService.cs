using BlackAuraCoffee.Api.Entities;

namespace BlackAuraCoffee.Api.Services.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(User user);
}