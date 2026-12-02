using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace CapaAplicacion.DTOs
{
    public class ClienteCrearDto
        {
            [Required(ErrorMessage = "El tipo de documento es obligatorio")]
            public string ClienteTipoDocumento { get; set; } = string.Empty;

            [Required(ErrorMessage = "El número de documento es obligatorio")]
            [StringLength(20, ErrorMessage = "El número de documento no puede exceder los 20 caracteres")]
            public string ClienteNumeroDocumento { get; set; } = string.Empty;

            [Required(ErrorMessage = "Los nombres son obligatorios")]
            [StringLength(100, ErrorMessage = "Los nombres no pueden exceder los 100 caracteres")]
            public string ClienteNombres { get; set; } = string.Empty;

            [Required(ErrorMessage = "Los apellidos son obligatorios")]
            [StringLength(100, ErrorMessage = "Los apellidos no pueden exceder los 100 caracteres")]
            public string ClienteApellidos { get; set; } = string.Empty;

            [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
            public DateTime ClienteFechaNacimiento { get; set; }

            [Required(ErrorMessage = "El estado civil es obligatorio")]
            public string ClienteEstadoCivil { get; set; } = string.Empty;

            [Required(ErrorMessage = "La dirección es obligatoria")]
            [StringLength(255, ErrorMessage = "La dirección no puede exceder los 255 caracteres")]
            public string ClienteDireccion { get; set; } = string.Empty;

            [Required(ErrorMessage = "El teléfono es obligatorio")]
            [StringLength(15, ErrorMessage = "El teléfono no puede exceder los 15 caracteres")]
            public string ClienteTelefono { get; set; } = string.Empty;

            [Required(ErrorMessage = "El correo electrónico es obligatorio")]
            [EmailAddress(ErrorMessage = "El correo electrónico no es válido")]
            [StringLength(100, ErrorMessage = "El correo no puede exceder los 100 caracteres")]
            public string ClienteCorreo { get; set; } = string.Empty;

            [Required(ErrorMessage = "La condición laboral es obligatoria")]
            public string ClienteCondicionLaboral { get; set; } = string.Empty;

            [Required(ErrorMessage = "El nivel de ingresos es obligatorio")]
            [Range(0.01, double.MaxValue, ErrorMessage = "El nivel de ingresos debe ser mayor a 0")]
            public decimal ClienteNivelIngresos { get; set; }

            public string? ClienteDatosConyuge { get; set; }
            public string? ClienteReferencias { get; set; }
            public string? ClienteObservaciones { get; set; }
        }
    }

