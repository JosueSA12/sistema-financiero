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

public class RegistrarPrestamoTests
{
    [Fact]
    public async Task RegistrarPrestamo_RegistraUnPrestamoValidoYAsignaValoresPorDefecto()
    {
        var prestamo = CrearPrestamoValido();
        var prestamoRepository = new FakePrestamoRepository { SiguienteId = 25 };
        var service = CrearServicio(prestamo, prestamoRepository);

        var resultado = await service.RegistrarPrestamoAsync(prestamo, usuarioId: 7);

        Assert.True(resultado.Exito);
        Assert.Equal("Préstamo registrado correctamente", resultado.Mensaje);
        Assert.Equal(25, resultado.PrestamoId);
        Assert.Same(prestamo, prestamoRepository.PrestamoRegistrado);
        Assert.Equal(EstadoPrestamo.Vigente, prestamo.PrestamoEstado);
        Assert.Equal(prestamo.PrestamoMonto, prestamo.PrestamoSaldoPendiente);
        Assert.Empty(prestamo.Cuotas);
        Assert.NotEqual(default, prestamo.PrestamoFechaRegistro);
    }

    [Fact]
    public async Task RegistrarPrestamo_RechazaUsuarioNoAutenticado()
    {
        var repository = new FakePrestamoRepository();
        var service = CrearServicio(CrearPrestamoValido(), repository);

        var resultado = await service.RegistrarPrestamoAsync(CrearPrestamoValido(), usuarioId: 0);

        Assert.False(resultado.Exito);
        Assert.Contains("Debe iniciar sesión", resultado.Mensaje);
        Assert.Equal(0, repository.VecesCreado);
    }

    [Fact]
    public async Task RegistrarPrestamo_RechazaClienteInexistente()
    {
        var prestamo = CrearPrestamoValido();
        var repository = new FakePrestamoRepository();
        var service = CrearServicio(prestamo, repository, new Cliente { ClienteId = 99 });

        var resultado = await service.RegistrarPrestamoAsync(prestamo, usuarioId: 7);

        Assert.False(resultado.Exito);
        Assert.Contains("El cliente no existe", resultado.Mensaje);
        Assert.Equal(0, repository.VecesCreado);
    }

    [Fact]
    public async Task RegistrarPrestamo_RechazaClienteInactivo()
    {
        var prestamo = CrearPrestamoValido();
        var cliente = CrearCliente();
        cliente.ClienteEstaActivo = false;
        var repository = new FakePrestamoRepository();
        var service = CrearServicio(prestamo, repository, cliente);

        var resultado = await service.RegistrarPrestamoAsync(prestamo, usuarioId: 7);

        Assert.False(resultado.Exito);
        Assert.Contains("no se encuentra activo", resultado.Mensaje);
        Assert.Equal(0, repository.VecesCreado);
    }

    [Fact]
    public async Task RegistrarPrestamo_RechazaClienteConPrestamosMorosos()
    {
        var prestamo = CrearPrestamoValido();
        var repository = new FakePrestamoRepository { TieneMorosidad = true };
        var service = CrearServicio(prestamo, repository);

        var resultado = await service.RegistrarPrestamoAsync(prestamo, usuarioId: 7);

        Assert.False(resultado.Exito);
        Assert.Contains("morosidad o incumplimiento", resultado.Mensaje);
        Assert.Equal(0, repository.VecesCreado);
    }

    [Fact]
    public async Task RegistrarPrestamo_RechazaMontoFueraDeLosLimites()
    {
        var prestamo = CrearPrestamoValido();
        prestamo.PrestamoMonto = 499m;
        var repository = new FakePrestamoRepository();
        var service = CrearServicio(prestamo, repository);

        var resultado = await service.RegistrarPrestamoAsync(prestamo, usuarioId: 7);

        Assert.False(resultado.Exito);
        Assert.Contains("El monto debe estar entre", resultado.Mensaje);
        Assert.Equal(0, repository.VecesCreado);
    }

    [Fact]
    public async Task RegistrarPrestamo_RechazaPlazoNoPermitidoParaElTipo()
    {
        var prestamo = CrearPrestamoValido();
        prestamo.PrestamoPlazoMeses = 5;
        var repository = new FakePrestamoRepository();
        var service = CrearServicio(prestamo, repository);

        var resultado = await service.RegistrarPrestamoAsync(prestamo, usuarioId: 7);

        Assert.False(resultado.Exito);
        Assert.Contains("entre 6 y 60 meses", resultado.Mensaje);
        Assert.Equal(0, repository.VecesCreado);
    }

