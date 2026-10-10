using System.Collections.Generic;
using System.Threading.Tasks;
using CapaDominio.Entidades;

namespace CapaServicios.Interfaces
{
    public interface ICronogramaService
    {
        Task<(bool Exito, string Mensaje, IEnumerable<CuotaPrestamo> Cuotas)> GenerarCronogramaAsync(int prestamoId);
        Task<IEnumerable<CuotaPrestamo>> ObtenerCronogramaAsync(int prestamoId);
    }
}