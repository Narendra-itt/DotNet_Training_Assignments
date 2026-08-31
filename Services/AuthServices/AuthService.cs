using Microsoft.AspNetCore.Identity;
using Asset_Management_System_WebAPI.Constants;
using Asset_Management_System_WebAPI.DTOs;
using Asset_Management_System_WebAPI.Enums;
using Asset_Management_System_WebAPI.Models;
using Asset_Management_System_WebAPI.Interfaces;
using Asset_Management_System_WebAPI.UnitOfWork;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Asset_Management_System_WebAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AuthService> _logger;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthService(
            IUnitOfWork unitOfWork,
            ILogger<AuthService> logger,
            IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _configuration = configuration;

            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task<bool> SignupAsync(SignupDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new ArgumentException(
                    MessageConstants.NameRequired);
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                throw new ArgumentException(
                    MessageConstants.EmailRequired);
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                throw new ArgumentException(
                    MessageConstants.PasswordRequired);
            }

            var email = dto.Email.Trim().ToLower();

            var existingUser = await _unitOfWork.Users
                .GetByEmailAsync(email);

            if (existingUser != null)
            {
                throw new InvalidOperationException(
                    MessageConstants.EmailAlreadyExists);
            }

            var user = new User
            {
                Name = dto.Name.Trim(),
                Email = email,
                Role = UserRole.Employee
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(
                    user,
                    dto.Password);

            await _unitOfWork.Users.AddAsync(user);

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "New Employee account created for {Email}",
                user.Email);

            return true;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            string email = dto.Email.Trim().ToLower();

            var user = await _unitOfWork.Users
                .GetByEmailAsync(email);

            if (user == null)
            {
                _logger.LogWarning(
                    "Login failed. User with email {Email} was not found.",
                    email);

                throw new UnauthorizedAccessException(
                    MessageConstants.InvalidEmailOrPassword);
            }

            var passwordResult =
                _passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    dto.Password);

            if (passwordResult == PasswordVerificationResult.Failed)
            {
                _logger.LogWarning(
                    "Login failed for UserId {UserId}. Invalid password.",
                    user.Id);

                throw new UnauthorizedAccessException(
                    MessageConstants.InvalidEmailOrPassword);
            }

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Id.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    user.Name),

                new Claim(
                    ClaimTypes.Email,
                    user.Email),

                new Claim(
                    ClaimTypes.Role,
                    user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var expiryMinutes =
                int.Parse(
                    _configuration["Jwt:ExpiryMinutes"] ?? "60");

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials);

            var tokenString =
                new JwtSecurityTokenHandler()
                    .WriteToken(token);

            _logger.LogInformation(
                "UserId {UserId} logged in successfully.",
                user.Id);

            return new LoginResponseDto
            {
                Token = tokenString,
                UserId = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role.ToString()
            };
        }
    }
}
