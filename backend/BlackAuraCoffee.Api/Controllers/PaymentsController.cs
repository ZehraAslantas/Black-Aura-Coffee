using System.Security.Claims;
using BlackAuraCoffee.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BlackAuraCoffee.Api.Exceptions;

namespace BlackAuraCoffee.Api.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly string _frontendUrl;

    public PaymentsController(IPaymentService paymentService, IConfiguration configuration)
    {
        _paymentService = paymentService;
        _frontendUrl = configuration["Frontend:BaseUrl"]!;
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
        try
        {
            var order = await _paymentService.HandleCallbackAsync(token, GetIp());
            return Redirect($"{_frontendUrl}/payment/result?orderId={order.Id}");
        }
        catch (BadRequestException ex)
        {
            return Redirect($"{_frontendUrl}/payment/result?error={Uri.EscapeDataString(ex.Message)}");
        }
    }
    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private string GetIp()
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        return string.IsNullOrEmpty(ip) || ip == "::1" ? "127.0.0.1" : ip;
    }
}