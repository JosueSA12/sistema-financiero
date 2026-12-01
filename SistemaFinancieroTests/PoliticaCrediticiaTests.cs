using CapaDominio.Entidades;
using CapaDominio.Enums;
using CapaServicios.Implementations;
using Xunit;

namespace SistemaFinancieroTests;

// V3: pruebas de la tabla de límites que reemplazó al switch de ValidarPlazoYTasa.
public class PoliticaCrediticiaTests
{
    [Fact]
    public void ValidarPlazoYTasa_AceptaLaTeaMaximaIncluidaEnPersonal()
    {
        var prestamo = new Prestamo { PrestamoTipo = TipoPrestamo.Personal, PrestamoPlazoMeses = 12, PrestamoTea = 0.80m };

        var (plazoOk, tasaOk, mensaje) = PrestamoService.ValidarPlazoYTasa(prestamo);

        Assert.True(plazoOk);
        Assert.True(tasaOk);
        Assert.Equal(string.Empty, mensaje);
    }

    [Fact]
    public void ValidarPlazoYTasa_RechazaTeaDeCienPorCientoEnMicroempresa()
    {
        var prestamo = new Prestamo { PrestamoTipo = TipoPrestamo.Microempresa, PrestamoPlazoMeses = 12, PrestamoTea = 1.00m };

        var (plazoOk, tasaOk, mensaje) = PrestamoService.ValidarPlazoYTasa(prestamo);

        Assert.True(plazoOk);
        Assert.False(tasaOk);
        Assert.Equal("RN-05: La TEA para microempresa debe ser mayor o igual a 15% y menor a 100%", mensaje);
    }
}
