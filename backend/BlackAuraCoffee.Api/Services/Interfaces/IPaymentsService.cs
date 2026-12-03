using BlackAuraCoffee.Api.DTOs;

namespace BlackAuraCoffee.Api.Services.Interfaces;

public interface IPaymentService
{
    Task<string> StartCheckoutAsync(int userId, string ip, string callbackUrl);
    Task<OrderDto> HandleCallbackAsync(string token, string ip);
}