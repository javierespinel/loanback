namespace BankLoanSystem.Application.DTOs;

public class ProcessLoanRequestDto
{
    public bool Approve { get; set; }
    public string? RejectionReason { get; set; }
}
