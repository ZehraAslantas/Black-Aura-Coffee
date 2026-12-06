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
    private readonly IValidator<UpdatePriceRequestDto> _updatePriceValidator;
    private readonly IValidator<CreateProductRequestDto> _createProductValidator;

    public AdminController(IAdminService adminService, IValidator<UpdateStockRequestDto> updateStockValidator, IValidator<UpdatePriceRequestDto> updatePriceValidator, IValidator<CreateProductRequestDto> createProductValidator)
    {
        _adminService = adminService;
        _updateStockValidator = updateStockValidator;
        _updatePriceValidator = updatePriceValidator;
        _createProductValidator = createProductValidator;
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

    [HttpPut("sizes/{id}/price")]
    public async Task<IActionResult> UpdatePrice(int id, [FromBody] UpdatePriceRequestDto request)
    {
        var validation = await _updatePriceValidator.ValidateAsync(request);
        if (!validation.IsValid) 
        {
            return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
        }
         await _adminService.UpdatePriceAsync(id, request.Price);
        return NoContent();
    }

    [HttpGet("products")]
    public async Task<IActionResult> GetAllProducts()
    {
        var products = await _adminService.GetAllProductsAsync();
        return Ok(products);
    }

    [HttpPost("products")]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequestDto request)
    {
        var validation = await _createProductValidator.ValidateAsync(request);
        if (!validation.IsValid)
            return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));

        var product = await _adminService.CreateProductAsync(request);
        return Created($"/api/products/{product.Id}", product);
    }
}