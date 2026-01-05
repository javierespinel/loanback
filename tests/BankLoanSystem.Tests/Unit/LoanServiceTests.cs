using BankLoanSystem.Application.DTOs;
using BankLoanSystem.Application.Services;
using BankLoanSystem.Domain.Entities;
using BankLoanSystem.Domain.Enums;
using BankLoanSystem.Domain.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace BankLoanSystem.Tests.Unit;

/// <summary>
/// Tests unitarios para LoanService
/// </summary>
public class LoanServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMemoryCache> _cacheMock;
    private readonly Mock<ILogger<LoanService>> _loggerMock;
    private readonly LoanService _loanService;

    public LoanServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _cacheMock = new Mock<IMemoryCache>();
        _loggerMock = new Mock<ILogger<LoanService>>();
        _loanService = new LoanService(_unitOfWorkMock.Object, _cacheMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task CreateLoanAsync_ValidRequest_ShouldCreateLoan()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Email = "test@test.com",
            FullName = "Test User",
            Role = UserRole.User
        };

        var request = new CreateLoanRequestDto
        {
            Amount = 10000,
            TermMonths = 12
        };

        _unitOfWorkMock.Setup(x => x.Users.GetByIdAsync(userId))
            .ReturnsAsync(user);
        
        _unitOfWorkMock.Setup(x => x.Loans.AddAsync(It.IsAny<Loan>()))
            .ReturnsAsync((Loan l) => l);

        _unitOfWorkMock.Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _loanService.CreateLoanAsync(userId, request);

        // Assert
        result.Should().NotBeNull();
        result.Amount.Should().Be(10000);
        result.TermMonths.Should().Be(12);
        result.Status.Should().Be("Pending");
        result.UserId.Should().Be(userId);

        _unitOfWorkMock.Verify(x => x.Loans.AddAsync(It.IsAny<Loan>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateLoanAsync_UserNotFound_ShouldThrowException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new CreateLoanRequestDto
        {
            Amount = 10000,
            TermMonths = 12
        };

        _unitOfWorkMock.Setup(x => x.Users.GetByIdAsync(userId))
            .ReturnsAsync((User?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _loanService.CreateLoanAsync(userId, request));
    }

    [Fact]
    public async Task ProcessLoanAsync_ApprovalValid_ShouldApproveLoan()
    {
        // Arrange
        var loanId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var adminId = Guid.NewGuid();

        var user = new User
        {
            Id = userId,
            Email = "user@test.com",
            FullName = "Test User"
        };

        var loan = new Loan
        {
            Id = loanId,
            UserId = userId,
            Amount = 10000,
            TermMonths = 12,
            Status = LoanStatus.Pending,
            RequestedAt = DateTime.UtcNow,
            User = user
        };

        var request = new ProcessLoanRequestDto
        {
            Approve = true
        };

        _unitOfWorkMock.Setup(x => x.Loans.GetByIdWithUserAsync(loanId))
            .ReturnsAsync(loan);

        _unitOfWorkMock.Setup(x => x.BeginTransactionAsync())
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(x => x.Loans.UpdateAsync(It.IsAny<Loan>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        _unitOfWorkMock.Setup(x => x.CommitTransactionAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _loanService.ProcessLoanAsync(loanId, adminId, request);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("Approved");
        result.ProcessedAt.Should().NotBeNull();

        _unitOfWorkMock.Verify(x => x.BeginTransactionAsync(), Times.Once);
        _unitOfWorkMock.Verify(x => x.CommitTransactionAsync(), Times.Once);
        _unitOfWorkMock.Verify(x => x.Loans.UpdateAsync(It.IsAny<Loan>()), Times.Once);
    }

    [Fact]
    public async Task ProcessLoanAsync_AlreadyProcessed_ShouldThrowException()
    {
        // Arrange
        var loanId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var adminId = Guid.NewGuid();

        var user = new User
        {
            Id = userId,
            Email = "user@test.com",
            FullName = "Test User"
        };

        var loan = new Loan
        {
            Id = loanId,
            UserId = userId,
            Amount = 10000,
            TermMonths = 12,
            Status = LoanStatus.Approved, // Ya procesado
            RequestedAt = DateTime.UtcNow,
            User = user
        };

        var request = new ProcessLoanRequestDto
        {
            Approve = false,
            RejectionReason = "Test reason"
        };

        _unitOfWorkMock.Setup(x => x.Loans.GetByIdWithUserAsync(loanId))
            .ReturnsAsync(loan);

        _unitOfWorkMock.Setup(x => x.BeginTransactionAsync())
            .Returns(Task.CompletedTask);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _loanService.ProcessLoanAsync(loanId, adminId, request));

        _unitOfWorkMock.Verify(x => x.RollbackTransactionAsync(), Times.Once);
    }

    [Fact]
    public async Task ProcessLoanAsync_Rejection_ShouldRejectLoan()
    {
        // Arrange
        var loanId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var adminId = Guid.NewGuid();

        var user = new User
        {
            Id = userId,
            Email = "user@test.com",
            FullName = "Test User"
        };

        var loan = new Loan
        {
            Id = loanId,
            UserId = userId,
            Amount = 10000,
            TermMonths = 12,
            Status = LoanStatus.Pending,
            RequestedAt = DateTime.UtcNow,
            User = user
        };

        var request = new ProcessLoanRequestDto
        {
            Approve = false,
            RejectionReason = "Insufficient credit score"
        };

        _unitOfWorkMock.Setup(x => x.Loans.GetByIdWithUserAsync(loanId))
            .ReturnsAsync(loan);

        _unitOfWorkMock.Setup(x => x.BeginTransactionAsync())
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(x => x.Loans.UpdateAsync(It.IsAny<Loan>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        _unitOfWorkMock.Setup(x => x.CommitTransactionAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _loanService.ProcessLoanAsync(loanId, adminId, request);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("Rejected");
        result.RejectionReason.Should().Be("Insufficient credit score");
        result.ProcessedAt.Should().NotBeNull();
    }
}
