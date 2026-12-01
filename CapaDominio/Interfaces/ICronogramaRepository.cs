using CapaDominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDominio.Interfaces
{
    public interface ICronogramaRepository
    {
        Task<bool> GuardarCuotasSiNoExisteAsync(int prestamoId, IEnumerable<CuotaPrestamo> cuotas);
        Task<IEnumerable<CuotaPrestamo>> ObtenerPorPrestamoAsync(int prestamoId);
    }
}

