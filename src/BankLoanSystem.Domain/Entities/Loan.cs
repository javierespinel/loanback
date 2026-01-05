using BankLoanSystem.Domain.Enums;

namespace BankLoanSystem.Domain.Entities;

/// <summary>
/// Entidad que representa una solicitud de préstamo
/// </summary>
public class Loan
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
    public int TermMonths { get; set; }
    public LoanStatus Status { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime RequestedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public Guid? ProcessedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
    public User? Processor { get; set; }
    
    /// <summary>
    /// Calcula la tasa de interés mensual basada en el monto y plazo
    /// </summary>
    public decimal CalculateMonthlyInterestRate()
    {
        // Lógica de negocio: mayor monto o mayor plazo = menor tasa
        if (Amount >= 50000) return 0.015m; // 1.5%
        if (Amount >= 20000) return 0.020m; // 2.0%
        return 0.025m; // 2.5%
    }
    
    /// <summary>
    /// Calcula la cuota mensual del préstamo
    /// </summary>
    public decimal CalculateMonthlyPayment()
    {
        var rate = CalculateMonthlyInterestRate();
        if (rate == 0) return Amount / TermMonths;
        
        var power = Math.Pow((double)(1 + rate), TermMonths);
        return Amount * rate * (decimal)power / (decimal)(power - 1);
    }
}
