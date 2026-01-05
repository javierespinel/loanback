using BankLoanSystem.Domain.Entities;
using BankLoanSystem.Domain.Enums;
using BankLoanSystem.Domain.Interfaces;
using BankLoanSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BankLoanSystem.Infrastructure.Repositories;

/// <summary>
/// Repositorio para préstamos
/// </summary>
public class LoanRepository : Repository<Loan>, ILoanRepository
{
    public LoanRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Loan>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.RequestedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Loan>> GetByStatusAsync(LoanStatus status)
    {
        return await _dbSet
            .Include(l => l.User)
            .Where(l => l.Status == status)
            .OrderByDescending(l => l.RequestedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Loan>> GetPendingLoansAsync()
    {
        return await GetByStatusAsync(LoanStatus.Pending);
    }

    public async Task<Loan?> GetByIdWithUserAsync(Guid id)
    {
        return await _dbSet
            .Include(l => l.User)
            .FirstOrDefaultAsync(l => l.Id == id);
    }
}
