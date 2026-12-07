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
    private readonly IValidator<RegisterRequestDto> _registerValidator;
    private readonly IValidator<ResetPasswordRequestDto> _resetPasswordValidator;

    public AdminController(IAdminService adminService, IValidator<UpdateStockRequestDto> updateStockValidator, IValidator<UpdatePriceRequestDto> updatePriceValidator, IValidator<CreateProductRequestDto> createProductValidator, IValidator<RegisterRequestDto> registerValidator, IValidator<ResetPasswordRequestDto> resetPasswordValidator)
    {
        _adminService = adminService;
        _updateStockValidator = updateStockValidator;
        _updatePriceValidator = updatePriceValidator;
        _createProductValidator = createProductValidator;
        _registerValidator = registerValidator;
        _resetPasswordValidator = resetPasswordValidator;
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
    public async Task<ActionResult<List<AdminProductDto>>> GetAllProducts()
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

    [HttpPost("staff")]
    public async Task<IActionResult> CreateStaff([FromBody] RegisterRequestDto request)
    {
        var validation = await _registerValidator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
        }
        var staff = await _adminService.CreateStaffAsync(request);
            return Created($"/api/admin/staff/{staff.Id}", staff);
    }

    [HttpGet("staff")]
    public async Task<ActionResult<List<StaffDto>>> GetStaff()
    {
        var staff = await _adminService.GetStaffAsync();
        return Ok(staff);
    }
    [HttpPut("staff/{id}/deactivate")]
    public async Task<IActionResult> DeactivateStaff(int id)
    {
        await _adminService.DeactivateStaffAsync(id);
        return NoContent();
    }
    [HttpPut("staff/{id}/activate")]
    public async Task<IActionResult> ActivateStaff(int id)
    {
       await _adminService.ActivateStaffAsync(id);
        return NoContent();

    }
    [HttpPut("staff/{id}/password")]
    public async Task<IActionResult> ResetStaffPassword(int id, [FromBody] ResetPasswordRequestDto request)
    {
        var validation = await _resetPasswordValidator.ValidateAsync(request);
        if (!validation.IsValid) { 
            return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
        }
        await _adminService.ResetStaffPasswordAsync(id, request.NewPassword);
        return NoContent();
    }

    [HttpGet("reports/daily")]
    public async Task<ActionResult<DailyReportDto>> GetDailyReport([FromQuery] DateOnly? date)
    {
        var reportDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow.AddHours(3));
        var report = await _adminService.GetDailyReportAsync(reportDate);
        return Ok(report);
    }
}
