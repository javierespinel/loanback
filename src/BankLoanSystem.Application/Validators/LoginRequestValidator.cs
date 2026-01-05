using BankLoanSystem.Application.DTOs;
using FluentValidation;

namespace BankLoanSystem.Application.Validators;

/// <summary>
/// Validador para solicitudes de login
/// </summary>
public class LoginRequestValidator : AbstractValidator<LoginRequestDto>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es requerido")
            .EmailAddress().WithMessage("El email debe ser válido");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida")
            .MinimumLength(3).WithMessage("La contraseña debe tener al menos 3 caracteres");
    }
}
