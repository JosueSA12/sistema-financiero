using System;

namespace CapaAplicacion.DTOs
{
    public class ClienteDTO
    {
        public int ClienteId { get; set; }
        public string ClienteTipoDocumento { get; set; } = string.Empty;
        public string ClienteNumeroDocumento { get; set; } = string.Empty;
        public string ClienteNombres { get; set; } = string.Empty;
        public string ClienteApellidos { get; set; } = string.Empty;
        public DateTime ClienteFechaNacimiento { get; set; }
        public int ClienteEdad { get; set; }
        public string ClienteEstadoCivil { get; set; } = string.Empty;
        public string ClienteDireccion { get; set; } = string.Empty;
        public string ClienteTelefono { get; set; } = string.Empty;
        public string ClienteCorreo { get; set; } = string.Empty;
        public string ClienteCondicionLaboral { get; set; } = string.Empty;
        public decimal ClienteNivelIngresos { get; set; }
        public string? ClienteDatosConyuge { get; set; }
        public string? ClienteReferencias { get; set; }
        public string? ClienteObservaciones { get; set; }
        public bool ClienteEstaActivo { get; set; }
        public DateTime ClienteFechaRegistro { get; set; }
        public DateTime? ClienteFechaModificacion { get; set; }
        public string? UsuarioModificadorNombre { get; set; }
    }
}