namespace BlackAuraCoffee.Api.Services.Interfaces;

public interface IAdminService
{
    Task SetAvailabilityAsync(int productId, bool isAvailable);
}