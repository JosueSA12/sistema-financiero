using CapaDominio.Entidades;
using CapaDominio.Enums;
using CapaServicios.Implementations;
using Xunit;

namespace SistemaFinancieroTests;

public class PrestamoServiceTests
{
    [Fact]
    public void ValidarMonto_AceptaLosLimitesDeLaPolitica()
    {
        var service = CrearServicio();

        Assert.True(service.ValidarMonto(500m));
        Assert.True(service.ValidarMonto(500000m));
    }

    [Fact]
    public void ValidarMonto_RechazaValoresFueraDeLaPolitica()
    {
        var service = CrearServicio();

        Assert.False(service.ValidarMonto(499.99m));
        Assert.False(service.ValidarMonto(500000.01m));
    }

    [Fact]
    public void ValidarCamposObligatorios_AceptaUnPrestamoCompleto()
    {
        var service = CrearServicio();
        var prestamo = CrearPrestamoPersonal();

        Assert.True(service.ValidarCamposObligatorios(prestamo));
    }

    [Fact]
    public void ValidarCamposObligatorios_RechazaUnaModalidadNoMensual()
    {
        var service = CrearServicio();
        var prestamo = CrearPrestamoPersonal();
        prestamo.PrestamoModalidadPago = ModalidadPago.Anual;

        Assert.False(service.ValidarCamposObligatorios(prestamo));
    }

    [Fact]
    public void ValidarPlazoYTasa_PrestamoPersonalValido()
    {
        var service = CrearServicio();
        var resultado = service.ValidarPlazoYTasa(CrearPrestamoPersonal());

        Assert.True(resultado.PlazoOk);
        Assert.True(resultado.TasaOk);
        Assert.Empty(resultado.Mensaje);
    }

    [Fact]
    public void ValidarPlazoYTasa_RechazaPlazoPersonalFueraDeRango()
    {
        var service = CrearServicio();
        var prestamo = CrearPrestamoPersonal();
        prestamo.PrestamoPlazoMeses = 5;

        var resultado = service.ValidarPlazoYTasa(prestamo);

        Assert.False(resultado.PlazoOk);
        Assert.True(resultado.TasaOk);
        Assert.Contains("entre 6 y 60 meses", resultado.Mensaje);
    }

    [Fact]
    public void ValidarPlazoYTasa_RechazaTeaPersonalFueraDeRango()
    {
        var service = CrearServicio();
        var prestamo = CrearPrestamoPersonal();
        prestamo.PrestamoTea = 0.09m;

        var resultado = service.ValidarPlazoYTasa(prestamo);

        Assert.True(resultado.PlazoOk);
        Assert.False(resultado.TasaOk);
        Assert.Contains("entre 10% y 80%", resultado.Mensaje);
    }

    private static PrestamoService CrearServicio()
        => new(null!, null!);

    private static Prestamo CrearPrestamoPersonal()
        => new()
        {
            PrestamoClienteId = 1,
            PrestamoTipo = TipoPrestamo.Personal,
            PrestamoMonto = 5000m,
            PrestamoPlazoMeses = 36,
            PrestamoTea = 0.50m,
            PrestamoModalidadPago = ModalidadPago.Mensual,
            PrestamoFechaDesembolso = DateTime.Today,
            PrestamoMoneda = Moneda.PEN
        };
}