namespace BankLoanSystem.Application.DTOs;

/// <summary>
/// DTO para crear una nueva solicitud de préstamo
/// </summary>
public class CreateLoanRequestDto
{
    public decimal Amount { get; set; }
    public int TermMonths { get; set; }
}
