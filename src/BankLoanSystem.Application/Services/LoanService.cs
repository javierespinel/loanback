using BankLoanSystem.Application.DTOs;
using BankLoanSystem.Application.Interfaces;
using BankLoanSystem.Domain.Entities;
using BankLoanSystem.Domain.Enums;
using BankLoanSystem.Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace BankLoanSystem.Application.Services;

public class LoanService : ILoanService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMemoryCache _cache;
    private readonly ILogger<LoanService> _logger;
    private const string CACHE_KEY_PREFIX = "loan_";
    private const int CACHE_DURATION_MINUTES = 5;

    public LoanService(IUnitOfWork unitOfWork, IMemoryCache cache, ILogger<LoanService> logger)
    {
        _unitOfWork = unitOfWork;
        _cache = cache;
        _logger = logger;
    }

    public async Task<LoanResponseDto> CreateLoanAsync(Guid userId, CreateLoanRequestDto request)
    {
        _logger.LogInformation("Creating loan for user {UserId}, Amount: {Amount}", userId, request.Amount);

        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
        {
            throw new ArgumentException("Usuario no encontrado");
        }

        var loan = new Loan
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Amount = request.Amount,
            TermMonths = request.TermMonths,
            Status = LoanStatus.Pending,
            RequestedAt = DateTime.UtcNow
        };

        await _unitOfWork.Loans.AddAsync(loan);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Loan created successfully: {LoanId}", loan.Id);

        // Invalidar caché del usuario
        InvalidateUserLoansCache(userId);

        return MapToDto(loan, user);
    }

    public async Task<LoanResponseDto> GetLoanByIdAsync(Guid loanId)
    {
        var cacheKey = $"{CACHE_KEY_PREFIX}{loanId}";
        
        if (_cache.TryGetValue<LoanResponseDto>(cacheKey, out var cachedLoan))
        {
            _logger.LogDebug("Returning cached loan: {LoanId}", loanId);
            return cachedLoan!;
        }

        var loan = await _unitOfWork.Loans.GetByIdWithUserAsync(loanId);
        if (loan == null)
        {
            throw new ArgumentException("Préstamo no encontrado");
        }

        var dto = MapToDto(loan, loan.User);
        
        // Guardar en caché
        _cache.Set(cacheKey, dto, TimeSpan.FromMinutes(CACHE_DURATION_MINUTES));
        
        return dto;
    }

    public async Task<IEnumerable<LoanResponseDto>> GetUserLoansAsync(Guid userId)
    {
        var cacheKey = $"user_loans_{userId}";
        
        if (_cache.TryGetValue<IEnumerable<LoanResponseDto>>(cacheKey, out var cachedLoans))
        {
            _logger.LogDebug("Returning cached loans for user: {UserId}", userId);
            return cachedLoans!;
        }

        var loans = await _unitOfWork.Loans.GetByUserIdAsync(userId);
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        
        if (user == null)
        {
            throw new ArgumentException("Usuario no encontrado");
        }

        var dtos = loans.Select(l => MapToDto(l, user)).ToList();
        
        // Guardar en caché
        _cache.Set(cacheKey, dtos, TimeSpan.FromMinutes(CACHE_DURATION_MINUTES));
        
        return dtos;
    }

    public async Task<IEnumerable<LoanResponseDto>> GetAllLoansAsync()
    {
        var loans = await _unitOfWork.Loans.GetAllAsync();
        var users = await _unitOfWork.Users.GetAllAsync();
        var userDict = users.ToDictionary(u => u.Id);

        return loans.Select(l => MapToDto(l, userDict[l.UserId])).ToList();
    }

    public async Task<IEnumerable<LoanResponseDto>> GetPendingLoansAsync()
    {
        var loans = await _unitOfWork.Loans.GetPendingLoansAsync();
        var userIds = loans.Select(l => l.UserId).Distinct();
        var users = await _unitOfWork.Users.GetAllAsync();
        var userDict = users.ToDictionary(u => u.Id);

        return loans.Select(l => MapToDto(l, userDict[l.UserId])).ToList();
    }

    public async Task<LoanResponseDto> ProcessLoanAsync(Guid loanId, Guid adminId, ProcessLoanRequestDto request)
    {
        _logger.LogInformation("Processing loan {LoanId} by admin {AdminId}, Approve: {Approve}", 
            loanId, adminId, request.Approve);

        try
        {
            // Iniciar transacción
            await _unitOfWork.BeginTransactionAsync();

            var loan = await _unitOfWork.Loans.GetByIdWithUserAsync(loanId);
            if (loan == null)
            {
                throw new ArgumentException("Préstamo no encontrado");
            }

            if (loan.Status != LoanStatus.Pending)
            {
                throw new InvalidOperationException("Solo se pueden procesar préstamos pendientes");
            }

            // Actualizar el préstamo
            loan.Status = request.Approve ? LoanStatus.Approved : LoanStatus.Rejected;
            loan.ProcessedAt = DateTime.UtcNow;
            loan.ProcessedBy = adminId;
            loan.UpdatedAt = DateTime.UtcNow;
            
            if (!request.Approve && !string.IsNullOrEmpty(request.RejectionReason))
            {
                loan.RejectionReason = request.RejectionReason;
            }

            await _unitOfWork.Loans.UpdateAsync(loan);
            await _unitOfWork.SaveChangesAsync();
            
            // Commit de la transacción
            await _unitOfWork.CommitTransactionAsync();

            _logger.LogInformation("Loan {LoanId} processed successfully", loanId);

            // Invalidar cachés
            InvalidateLoanCache(loanId);
            InvalidateUserLoansCache(loan.UserId);

            return MapToDto(loan, loan.User);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing loan {LoanId}", loanId);
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    private LoanResponseDto MapToDto(Loan loan, User user)
    {
        return new LoanResponseDto
        {
            Id = loan.Id,
            UserId = loan.UserId,
            UserEmail = user.Email,
            UserFullName = user.FullName,
            Amount = loan.Amount,
            TermMonths = loan.TermMonths,
            Status = loan.Status.ToString(),
            RejectionReason = loan.RejectionReason,
            RequestedAt = loan.RequestedAt,
            ProcessedAt = loan.ProcessedAt,
            MonthlyPayment = loan.CalculateMonthlyPayment(),
            InterestRate = loan.CalculateMonthlyInterestRate()
        };
    }

    private void InvalidateLoanCache(Guid loanId)
    {
        _cache.Remove($"{CACHE_KEY_PREFIX}{loanId}");
    }

    private void InvalidateUserLoansCache(Guid userId)
    {
        _cache.Remove($"user_loans_{userId}");
    }
}
