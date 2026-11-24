namespace CapaDominio.Interfaces;

public interface IUsuarioRepository
{
    Task<int?> ObtenerAnalistaActivoAsync();
    Task<CapaDominio.Entidades.Usuario?> ObtenerPorNombreAsync(string usuarioNombre);
}
