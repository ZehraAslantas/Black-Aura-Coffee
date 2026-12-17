using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Exceptions;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using BlackAuraCoffee.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;
using BlackAuraCoffee.Api.External;


namespace BlackAuraCoffee.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly IPasswordResetTokenRepository _passwordResetTokenRepository;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IUserRepository userRepository, IPasswordHasher<User> passwordHasher, ITokenService tokenService, IPasswordResetTokenRepository passwordResetTokenRepository, IEmailService emailService, IConfiguration configuration, ILogger<AuthService> logger)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _passwordResetTokenRepository = passwordResetTokenRepository;
            _emailService = emailService;
            _configuration = configuration;
            _logger = logger;
        }

        private static UserDto ToDto(User user)
        {
            return new UserDto(user.Id, user.FirstName, user.LastName, user.Email, user.Phone, user.Role.ToString());
        }

        public async Task<UserDto> RegisterAsync(RegisterRequestDto request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            if (await _userRepository.ExistByEmailAsync(email))
            {
                throw new ConflictException("Bu e-posta zaten kayıtlı");
            }

            if (await _userRepository.ExistByPhoneAsync(request.Phone))
            {
                throw new ConflictException("Bu telefon numarası zaten kayıtlı");
            }

            var user = new User
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = email,
                Phone = request.Phone.Trim(),
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            await _userRepository.AddAsync(user);

            return ToDto(user);
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
        {
            var phone = request.Phone.Trim();
            var user = await _userRepository.GetByPhoneAsync(phone);
            if (user == null)
            {
                _logger.LogWarning("Kayıtlı olmayan telefon numarasıyla giriş denemesi");
                throw new UnauthorizedException("Telefon veya şifre hatalı.");
            }

            var result = _passwordHasher.VerifyHashedPassword(user,user.PasswordHash, request.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                _logger.LogWarning("Kullanıcı {UserId} için hatalı şifreyle giriş denemesi", user.Id);
                throw new UnauthorizedException("Telefon veya şifre hatalı.");
            }
            if (user.IsActive == false)
            {
                _logger.LogWarning("Pasif hesapla giriş denemesi. Kullanıcı: {UserId}", user.Id);
                throw new UnauthorizedException("Hesabınız pasif durumda. Yöneticinizle görüşün.");
            }
            var (token, expiresAt) = _tokenService.CreateToken(user);

            var userDto = ToDto(user);

            return new LoginResponseDto(token, expiresAt, userDto, user.MustChangePassword);
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return null;
            }
            return ToDto(user);
        }

        public async Task ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if(user == null)
            {
                throw new NotFoundException("Kullanıcı bulunamadı.");
            }
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, currentPassword);
            if (result == PasswordVerificationResult.Failed)
            {
                _logger.LogWarning("Kullanıcı {UserId} şifre değiştirirken mevcut şifreyi hatalı girdi", userId);
                throw new BadRequestException("Mevcut şifre hatalı.");
            }
            user.PasswordHash = _passwordHasher.HashPassword(user, newPassword);
            user.MustChangePassword = false;
            await _userRepository.SaveChangesAsync();
            _logger.LogInformation("Kullanıcı {UserId} şifresini değiştirdi", userId);
        }
        private static string HashToken(string token)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        }

        public async Task ForgotPasswordAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email.Trim().ToLowerInvariant());
            if (user == null || !user.IsActive)
            {
                return;
            }

            var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            var settings = _configuration.GetSection("PasswordReset");
            var expiresMinutes = int.Parse(settings["ExpiresMinutes"]!);

            await _passwordResetTokenRepository.AddAsync(new PasswordResetToken
            {
                UserId = user.Id,
                TokenHash = HashToken(token),
                ExpiresAt = DateTime.UtcNow.AddMinutes(expiresMinutes)
            });

            var link = $"{settings["ResetUrl"]}?token={token}";
            var body = $"<p>Merhaba {user.FirstName},</p>" +
                       $"<p>Şifreni sıfırlamak için <a href=\"{link}\">buraya tıkla</a>. Bağlantı {expiresMinutes} dakika geçerlidir.</p>" +
                       "<p>Bu isteği sen yapmadıysan bu e-postayı dikkate alma.</p>";

            await _emailService.SendAsync(user.Email, "Black Aura Coffee - Şifre sıfırlama", body);
            _logger.LogInformation("Kullanıcı {UserId} için şifre sıfırlama e-postası gönderildi", user.Id);
        }

        public async Task ResetPasswordAsync(string token, string newPassword)
        {
            var resetToken = await _passwordResetTokenRepository.GetByTokenHashAsync(HashToken(token));
            if (resetToken == null || resetToken.UsedAt != null || resetToken.ExpiresAt < DateTime.UtcNow)
            {
                _logger.LogWarning("Geçersiz veya süresi dolmuş şifre sıfırlama bağlantısı kullanıldı");
                throw new BadRequestException("Sıfırlama bağlantısı geçersiz veya süresi dolmuş.");
            }

            var user = resetToken.User;
            user.PasswordHash = _passwordHasher.HashPassword(user, newPassword);
            user.MustChangePassword = false;
            resetToken.UsedAt = DateTime.UtcNow;

            await _passwordResetTokenRepository.SaveChangesAsync();
            _logger.LogInformation("Kullanıcı {UserId} şifresini sıfırlama bağlantısıyla yeniledi", user.Id);
        }
    }
}

