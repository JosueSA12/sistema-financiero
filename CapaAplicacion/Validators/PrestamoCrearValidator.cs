using CapaAplicacion.DTOs;
using CapaDominio.Enums;
using FluentValidation;

namespace CapaAplicacion.Validators
{
    public class PrestamoCrearValidator : AbstractValidator<PrestamoCrearDTO>
    {
        public PrestamoCrearValidator()
        {
            RuleFor(x => x.PrestamoClienteId).GreaterThan(0).WithMessage("El cliente es obligatorio.");
            RuleFor(x => x.PrestamoTipoPrestamo).IsInEnum().WithMessage("El tipo de préstamo es obligatorio.");
            RuleFor(x => x.PrestamoMonto).InclusiveBetween(500m, 500000m).WithMessage("El monto debe estar entre 500 y 500000.");
            RuleFor(x => x.PrestamoPlazoMeses).GreaterThan(0).WithMessage("El plazo es obligatorio.");
            RuleFor(x => x.PrestamoTea).GreaterThan(0).LessThan(1).WithMessage("La TEA debe ser mayor a 0 y menor a 1.");
            RuleFor(x => x.PrestamoModalidadPago).Equal(ModalidadPago.Mensual).WithMessage("La modalidad de pago debe ser mensual.");
            RuleFor(x => x.PrestamoFechaDesembolso).NotEmpty().WithMessage("La fecha de desembolso es obligatoria.");
            RuleFor(x => x.PrestamoMoneda).IsInEnum().WithMessage("La moneda es obligatoria.");
        }
    }
}