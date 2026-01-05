using BankLoanSystem.Domain.Entities;
using BankLoanSystem.Domain.Enums;

namespace BankLoanSystem.Domain.Interfaces;

public interface ILoanRepository : IRepository<Loan>
{
    Task<IEnumerable<Loan>> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<Loan>> GetByStatusAsync(LoanStatus status);
    Task<IEnumerable<Loan>> GetPendingLoansAsync();
    Task<Loan?> GetByIdWithUserAsync(Guid id);
}
