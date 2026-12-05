using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlackAuraCoffee.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Yonetici")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly IValidator<UpdateStockRequestDto> _updateStockValidator;
    public AdminController(IAdminService adminService, IValidator<UpdateStockRequestDto> updateStockValidator)
    {
        _adminService = adminService;
        _updateStockValidator = updateStockValidator;
    }

    [HttpPut("products/{id}/availability")]
    public async Task<IActionResult> SetAvailability(int id, [FromBody] SetAvailabilityRequestDto request)
    {
        await _adminService.SetAvailabilityAsync(id, request.IsAvailable);
        return NoContent();
    }

    [HttpPut("products/{id}/stock")]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] UpdateStockRequestDto request)
    {
        var validation = await _updateStockValidator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
        }

        await _adminService.UpdateStockAsync(id, request.StockQuantity);
        return NoContent();
    }
}