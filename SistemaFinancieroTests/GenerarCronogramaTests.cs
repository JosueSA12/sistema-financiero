using CapaDominio.Entidades;
using CapaDominio.Enums;
using CapaDominio.Interfaces;
using CapaServicios.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace SistemaFinancieroTests;

public class GenerarCronogramaTests
{
    [Fact]
    public async Task GenerarCronograma_GeneraCuotasConCalculosYSaldosCorrectos()
    {
        var prestamo = CrearPrestamoValido();
        var cronogramaRepository = new FakeCronogramaRepository();
        var service = CrearServicio(prestamo, cronogramaRepository);

        var resultado = await service.GenerarCronogramaAsync(prestamo.PrestamoId);
        var cuotas = resultado.Cuotas.ToList();

        Assert.True(resultado.Exito);
        Assert.Equal("Cronograma generado correctamente", resultado.Mensaje);
        Assert.Equal(5, cuotas.Count);
        Assert.Equal(1, cuotas.First().NumeroCuota);
        Assert.Equal(prestamo.PrestamoFechaDesembolso.AddMonths(1), cuotas.First().FechaVencimiento);
        Assert.Equal(10000m, cuotas.First().SaldoAnterior);
        Assert.Equal(153.09m, cuotas.First().Interes);
        Assert.Equal(1939.69m, cuotas.First().Amortizacion);
        Assert.Equal(2092.78m, cuotas.First().Cuota);
        Assert.Equal(0m, cuotas.Last().SaldoPendiente);
        Assert.Equal(10000m, cuotas.Sum(c => c.Amortizacion));
    }

    [Fact]
    public async Task GenerarCronograma_ReemplazaLasCuotasExistentes()
    {
        var prestamo = CrearPrestamoValido();
        var cronogramaRepository = new FakeCronogramaRepository();
        cronogramaRepository.Cuotas.Add(new CuotaPrestamo { NumeroCuota = 99 });
        var service = CrearServicio(prestamo, cronogramaRepository);

        var resultado = await service.GenerarCronogramaAsync(prestamo.PrestamoId);

        Assert.True(resultado.Exito);
        Assert.Equal(1, cronogramaRepository.VecesReemplazado);
        Assert.Equal(5, cronogramaRepository.Cuotas.Count);
        Assert.All(cronogramaRepository.Cuotas, cuota => Assert.Equal(prestamo.PrestamoId, cuota.PrestamoId));
    }

    [Fact]
    public async Task GenerarCronograma_RechazaPrestamoInexistenteYSinPersistir()
    {
        var cronogramaRepository = new FakeCronogramaRepository();
        var service = CrearServicio(null, cronogramaRepository);

        var resultado = await service.GenerarCronogramaAsync(999);

        Assert.False(resultado.Exito);
        Assert.Contains("El préstamo no existe", resultado.Mensaje);
        Assert.Empty(resultado.Cuotas);
        Assert.Equal(0, cronogramaRepository.VecesReemplazado);
    }

    [Fact]
    public async Task GenerarCronograma_RechazaPrestamoNoVigente()
    {
        var prestamo = CrearPrestamoValido();
        prestamo.PrestamoEstado = EstadoPrestamo.Moroso;
        var cronogramaRepository = new FakeCronogramaRepository();
        var service = CrearServicio(prestamo, cronogramaRepository);

        var resultado = await service.GenerarCronogramaAsync(prestamo.PrestamoId);

        Assert.False(resultado.Exito);
        Assert.Contains("no se encuentra vigente", resultado.Mensaje);
        Assert.Empty(resultado.Cuotas);
        Assert.Equal(0, cronogramaRepository.VecesReemplazado);
    }

    [Fact]
    public async Task GenerarCronograma_RechazaDatosInvalidos()
    {
        var prestamo = CrearPrestamoValido();
        prestamo.PrestamoTea = 0m;
        var cronogramaRepository = new FakeCronogramaRepository();
        var service = CrearServicio(prestamo, cronogramaRepository);

        var resultado = await service.GenerarCronogramaAsync(prestamo.PrestamoId);

        Assert.False(resultado.Exito);
        Assert.Contains("La TEA es inválida", resultado.Mensaje);
        Assert.Empty(resultado.Cuotas);
        Assert.Equal(0, cronogramaRepository.VecesReemplazado);
    }

