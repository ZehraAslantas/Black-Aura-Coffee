using System.Security.Claims;
using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlackAuraCoffee.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidator<RegisterRequestDto> _registerValidator;
    private readonly IValidator<LoginRequestDto> _loginValidator;
    public AuthController(IAuthService authService, IValidator<RegisterRequestDto> validator, IValidator<LoginRequestDto> validator1)
    {
        _authService = authService;
        _registerValidator = validator;
        _loginValidator = validator1;
    }

    [HttpPost("register")]

    public async Task<ActionResult<UserDto>> Register([FromBody] RegisterRequestDto request)
    {
        var validation = await _registerValidator.ValidateAsync(request);
        if (!validation.IsValid) {
            return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
        }
        var user = await _authService.RegisterAsync(request);
        return StatusCode(StatusCodes.Status201Created, user);
    }

    [HttpPost("login")]

    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
    {
        var validation = await _loginValidator.ValidateAsync(request);
        if (!validation.IsValid) {
            return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
        }
        var response = await _authService.LoginAsync(request);
        return Ok(response);
    }

    [HttpGet("me")]
    [Authorize]

    public async Task<ActionResult<UserDto>> Me()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _authService.GetByIdAsync(userId);
        if (user == null)
        { 
            return NotFound();
        }
        return Ok(user);
    }
}
