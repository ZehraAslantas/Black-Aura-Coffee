using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Exceptions;
using BlackAuraCoffee.Api.External;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using BlackAuraCoffee.Api.Services;
using BlackAuraCoffee.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace BlackAuraCoffee.Tests;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IPasswordHasher<User>> _passwordHasher = new();
    private readonly Mock<ITokenService> _tokenService = new();
    private readonly Mock<IPasswordResetTokenRepository> _resetTokenRepository = new();
    private readonly Mock<IEmailService> _emailService = new();

    private AuthService CreateService()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["PasswordReset:ExpiresMinutes"] = "30",
                ["PasswordReset:ResetUrl"] = "http://localhost:5173/reset-password"
            })
            .Build();

        return new AuthService(
            _userRepository.Object,
            _passwordHasher.Object,
            _tokenService.Object,
            _resetTokenRepository.Object,
            _emailService.Object,
            configuration,
            NullLogger<AuthService>.Instance);
    }

    private User SetupUser(bool isActive = true, PasswordVerificationResult passwordResult = PasswordVerificationResult.Success)
    {
        var user = new User { Id = 7, FirstName = "Test", Email = "test@example.com", Phone = "05551112233", PasswordHash = "hash", IsActive = isActive };

        _userRepository.Setup(r => r.GetByPhoneAsync("05551112233")).ReturnsAsync(user);
        _userRepository.Setup(r => r.GetByEmailAsync("test@example.com")).ReturnsAsync(user);
        _passwordHasher
            .Setup(h => h.VerifyHashedPassword(user, "hash", It.IsAny<string>()))
            .Returns(passwordResult);

        return user;
    }

    [Fact]
    public async Task LoginAsync_TelefonKayitliDegilse_UnauthorizedFirlatir()
    {
        _userRepository.Setup(r => r.GetByPhoneAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        var service = CreateService();

        await Assert.ThrowsAsync<UnauthorizedException>(() => service.LoginAsync(new LoginRequestDto("05000000000", "Sifre1!")));
    }

    [Fact]
    public async Task LoginAsync_SifreYanlissa_UnauthorizedFirlatirVeTokenUretilmez()
    {
        SetupUser(passwordResult: PasswordVerificationResult.Failed);
        var service = CreateService();

        await Assert.ThrowsAsync<UnauthorizedException>(() => service.LoginAsync(new LoginRequestDto("05551112233", "yanlis")));

        _tokenService.Verify(t => t.CreateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_HesapPasifse_UnauthorizedFirlatir()
    {
        SetupUser(isActive: false);
        var service = CreateService();

        var exception = await Assert.ThrowsAsync<UnauthorizedException>(() => service.LoginAsync(new LoginRequestDto("05551112233", "dogru")));

        Assert.Contains("pasif", exception.Message);
    }

    [Fact]
    public async Task LoginAsync_BilgilerDogruysa_TokenDoner()
    {
        var user = SetupUser();
        _tokenService.Setup(t => t.CreateToken(user)).Returns(("jwt-token", DateTime.UtcNow.AddDays(7)));
        var service = CreateService();

        var result = await service.LoginAsync(new LoginRequestDto(" 05551112233 ", "dogru"));

        Assert.Equal("jwt-token", result.Token);
    }

    [Fact]
    public async Task ForgotPasswordAsync_EpostaKayitliysa_TekBirEpostaGonderilir()
    {
        SetupUser();
        var service = CreateService();

        await service.ForgotPasswordAsync("test@example.com");

        _emailService.Verify(e => e.SendAsync("test@example.com", It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        _resetTokenRepository.Verify(r => r.AddAsync(It.Is<PasswordResetToken>(t => t.UserId == 7)), Times.Once);
    }

    [Fact]
    public async Task ForgotPasswordAsync_EpostaKayitliDegilse_EpostaGonderilmezVeHataVerilmez()
    {
        _userRepository.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        var service = CreateService();

        await service.ForgotPasswordAsync("yok@example.com");

        _emailService.Verify(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }
}