    [Fact]
    public async Task GenerarCronograma_DevuelveErrorControladoSiFallaLaPersistencia()
    {
        var prestamo = CrearPrestamoValido();
        var cronogramaRepository = new FakeCronogramaRepository
        {
            ErrorAlReemplazar = new InvalidOperationException("fallo de base de datos")
        };
        var service = CrearServicio(prestamo, cronogramaRepository);

        var resultado = await service.GenerarCronogramaAsync(prestamo.PrestamoId);

        Assert.False(resultado.Exito);
        Assert.Contains("Error al generar cronograma", resultado.Mensaje);
        Assert.Contains("fallo de base de datos", resultado.Mensaje);
        Assert.Empty(resultado.Cuotas);
    }

    [Fact]
    public async Task ObtenerCronograma_ConsultaLasCuotasDelPrestamo()
    {
        var prestamo = CrearPrestamoValido();
        var cronogramaRepository = new FakeCronogramaRepository();
        cronogramaRepository.Cuotas.Add(new CuotaPrestamo { PrestamoId = prestamo.PrestamoId, NumeroCuota = 1 });
        var service = CrearServicio(prestamo, cronogramaRepository);

        var cuotas = await service.ObtenerCronogramaAsync(prestamo.PrestamoId);

        Assert.Single(cuotas);
        Assert.Equal(1, cuotas.Single().NumeroCuota);
    }

    private static CronogramaService CrearServicio(Prestamo? prestamo, FakeCronogramaRepository cronogramaRepository)
        => new(new FakePrestamoRepository(prestamo), cronogramaRepository);

    private static Prestamo CrearPrestamoValido() => new()
    {
        PrestamoId = 1,
        PrestamoTipo = TipoPrestamo.Personal,
        PrestamoMonto = 10000m,
        PrestamoPlazoMeses = 5,
        PrestamoTea = 0.20m,
        PrestamoModalidadPago = ModalidadPago.Mensual,
        PrestamoFechaDesembolso = new DateTime(2026, 4, 1),
        PrestamoMoneda = Moneda.PEN,
        PrestamoEstado = EstadoPrestamo.Vigente
    };

    private sealed class FakePrestamoRepository : IPrestamoRepository
    {
        private readonly Prestamo? _prestamo;

        public FakePrestamoRepository(Prestamo? prestamo) => _prestamo = prestamo;

        public Task<Prestamo?> ObtenerConCuotasAsync(int id)
            => Task.FromResult(_prestamo?.PrestamoId == id ? _prestamo : null);

        public Task<Prestamo?> ObtenerPorIdAsync(int id) => ObtenerConCuotasAsync(id);

        public Task<IEnumerable<Prestamo>> ObtenerPorClienteAsync(int clienteId)
            => Task.FromResult<IEnumerable<Prestamo>>(Array.Empty<Prestamo>());

        public Task<int> CrearAsync(Prestamo prestamo) => Task.FromResult(prestamo.PrestamoId);

        public Task ActualizarAsync(Prestamo prestamo) => Task.CompletedTask;

        public Task<bool> ClienteTienePrestamosMorososAsync(int clienteId)
            => Task.FromResult(false);
    }

    private sealed class FakeCronogramaRepository : ICronogramaRepository
    {
        public List<CuotaPrestamo> Cuotas { get; } = new();
        public int VecesReemplazado { get; private set; }
        public Exception? ErrorAlReemplazar { get; init; }

        public Task ReemplazarCuotasAsync(int prestamoId, IEnumerable<CuotaPrestamo> cuotas)
        {
            if (ErrorAlReemplazar is not null)
                throw ErrorAlReemplazar;

            Cuotas.Clear();
            Cuotas.AddRange(cuotas);
            VecesReemplazado++;
            return Task.CompletedTask;
        }

        public Task EliminarCuotasAsync(int prestamoId) => Task.CompletedTask;

        public Task GuardarCuotasAsync(int prestamoId, IEnumerable<CuotaPrestamo> cuotas)
            => Task.CompletedTask;

        public Task<IEnumerable<CuotaPrestamo>> ObtenerPorPrestamoAsync(int prestamoId)
            => Task.FromResult<IEnumerable<CuotaPrestamo>>(
                Cuotas.Where(cuota => cuota.PrestamoId == prestamoId).ToList());
    }
}