using SistemaPrestamos.Models.Entities;
using SistemaPrestamos.Models.ViewModels;

namespace SistemaPrestamos.Services.Interfaces
{
    public interface IPrestamoService
    {
        Task<IEnumerable<Prestamo>> ObtenerTodosAsync();
        Task<PrestamoDetalleVM?> ObtenerDetalleAsync(int id);
        Task<(bool Success, string Message, int Id)> CrearAsync(PrestamoFormVM vm);
        Task<(bool Success, string Message)> DesembolsarAsync(int id);
    }
}
