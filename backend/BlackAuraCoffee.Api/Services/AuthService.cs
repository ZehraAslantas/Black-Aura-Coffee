using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Exceptions;
using BlackAuraCoffee.Api.Repositories.Interfaces;
using BlackAuraCoffee.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;


namespace BlackAuraCoffee.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly ITokenService _tokenService;

        public AuthService(IUserRepository userRepository, IPasswordHasher<User> passwordHasher, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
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
                throw new UnauthorizedException("Telefon veya şifre hatalı.");
            }
            
            var result = _passwordHasher.VerifyHashedPassword(user,user.PasswordHash, request.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedException("Telefon veya şifre hatalı.");
            }
            if (user.IsActive == false)
            {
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
                throw new BadRequestException("Mevcut şifre hatalı.");
            }
            user.PasswordHash = _passwordHasher.HashPassword(user, newPassword);
            user.MustChangePassword = false;
            await _userRepository.SaveChangesAsync();      
        }
    }
}

