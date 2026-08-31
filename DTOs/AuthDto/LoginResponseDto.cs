namespace Asset_Management_System_WebAPI.DTOs;

public class LoginResponseDto
{
    public string Token { get; set; }

    public int UserId { get; set; }

    public string Name { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; }
}