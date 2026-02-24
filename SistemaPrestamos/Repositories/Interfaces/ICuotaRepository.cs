using SistemaPrestamos.Models.Entities;

namespace SistemaPrestamos.Repositories.Interfaces
{
    public interface ICuotaRepository
    {
        Task<IEnumerable<Cuota>> ObtenerPorPrestamoAsync(int prestamoId);
        Task CrearVariasAsync(IEnumerable<Cuota> cuotas);
    }
}
