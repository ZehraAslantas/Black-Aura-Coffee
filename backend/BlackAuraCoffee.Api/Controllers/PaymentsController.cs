using System.Security.Claims;
using BlackAuraCoffee.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlackAuraCoffee.Api.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost("checkout")]
    [Authorize]
    public async Task<IActionResult> Checkout()
    {
        var callbackUrl = $"{Request.Scheme}://{Request.Host}/api/payments/callback";
        var paymentPageUrl = await _paymentService.StartCheckoutAsync(GetUserId(), GetIp(), callbackUrl);
        return Ok(new { paymentPageUrl });
    }

    [HttpPost("callback")]
    [AllowAnonymous]
    public async Task<IActionResult> Callback([FromForm] string token)
    {
        var order = await _paymentService.HandleCallbackAsync(token, GetIp());
        return Ok(order);
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private string GetIp()
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        return string.IsNullOrEmpty(ip) || ip == "::1" ? "127.0.0.1" : ip;
    }
}