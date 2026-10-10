using CapaAplicacion.DTOs;
using FluentValidation;

namespace CapaAplicacion.Validators
{
    public class PrestamoCrearValidator : AbstractValidator<PrestamoCrearDTO>
    {
        public PrestamoCrearValidator()
        {
            RuleFor(x => x.PrestamoClienteId).GreaterThan(0).WithMessage("El cliente es obligatorio.");
            RuleFor(x => x.PrestamoMonto).GreaterThan(0).WithMessage("El monto debe ser mayor a 0.");
            RuleFor(x => x.PrestamoPlazoMeses).GreaterThan(0).WithMessage("El plazo es obligatorio.");
            RuleFor(x => x.PrestamoTea).GreaterThan(0).LessThan(1).WithMessage("La TEA debe ser mayor a 0 y menor a 1.");
            RuleFor(x => x.PrestamoFechaDesembolso).NotEmpty().WithMessage("La fecha de desembolso es obligatoria.");
        }
    }
}