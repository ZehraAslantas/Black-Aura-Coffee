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
    private readonly IOrderService _orderService;

    public CashierController(ICashierService cashierService, IOrderService orderService)
    {
        _cashierService = cashierService;
        _orderService = orderService;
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

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        await _orderService.CancelOrderAsync(id, GetUserId(), true, GetIp());
        return NoContent();
    }
    private string GetIp()
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        return string.IsNullOrEmpty(ip) || ip == "::1" ? "127.0.0.1" : ip;
    }
}