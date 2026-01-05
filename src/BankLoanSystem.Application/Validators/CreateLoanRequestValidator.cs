using BankLoanSystem.Application.DTOs;
using FluentValidation;

namespace BankLoanSystem.Application.Validators;

/// <summary>
/// Validador para creación de préstamos
/// </summary>
public class CreateLoanRequestValidator : AbstractValidator<CreateLoanRequestDto>
{
    public CreateLoanRequestValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("El monto debe ser mayor a 0")
            .LessThanOrEqualTo(1000000).WithMessage("El monto no puede exceder 1,000,000");

        RuleFor(x => x.TermMonths)
            .GreaterThan(0).WithMessage("El plazo debe ser mayor a 0 meses")
            .LessThanOrEqualTo(360).WithMessage("El plazo no puede exceder 360 meses (30 años)");
    }
}
