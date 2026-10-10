using CapaAplicacion.DTOs;
using CapaDominio.Entidades;

namespace CapaAplicacion.Mappers
{
    public class CronogramaMapper
    {
        public CronogramaDTO ToDto(Prestamo prestamo, IEnumerable<CuotaPrestamo> cuotas)
        {
            return new CronogramaDTO
            {
                CronogramaPrestamoId = prestamo.PrestamoId,
                CronogramaMonto = prestamo.PrestamoMonto,
                CronogramaPlazoMeses = prestamo.PrestamoPlazoMeses,
                CronogramaTea = prestamo.PrestamoTea,
                CronogramaCuotas = cuotas.Select(c => new CuotaDTO
                {
                    CuotaNumeroCuota = c.NumeroCuota,
                    CuotaFechaVencimiento = c.FechaVencimiento,
                    CuotaSaldoAnterior = c.SaldoAnterior,
                    CuotaInteres = c.Interes,
                    CuotaAmortizacion = c.Amortizacion,
                    CuotaCuota = c.Cuota,
                    CuotaSaldoPendiente = c.SaldoPendiente
                }).ToList()
            };
        }
    }
}