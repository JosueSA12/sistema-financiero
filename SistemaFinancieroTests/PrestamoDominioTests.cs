using CapaDominio.Entidades;
using CapaDominio.Enums;
using System;
using System.Linq;
using Xunit;

namespace SistemaFinancieroTests;

// V3: pruebas de las fórmulas que se movieron de CronogramaService a la entidad Prestamo.
// Usan el mismo ejemplo que GenerarCronogramaTests (10 000, TEA 20 %, 5 meses).
public class PrestamoDominioTests
{
    [Fact]
    public void CalcularTEM_ConvierteLaTeaAnualEnTasaMensual()
    {
        var prestamo = CrearPrestamo();

        var tem = prestamo.CalcularTEM();

        Assert.Equal(0.015309m, Math.Round(tem, 6));
    }

    [Fact]
    public void CalcularCuotaFija_AplicaElMetodoFrances()
    {
        var prestamo = CrearPrestamo();

        var cuota = prestamo.CalcularCuotaFija(prestamo.CalcularTEM());

        Assert.Equal(2092.79m, cuota);
    }

    [Fact]
    public void GenerarCuotas_AmortizaTodoElMontoYTerminaEnSaldoCero()
    {
        var prestamo = CrearPrestamo();

        var cuotas = prestamo.GenerarCuotas();

        Assert.Equal(5, cuotas.Count);
        Assert.Equal(10000m, cuotas.Sum(c => c.Amortizacion));
        Assert.Equal(0m, cuotas.Last().SaldoPendiente);
        Assert.True(prestamo.EsCronogramaConsistente(cuotas));
    }

    [Fact]
    public void ValidarDatosParaCronograma_RechazaTeaFueraDeRango()
    {
        var prestamo = CrearPrestamo();
        prestamo.PrestamoTea = 1.5m;

        var (ok, mensaje) = prestamo.ValidarDatosParaCronograma();

        Assert.False(ok);
        Assert.Equal("RN-09: La TEA es inválida", mensaje);
    }

    private static Prestamo CrearPrestamo() => new()
    {
        PrestamoId = 1,
        PrestamoClienteId = 1,
        PrestamoTipo = TipoPrestamo.Personal,
        PrestamoMonto = 10000m,
        PrestamoPlazoMeses = 5,
        PrestamoTea = 0.20m,
        PrestamoModalidadPago = ModalidadPago.Mensual,
        PrestamoFechaDesembolso = new DateTime(2026, 4, 1),
        PrestamoMoneda = Moneda.PEN,
        PrestamoEstado = EstadoPrestamo.Vigente
    };
}