    [Fact]
    public async Task RegistrarPrestamo_DevuelveErrorControladoSiFallaElRepositorio()
    {
        var prestamo = CrearPrestamoValido();
        var repository = new FakePrestamoRepository
        {
            ErrorAlCrear = new InvalidOperationException("fallo de base de datos")
        };
        var service = CrearServicio(prestamo, repository);

        var resultado = await service.RegistrarPrestamoAsync(prestamo, usuarioId: 7);

        Assert.False(resultado.Exito);
        Assert.Equal("No se pudo registrar el préstamo. Intente nuevamente.", resultado.Mensaje);
        Assert.Equal(0, resultado.PrestamoId);
    }

    private static PrestamoService CrearServicio(
        Prestamo prestamo,
        FakePrestamoRepository prestamoRepository,
        Cliente? cliente = null)
        => new(prestamoRepository, new FakeClienteRepository(cliente ?? CrearCliente()));

    private static Prestamo CrearPrestamoValido() => new()
    {
        PrestamoClienteId = 1,
        PrestamoTipo = TipoPrestamo.Personal,
        PrestamoMonto = 5000m,
        PrestamoPlazoMeses = 36,
        PrestamoTea = 0.50m,
        PrestamoModalidadPago = ModalidadPago.Mensual,
        PrestamoFechaDesembolso = new DateTime(2026, 4, 1),
        PrestamoMoneda = Moneda.PEN
    };

    private static Cliente CrearCliente() => new()
    {
        ClienteId = 1,
        ClienteTipoDocumento = "DNI",
        ClienteNumeroDocumento = "12345678",
        ClienteNombres = "Ana",
        ClienteApellidos = "Pérez",
        ClienteEstaActivo = true
    };

    private sealed class FakePrestamoRepository : IPrestamoRepository
    {
        public int SiguienteId { get; init; } = 1;
        public int VecesCreado { get; private set; }
        public bool TieneMorosidad { get; init; }
        public Exception? ErrorAlCrear { get; init; }
        public Prestamo? PrestamoRegistrado { get; private set; }

        public Task<int> CrearAsync(Prestamo prestamo)
        {
            if (ErrorAlCrear is not null)
                throw ErrorAlCrear;

            VecesCreado++;
            PrestamoRegistrado = prestamo;
            return Task.FromResult(SiguienteId);
        }

        public Task<bool> ClienteTienePrestamosMorososAsync(int clienteId)
            => Task.FromResult(TieneMorosidad);

        public Task<Prestamo?> ObtenerPorIdAsync(int id)
            => Task.FromResult<Prestamo?>(null);

        public Task<Prestamo?> ObtenerConCuotasAsync(int id)
            => Task.FromResult<Prestamo?>(null);

        public Task<IEnumerable<Prestamo>> ObtenerPorClienteAsync(int clienteId)
            => Task.FromResult<IEnumerable<Prestamo>>(Array.Empty<Prestamo>());

        public Task<IEnumerable<Prestamo>> BuscarAsync(string? numeroDocumento, int? prestamoId)
            => Task.FromResult<IEnumerable<Prestamo>>(Array.Empty<Prestamo>());

        public Task ActualizarAsync(Prestamo prestamo) => Task.CompletedTask;
    }

    private sealed class FakeClienteRepository : IClienteRepository
    {
        private readonly Cliente? _cliente;

        public FakeClienteRepository(Cliente? cliente) => _cliente = cliente;

        public Task<Cliente?> GetClienteByIdAsync(int id)
            => Task.FromResult(_cliente?.ClienteId == id ? _cliente : null);

        public Task<IEnumerable<Cliente>> GetClientesActivosAsync()
            => Task.FromResult<IEnumerable<Cliente>>(Array.Empty<Cliente>());

        public Task<int> RegistrarClienteAsync(Cliente cliente)
            => Task.FromResult(cliente.ClienteId);

        public Task<bool> ValidarDocumentoAsync(string numeroDocumento, int? idExcluir = null)
            => Task.FromResult(false);

        public Task<bool> ModificarClienteAsync(Cliente cliente)
            => Task.FromResult(true);

        public Task<(bool Exito, string Mensaje)> DesactivarClienteAsync(int clienteId, int usuarioId)
            => Task.FromResult((true, "Cliente desactivado correctamente"));

        public Task<bool> TienePrestamosActivosAsync(int clienteId)
            => Task.FromResult(false);

        public Task<Cliente?> GetClienteByDocumentoAsync(string numeroDocumento)
            => Task.FromResult<Cliente?>(null);
    }
}
