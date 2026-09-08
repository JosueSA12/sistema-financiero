using CapaDominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDominio.Entidades
{
    public class Usuario
    {
        public int UsuarioId { get; set; }
        public string UsuarioNombre { get; set; } = string.Empty;
        public string UsuarioEmail { get; set; } = string.Empty;
        public string UsuarioContrasena { get; set; } = string.Empty;
        public string UsuarioRol { get; set; } = "Analista";
        public bool UsuarioEstaActivo { get; set; } = true;
        public DateTime UsuarioFechaCreacion { get; set; }

        // Relaciones
        public virtual ICollection<Cliente> ClientesModificados { get; set; } = new List<Cliente>();
    }
}
