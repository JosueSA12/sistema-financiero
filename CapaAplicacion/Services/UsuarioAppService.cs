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
}
