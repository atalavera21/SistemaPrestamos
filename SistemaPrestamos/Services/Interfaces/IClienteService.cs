using SistemaPrestamos.Models.Entities;
using SistemaPrestamos.Models.ViewModels;

namespace SistemaPrestamos.Services.Interfaces
{
    public interface IClienteService
    {
        Task<IEnumerable<Cliente>> ObtenerTodosAsync();
        Task<Cliente?> ObtenerPorIdAsync(int id);
        Task<(bool Success, string Message, int Id)> CrearAsync(ClienteVM vm);
    }
}
