using System.Collections.Generic;
using System.Threading.Tasks;
using CapaDominio.Entidades;

namespace CapaServicios.Interfaces
{
    public interface IPrestamoService
    {
        Task<(bool Exito, string Mensaje, int PrestamoId)> RegistrarPrestamoAsync(Prestamo prestamo, int usuarioId);
        Task<Prestamo?> GetPrestamoByIdAsync(int id);
        Task<Prestamo?> GetPrestamoConCuotasAsync(int id);
        Task<IEnumerable<Prestamo>> GetPrestamosPorClienteAsync(int clienteId);
        Task<IEnumerable<Prestamo>> BuscarPrestamosAsync(string? numeroDocumento, int? prestamoId);
        Task<bool> ClienteTienePrestamosMorososAsync(int clienteId);
    }
}