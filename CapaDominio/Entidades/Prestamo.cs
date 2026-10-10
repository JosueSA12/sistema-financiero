using CapaDominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDominio.Enums;

namespace CapaDominio.Entidades
{
    public class Prestamo
    {
        public int PrestamoId { get; set; }
        public int PrestamoClienteId { get; set; }
        public Cliente PrestamoCliente { get; set; } = null!;
        public TipoPrestamo PrestamoTipo { get; set; }
        public decimal PrestamoMonto { get; set; }
        public int PrestamoPlazoMeses { get; set; }
        public decimal PrestamoTea { get; set; } // Ej: 0.20 para 20%
        public ModalidadPago PrestamoModalidadPago { get; set; }
        public DateTime PrestamoFechaDesembolso { get; set; }
        public Moneda PrestamoMoneda { get; set; }
        public decimal PrestamoSaldoPendiente { get; set; }
        public string? PrestamoGarantia { get; set; }
        public string? PrestamoObservaciones { get; set; }
        public string? PrestamoDestinoCredito { get; set; }
        public EstadoPrestamo PrestamoEstado { get; set; }
        public DateTime PrestamoFechaRegistro { get; set; }
        public ICollection<CuotaPrestamo> Cuotas { get; set; } = new List<CuotaPrestamo>();
    }
}
