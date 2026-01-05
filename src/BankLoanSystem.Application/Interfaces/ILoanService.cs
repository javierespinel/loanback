using BankLoanSystem.Application.DTOs;

namespace BankLoanSystem.Application.Interfaces;

public interface ILoanService
{
    Task<LoanResponseDto> CreateLoanAsync(Guid userId, CreateLoanRequestDto request);
    Task<LoanResponseDto> GetLoanByIdAsync(Guid loanId);
    Task<IEnumerable<LoanResponseDto>> GetUserLoansAsync(Guid userId);
    Task<IEnumerable<LoanResponseDto>> GetAllLoansAsync();
    Task<IEnumerable<LoanResponseDto>> GetPendingLoansAsync();
    Task<LoanResponseDto> ProcessLoanAsync(Guid loanId, Guid adminId, ProcessLoanRequestDto request);
}
