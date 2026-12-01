using System.Security.Claims;
using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlackAuraCoffee.Api.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;
    private readonly IValidator<AddCartItemRequestDto> _addItemValidator;

    public CartController(ICartService cartService, IValidator<AddCartItemRequestDto> addItemValidator)
    {
        _cartService = cartService;
        _addItemValidator = addItemValidator;
    }

    [HttpGet]
    public async Task<ActionResult<CartDto>> GetCart()
    {
        var cart = await _cartService.GetCartAsync(GetUserId());
        return Ok(cart);
    }

    [HttpPost("items")]
    public async Task<ActionResult<CartDto>> AddItem([FromBody] AddCartItemRequestDto request)
    {
        var validation = await _addItemValidator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
        }

        var cart = await _cartService.AddItemAsync(GetUserId(), request);
        return Ok(cart);
    }

    [HttpPut("items/{id}")]
    public async Task<ActionResult<CartDto>> UpdateQuantity(int id, [FromBody] UpdateCartItemRequestDto request)
    {
        var cart = await _cartService.UpdateQuantityAsync(GetUserId(), id, request.Quantity);
        return Ok(cart);
    }

    [HttpDelete("items/{id}")]
    public async Task<ActionResult<CartDto>> RemoveItem(int id)
    {
        var cart = await _cartService.RemoveItemAsync(GetUserId(), id);
        return Ok(cart);
    }

    [HttpDelete]
    public async Task<IActionResult> Clear()
    {
        await _cartService.ClearAsync(GetUserId());
        return NoContent();
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}