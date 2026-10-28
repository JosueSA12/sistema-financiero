using CapaDominio.Entidades;
using CapaDominio.Interfaces;
using CapaServicios.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace SistemaFinancieroTests;

public class GestionarClienteTests
{
    [Fact]
    public async Task RegistrarCliente_RegistraClienteValidoYLoActiva()
    {
        var cliente = CrearClienteValido();
        var repository = new FakeClienteRepository { SiguienteId = 12 };
        var service = new ClienteService(repository);

        var resultado = await service.RegistrarClienteAsync(cliente);

        Assert.True(resultado.Exito);
        Assert.Equal("Cliente registrado correctamente", resultado.Mensaje);
        Assert.Equal(12, resultado.ClienteId);
        Assert.True(cliente.ClienteEstaActivo);
        Assert.NotEqual(default, cliente.ClienteFechaRegistro);
        Assert.Same(cliente, repository.ClienteRegistrado);
    }

    [Fact]
    public async Task RegistrarCliente_RechazaTipoDeDocumentoInvalido()
    {
        var cliente = CrearClienteValido();
        cliente.ClienteTipoDocumento = "Licencia";
        var repository = new FakeClienteRepository();
        var service = new ClienteService(repository);

        var resultado = await service.RegistrarClienteAsync(cliente);

        Assert.False(resultado.Exito);
        Assert.Contains("Tipo de documento no válido", resultado.Mensaje);
        Assert.Equal(0, repository.VecesRegistrado);
    }

    [Fact]
    public async Task RegistrarCliente_RechazaCamposObligatoriosIncompletos()
    {
        var cliente = CrearClienteValido();
        cliente.ClienteCorreo = string.Empty;
        var repository = new FakeClienteRepository();
        var service = new ClienteService(repository);

        var resultado = await service.RegistrarClienteAsync(cliente);

        Assert.False(resultado.Exito);
        Assert.Contains("campos obligatorios", resultado.Mensaje);
        Assert.Equal(0, repository.VecesRegistrado);
    }

    [Fact]
    public async Task RegistrarCliente_RechazaDocumentoDuplicado()
    {
        var cliente = CrearClienteValido();
        var repository = new FakeClienteRepository { DocumentoDuplicado = true };
        var service = new ClienteService(repository);

        var resultado = await service.RegistrarClienteAsync(cliente);

        Assert.False(resultado.Exito);
        Assert.Contains("Ya existe un cliente", resultado.Mensaje);
        Assert.Equal(0, repository.VecesRegistrado);
    }

    [Fact]
    public async Task ModificarCliente_ModificaClienteExistenteYRegistraUsuario()
    {
        var cliente = CrearClienteValido();
        cliente.ClienteId = 3;
        var repository = new FakeClienteRepository { ClienteExistente = CrearClienteValido() };
        repository.ClienteExistente!.ClienteId = cliente.ClienteId;
        var service = new ClienteService(repository);

        var resultado = await service.ModificarClienteAsync(cliente, usuarioId: 8);

        Assert.True(resultado.Exito);
        Assert.Equal("Cliente modificado correctamente", resultado.Mensaje);
        Assert.Same(cliente, repository.ClienteModificado);
        Assert.Equal(8, cliente.ClienteUsuarioModificacion);
        Assert.NotNull(cliente.ClienteFechaModificacion);
    }

    [Fact]
    public async Task ModificarCliente_RechazaClienteInexistente()
    {
        var repository = new FakeClienteRepository();
        var service = new ClienteService(repository);

        var resultado = await service.ModificarClienteAsync(CrearClienteValido(), usuarioId: 8);

        Assert.False(resultado.Exito);
        Assert.Contains("no existe", resultado.Mensaje);
        Assert.Equal(0, repository.VecesModificado);
    }

    [Fact]
    public async Task ModificarCliente_RechazaDocumentoUsadoPorOtroCliente()
    {
        var cliente = CrearClienteValido();
        cliente.ClienteId = 3;
        var repository = new FakeClienteRepository
        {
            ClienteExistente = new Cliente { ClienteId = 3 },
            DocumentoDuplicado = true
        };
        var service = new ClienteService(repository);

        var resultado = await service.ModificarClienteAsync(cliente, usuarioId: 8);

        Assert.False(resultado.Exito);
        Assert.Contains("otro cliente", resultado.Mensaje);
        Assert.Equal(0, repository.VecesModificado);
    }

