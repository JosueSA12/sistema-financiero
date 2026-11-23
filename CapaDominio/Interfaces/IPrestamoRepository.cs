using CapaDominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDominio.Interfaces
{
    public interface IPrestamoRepository
    {
        Task<Prestamo?> ObtenerPorIdAsync(int id);
        Task<Prestamo?> ObtenerConCuotasAsync(int id);
        Task<IEnumerable<Prestamo>> ObtenerPorClienteAsync(int clienteId);
        Task<IEnumerable<Prestamo>> BuscarAsync(string? numeroDocumento, int? prestamoId);
        Task<int> CrearAsync(Prestamo prestamo);
        Task ActualizarAsync(Prestamo prestamo);
        Task<bool> ClienteTienePrestamosMorososAsync(int clienteId);
    }
}
