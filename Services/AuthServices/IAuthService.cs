using Asset_Management_System_WebAPI.DTOs;
namespace Asset_Management_System_WebAPI.Interfaces;
public interface IAuthService
{
    Task<bool> SignupAsync(SignupDto dto);
    Task<LoginResponseDto> LoginAsync(LoginDto dto);
}