using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Entities;

namespace BlackAuraCoffee.Api.Services.Interfaces;

public interface ICashierService
{
    Task AdvanceStatusAsync(int orderId, int baristaId);
    Task<List<CashierOrderDto>> GetActiveOrdersAsync();

}