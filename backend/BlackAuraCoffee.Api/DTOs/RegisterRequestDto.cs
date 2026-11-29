namespace BlackAuraCoffee.Api.DTOs;

public record RegisterRequestDto(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string Password);