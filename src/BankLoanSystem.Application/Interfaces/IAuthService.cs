using BankLoanSystem.Application.DTOs;

namespace BankLoanSystem.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
    Task<bool> ValidateTokenAsync(string token);
}
