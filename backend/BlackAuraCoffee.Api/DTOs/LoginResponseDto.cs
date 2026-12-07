namespace BlackAuraCoffee.Api.DTOs;

public record LoginResponseDto(string Token, DateTime ExpiresAt, UserDto User, bool MustChangePassword);

