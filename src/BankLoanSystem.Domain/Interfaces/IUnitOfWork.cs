namespace BankLoanSystem.Domain.Interfaces;

/// <summary>
/// Unit of Work para manejar transacciones
/// </summary>
public interface IUnitOfWork : IDisposable
{
    ILoanRepository Loans { get; }
    IUserRepository Users { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
