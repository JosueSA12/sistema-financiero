namespace CapaDominio.Interfaces;

public interface IUsuarioRepository
{
    Task<int?> ObtenerAnalistaActivoAsync();
}
