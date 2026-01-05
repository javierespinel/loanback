using BankLoanSystem.Domain.Entities;

namespace BankLoanSystem.Domain.Interfaces;

/// <summary>
/// Repositorio genérico base para todas las entidades
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(Guid id);
}
