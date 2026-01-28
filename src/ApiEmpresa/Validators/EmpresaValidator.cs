using ApiEmpresa.DTOs;
using FluentValidation;

namespace ApiEmpresa.Validators;

public class EmpresaValidator : AbstractValidator<EmpresaDto>
{
    public EmpresaValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres");

        RuleFor(x => x.Ruc)
            .NotEmpty().WithMessage("El RUC es requerido")
            .Length(11).WithMessage("El RUC debe tener 11 dígitos")
            .Matches(@"^\d+$").WithMessage("El RUC solo debe contener números");

        RuleFor(x => x.Direccion)
            .NotEmpty().WithMessage("La dirección es requerida")
            .MaximumLength(200).WithMessage("La dirección no puede exceder 200 caracteres");
    }
}
