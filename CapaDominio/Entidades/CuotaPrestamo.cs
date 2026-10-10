using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDominio.Entidades
{
    public class CuotaPrestamo
    {
        public int CuotaPrestamoId { get; set; }
        public int PrestamoId { get; set; }
        public Prestamo Prestamo { get; set; } = null!;
        public int NumeroCuota { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal Interes { get; set; }
        public decimal Amortizacion { get; set; }
        public decimal Cuota { get; set; }
        public decimal SaldoPendiente { get; set; }

    }
}
