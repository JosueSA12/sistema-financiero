using CapaAplicacion.DTOs;
using CapaDominio.Interfaces;

namespace CapaAplicacion.Services;

public class UsuarioAppService
{
    private readonly IUsuarioRepository _usuarioRepository;

    public UsuarioAppService(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public Task<int?> ObtenerAnalistaActivoAsync()
        => _usuarioRepository.ObtenerAnalistaActivoAsync();

    // V2 - CP12: el login valida contra la tabla Usuarios
    public async Task<UsuarioSesionDTO?> IniciarSesionAsync(string usuarioNombre, string contrasena)
    {
        if (string.IsNullOrWhiteSpace(usuarioNombre) || string.IsNullOrEmpty(contrasena))
            return null;

        var usuario = await _usuarioRepository.ObtenerPorNombreAsync(usuarioNombre.Trim());
        if (usuario == null || !usuario.PuedeIniciarSesion(contrasena))
            return null;

        return new UsuarioSesionDTO
        {
            UsuarioId = usuario.UsuarioId,
            UsuarioNombre = usuario.UsuarioNombre,
            UsuarioRol = usuario.UsuarioRol
        };
    }
}
