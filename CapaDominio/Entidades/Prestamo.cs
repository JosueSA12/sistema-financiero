using CapaDominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDominio.Entidades
{
    public class Prestamo
    {
        public int PrestamoId { get; set; }
        public int PrestamoClienteId { get; set; }
        public decimal PrestamoMonto { get; set; }
        public decimal PrestamoTasaInteres { get; set; }
        public int PrestamoPlazoMeses { get; set; }
        public DateTime PrestamoFechaInicio { get; set; }
        public DateTime PrestamoFechaFin { get; set; }
        public string PrestamoEstado { get; set; } = "Activo";
        public decimal PrestamoSaldoPendiente { get; set; }
        public DateTime PrestamoFechaCreacion { get; set; }

        // Relación
        public virtual Cliente Cliente { get; set; } = null!;
    }
}
