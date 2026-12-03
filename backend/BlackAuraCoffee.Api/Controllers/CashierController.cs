using System.Security.Claims;
using BlackAuraCoffee.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlackAuraCoffee.Api.Controllers;

[ApiController]
[Route("api/cashier/orders")]
[Authorize(Roles = "Kasa,Yonetici")]
public class CashierController : ControllerBase
{
    private readonly ICashierService _cashierService;

    public CashierController(ICashierService cashierService)
    {
        _cashierService = cashierService;
    }

    [HttpGet]
    public async Task<IActionResult> GetActiveOrders()
    {
        var orders = await _cashierService.GetActiveOrdersAsync();
        return Ok(orders);
    }

    [HttpPut("{id}/advance")]
    public async Task<IActionResult> Advance(int id)
    {
        await _cashierService.AdvanceStatusAsync(id, GetUserId());
        return NoContent();
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}