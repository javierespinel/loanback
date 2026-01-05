using BankLoanSystem.Domain.Enums;

namespace BankLoanSystem.Application.DTOs;

public class LoanResponseDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public string UserFullName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int TermMonths { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }
    public DateTime RequestedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public decimal MonthlyPayment { get; set; }
    public decimal InterestRate { get; set; }
}
