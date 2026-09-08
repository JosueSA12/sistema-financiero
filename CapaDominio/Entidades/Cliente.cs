using CapaDominio.Entidades;
using System;
using System.Collections.Generic;

namespace CapaDominio.Entidades
{
    public class Cliente
    {
        public int ClienteId { get; set; }
        public string ClienteTipoDocumento { get; set; } = string.Empty;
        public string ClienteNumeroDocumento { get; set; } = string.Empty;
        public string ClienteNombres { get; set; } = string.Empty;
        public string ClienteApellidos { get; set; } = string.Empty;
        public DateTime ClienteFechaNacimiento { get; set; }
        public string ClienteEstadoCivil { get; set; } = string.Empty;
        public string ClienteDireccion { get; set; } = string.Empty;
        public string ClienteTelefono { get; set; } = string.Empty;
        public string ClienteCorreo { get; set; } = string.Empty;
        public string ClienteCondicionLaboral { get; set; } = string.Empty;
        public decimal ClienteNivelIngresos { get; set; }
        public string? ClienteDatosConyuge { get; set; }
        public string? ClienteReferencias { get; set; }
        public string? ClienteObservaciones { get; set; }
        public bool ClienteEstaActivo { get; set; } = true;
        public DateTime ClienteFechaRegistro { get; set; }
        public DateTime? ClienteFechaModificacion { get; set; }
        public int? ClienteUsuarioModificacion { get; set; }

        // Relaciones
        public virtual Usuario? UsuarioModificador { get; set; }
        public virtual ICollection<Prestamo> Prestamos { get; set; } = [];
    }
}