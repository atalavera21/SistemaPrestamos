using SistemaPrestamos.Models.Entities;

namespace SistemaPrestamos.Repositories.Interfaces
{
    public interface IClienteRepository
    {
        Task<IEnumerable<Cliente>> ObtenerTodosAsync();
        Task<Cliente?> ObtenerPorIdAsync(int id);
        Task<Cliente?> ObtenerPorDniAsync(string dni);
        Task<int> CrearAsync(Cliente cliente);
    }
}
