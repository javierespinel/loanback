namespace BankLoanSystem.Domain.Enums;

/// <summary>
/// Estados posibles de una solicitud de préstamo
/// </summary>
public enum LoanStatus
{
    /// <summary>
    /// Préstamo pendiente de revisión
    /// </summary>
    Pending = 0,
    
    /// <summary>
    /// Préstamo aprobado
    /// </summary>
    Approved = 1,
    
    /// <summary>
    /// Préstamo rechazado
    /// </summary>
    Rejected = 2
}
