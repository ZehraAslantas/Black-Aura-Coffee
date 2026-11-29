namespace BlackAuraCoffee.Api.DTOs;

public record UserDto(int Id, string FirstName, string LastName, string Email, string Phone, string Role);