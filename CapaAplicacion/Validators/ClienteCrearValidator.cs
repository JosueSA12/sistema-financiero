using FluentValidation;
using CapaAplicacion.DTOs;
using System.Text.RegularExpressions;
using CapaDominio.Entidades;

namespace CapaAplicacion.Validators
{
    public class ClienteCrearValidator : AbstractValidator<ClienteCrearDTO>
    {
        // V3 - Reemplazar condicional por tabla: formato del número según el tipo de documento.
        // V3 - SonarQube S6444: las expresiones regulares ahora tienen un tiempo límite.
        private static readonly TimeSpan TiempoMaximoRegex = TimeSpan.FromMilliseconds(250);

        private static readonly Dictionary<string, Regex> FormatoPorTipoDocumento = new()
        {
            ["DNI"] = new Regex(@"^\d{8}$", RegexOptions.None, TiempoMaximoRegex),                  // 8 dígitos
            ["Pasaporte"] = new Regex("^[A-Za-z0-9]{9}$", RegexOptions.None, TiempoMaximoRegex),     // 9 alfanuméricos
            ["CarnetExtranjeria"] = new Regex("^[A-Za-z0-9]{12}$", RegexOptions.None, TiempoMaximoRegex) // 12 alfanuméricos
        };

        private static readonly Regex FormatoPorDefecto = new("^.{4,20}$", RegexOptions.None, TiempoMaximoRegex);

        public ClienteCrearValidator()
        {
            RuleFor(x => x.ClienteTipoDocumento)
                .NotEmpty().WithMessage("El tipo de documento es obligatorio")
                .Must(t => Cliente.TiposDocumentoValidos.Contains(t))
                .WithMessage("Tipo de documento no válido");

            RuleFor(x => x.ClienteNumeroDocumento)
                .NotEmpty().WithMessage("El número de documento es obligatorio")
                .Must((dto, numero) => EsNumeroDocumentoValido(dto.ClienteTipoDocumento, numero))
                .WithMessage("El número de documento no es válido para el tipo seleccionado");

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

        // V3 - Extraer método: antes eran 4 if dentro de una lambda del constructor
        private static bool EsNumeroDocumentoValido(string? tipoDocumento, string? numero)
        {
            if (string.IsNullOrWhiteSpace(tipoDocumento) || string.IsNullOrWhiteSpace(numero))
                return false;

            var formato = FormatoPorTipoDocumento.TryGetValue(tipoDocumento, out var regex)
                ? regex
                : FormatoPorDefecto;

            return formato.IsMatch(numero);
        }
    }
}
