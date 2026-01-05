using BankLoanSystem.Domain.Entities;

namespace BankLoanSystem.Domain.Interfaces;

/// <summary>
/// Repositorio específico para usuarios con operaciones adicionales
/// </summary>
public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
}
