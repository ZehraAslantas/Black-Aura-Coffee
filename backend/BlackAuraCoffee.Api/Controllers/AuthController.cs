using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace BlackAuraCoffee.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidator<RegisterRequestDto> _validator;

    public AuthController(IAuthService authService, IValidator<RegisterRequestDto> validator)
    {
        _authService = authService;
        _validator = validator;

    }

    [HttpPost("register")]

    public async Task<ActionResult<UserDto>> Register([FromBody] RegisterRequestDto request)
    {
        var validation = await _validator.ValidateAsync(request);
        if (!validation.IsValid) {
            return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
        }
        var user = await _authService.RegisterAsync(request);
        return StatusCode(StatusCodes.Status201Created, user);
    }
}
