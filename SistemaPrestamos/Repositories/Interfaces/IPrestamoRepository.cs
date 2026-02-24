using SistemaPrestamos.Models.Entities;

namespace SistemaPrestamos.Repositories.Interfaces
{
    public interface IPrestamoRepository
    {
        Task<IEnumerable<Prestamo>> ObtenerTodosAsync();
        Task<Prestamo?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Prestamo>> ObtenerPorClienteAsync(int clienteId);
        Task<int> CrearAsync(Prestamo prestamo);
        Task ActualizarEstadoAsync(int id, int estado, DateTime? fechaDesembolso);
    }
}
