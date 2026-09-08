using FluentValidation;
using CapaAplicacion.DTOs;

namespace CapaAplicacion.Validators
{
    public class ClienteCreateValidator : AbstractValidator<ClienteCrearDTO>
    {
        public ClienteCreateValidator()
        {
            RuleFor(x => x.ClienteTipoDocumento)
                .NotEmpty().WithMessage("El tipo de documento es obligatorio")
                .Must(t => new[] { "DNI", "Pasaporte", "CarnetExtranjeria" }.Contains(t))
                .WithMessage("Tipo de documento no válido");

            RuleFor(x => x.ClienteNumeroDocumento)
                .NotEmpty().WithMessage("El número de documento es obligatorio")
                .Length(4, 20).WithMessage("El número de documento debe tener entre 4 y 20 caracteres");

            RuleFor(x => x.ClienteNombres)
                .NotEmpty().WithMessage("Los nombres son obligatorios")
                .MaximumLength(100).WithMessage("Los nombres no pueden exceder los 100 caracteres");

            RuleFor(x => x.ClienteApellidos)
                .NotEmpty().WithMessage("Los apellidos son obligatorios")
                .MaximumLength(100).WithMessage("Los apellidos no pueden exceder los 100 caracteres");

            RuleFor(x => x.ClienteFechaNacimiento)
                .NotEmpty().WithMessage("La fecha de nacimiento es obligatoria")
                .Must(f => f <= DateTime.Now.AddYears(-18))
                .WithMessage("El cliente debe ser mayor de 18 años");

            RuleFor(x => x.ClienteEstadoCivil)
                .NotEmpty().WithMessage("El estado civil es obligatorio");

            RuleFor(x => x.ClienteDireccion)
                .NotEmpty().WithMessage("La dirección es obligatoria")
                .MaximumLength(255).WithMessage("La dirección no puede exceder los 255 caracteres");

            RuleFor(x => x.ClienteTelefono)
                .NotEmpty().WithMessage("El teléfono es obligatorio")
                .MaximumLength(15).WithMessage("El teléfono no puede exceder los 15 caracteres");

            RuleFor(x => x.ClienteCorreo)
                .NotEmpty().WithMessage("El correo es obligatorio")
                .EmailAddress().WithMessage("El correo no es válido")
                .MaximumLength(100).WithMessage("El correo no puede exceder los 100 caracteres");

            RuleFor(x => x.ClienteCondicionLaboral)
                .NotEmpty().WithMessage("La condición laboral es obligatoria");

            RuleFor(x => x.ClienteNivelIngresos)
                .GreaterThan(0).WithMessage("El nivel de ingresos debe ser mayor a 0");
        }
    }
}