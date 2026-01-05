using BankLoanSystem.Domain.Entities;
using BankLoanSystem.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace BankLoanSystem.Tests.Unit;

public class LoanEntityTests
{
    [Theory]
    [InlineData(50000, 0.015)]
    [InlineData(20000, 0.020)]
    [InlineData(10000, 0.025)]
    public void CalculateMonthlyInterestRate_DifferentAmounts_ShouldReturnCorrectRate(decimal amount, decimal expectedRate)
    {
        // Arrange
        var loan = new Loan
        {
            Amount = amount,
            TermMonths = 12
        };

        // Act
        var rate = loan.CalculateMonthlyInterestRate();

        // Assert
        rate.Should().Be(expectedRate);
    }

    [Fact]
    public void CalculateMonthlyPayment_ValidLoan_ShouldCalculateCorrectly()
    {
        // Arrange
        var loan = new Loan
        {
            Amount = 10000,
            TermMonths = 12
        };

        // Act
        var payment = loan.CalculateMonthlyPayment();

        // Assert
        payment.Should().BeGreaterThan(0);
        payment.Should().BeLessThan(loan.Amount);
    }

    [Fact]
    public void LoanEntity_InitialStatus_ShouldBePending()
    {
        // Arrange & Act
        var loan = new Loan
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Amount = 10000,
            TermMonths = 12,
            Status = LoanStatus.Pending,
            RequestedAt = DateTime.UtcNow
        };

        loan.Status.Should().Be(LoanStatus.Pending);
        loan.ProcessedAt.Should().BeNull();
        loan.ProcessedBy.Should().BeNull();
    }
}
