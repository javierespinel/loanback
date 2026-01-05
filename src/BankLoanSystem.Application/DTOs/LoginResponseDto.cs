namespace BankLoanSystem.Application.DTOs;

/// <summary>
/// DTO para respuesta de login con token JWT
/// </summary>
public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public Guid UserId { get; set; }
}