    [Fact]
    public async Task DesactivarCliente_RechazaClienteConPrestamosActivos()
    {
        var repository = new FakeClienteRepository
        {
            ClienteExistente = CrearClienteValido(),
            TienePrestamosActivos = true
        };
        var service = new ClienteService(repository);

        var resultado = await service.DesactivarClienteAsync(1, usuarioId: 8);

        Assert.False(resultado.Exito);
        Assert.Contains("préstamos activos", resultado.Mensaje);
        Assert.Equal(0, repository.VecesDesactivado);
    }

    [Fact]
    public async Task DesactivarCliente_DesactivaClienteSinPrestamosActivos()
    {
        var repository = new FakeClienteRepository
        {
            ClienteExistente = CrearClienteValido(),
            ResultadoDesactivacion = (true, "Cliente desactivado correctamente")
        };
        var service = new ClienteService(repository);

        var resultado = await service.DesactivarClienteAsync(1, usuarioId: 8);

        Assert.True(resultado.Exito);
        Assert.Equal("Cliente desactivado correctamente", resultado.Mensaje);
        Assert.Equal(1, repository.VecesDesactivado);
        Assert.Equal(8, repository.UsuarioDesactivacion);
    }

    [Fact]
    public async Task GetClientesActivos_DevuelveLosClientesDelRepositorio()
    {
        var clientes = new[] { CrearClienteValido(), CrearClienteValido() };
        clientes[0].ClienteId = 1;
        clientes[1].ClienteId = 2;
        var repository = new FakeClienteRepository { ClientesActivos = clientes };
        var service = new ClienteService(repository);

        var resultado = (await service.GetClientesActivosAsync()).ToList();

        Assert.Equal(2, resultado.Count);
        Assert.Equal(new[] { 1, 2 }, resultado.Select(cliente => cliente.ClienteId));
    }

    private static Cliente CrearClienteValido() => new()
    {
        ClienteId = 1,
        ClienteTipoDocumento = "DNI",
        ClienteNumeroDocumento = "12345678",
        ClienteNombres = "Ana",
        ClienteApellidos = "Pérez",
        ClienteFechaNacimiento = new DateTime(1990, 1, 15),
        ClienteEstadoCivil = "Soltero",
        ClienteDireccion = "Av. Principal 123",
        ClienteTelefono = "999999999",
        ClienteCorreo = "ana@example.com",
        ClienteCondicionLaboral = "Dependiente",
        ClienteNivelIngresos = 3500m
    };

    private sealed class FakeClienteRepository : IClienteRepository
    {
        public int SiguienteId { get; init; } = 1;
        public bool DocumentoDuplicado { get; init; }
        public bool TienePrestamosActivos { get; init; }
        public Cliente? ClienteExistente { get; init; }
        public Cliente? ClienteRegistrado { get; private set; }
        public Cliente? ClienteModificado { get; private set; }
        public IEnumerable<Cliente> ClientesActivos { get; init; } = Array.Empty<Cliente>();
        public int VecesRegistrado { get; private set; }
        public int VecesModificado { get; private set; }
        public int VecesDesactivado { get; private set; }
        public int UsuarioDesactivacion { get; private set; }
        public (bool Exito, string Mensaje) ResultadoDesactivacion { get; init; }
            = (true, "Cliente desactivado correctamente");

        public Task<IEnumerable<Cliente>> GetClientesActivosAsync()
            => Task.FromResult(ClientesActivos);

        public Task<int> RegistrarClienteAsync(Cliente cliente)
        {
            VecesRegistrado++;
            ClienteRegistrado = cliente;
            return Task.FromResult(SiguienteId);
        }

        public Task<bool> ValidarDocumentoAsync(string numeroDocumento, int? idExcluir = null)
            => Task.FromResult(DocumentoDuplicado);

        public Task<bool> ModificarClienteAsync(Cliente cliente)
        {
            VecesModificado++;
            ClienteModificado = cliente;
            return Task.FromResult(true);
        }

        public Task<(bool Exito, string Mensaje)> DesactivarClienteAsync(int clienteId, int usuarioId)
        {
            VecesDesactivado++;
            UsuarioDesactivacion = usuarioId;
            return Task.FromResult(ResultadoDesactivacion);
        }

        public Task<bool> TienePrestamosActivosAsync(int clienteId)
            => Task.FromResult(TienePrestamosActivos);

        public Task<Cliente?> GetClienteByIdAsync(int id)
            => Task.FromResult(ClienteExistente?.ClienteId == id ? ClienteExistente : null);

        public Task<Cliente?> GetClienteByDocumentoAsync(string numeroDocumento)
            => Task.FromResult<Cliente?>(null);
    }
}
