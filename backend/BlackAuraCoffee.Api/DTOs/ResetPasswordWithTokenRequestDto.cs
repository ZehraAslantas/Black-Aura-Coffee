namespace BlackAuraCoffee.Api.DTOs;
    public record ResetPasswordWithTokenRequestDto(string Token, string NewPassword);
