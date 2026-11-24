using CapaDominio.Interfaces;
using CapaPersistencia.Context;
using Microsoft.EntityFrameworkCore;

namespace CapaPersistencia.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly FinancieroDbContext _context;

    public UsuarioRepository(FinancieroDbContext context)
    {
        _context = context;
    }

    public async Task<int?> ObtenerAnalistaActivoAsync()
    {
        return await _context.Usuarios
            .Where(u => u.UsuarioEstaActivo && u.UsuarioRol == "Analista")
            .OrderBy(u => u.UsuarioId)
            .Select(u => (int?)u.UsuarioId)
            .FirstOrDefaultAsync();
    }

    public async Task<CapaDominio.Entidades.Usuario?> ObtenerPorNombreAsync(string usuarioNombre)
    {
        return await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UsuarioNombre == usuarioNombre);
    }
}
