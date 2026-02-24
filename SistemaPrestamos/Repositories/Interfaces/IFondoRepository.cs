using SistemaPrestamos.Models.Entities;

namespace SistemaPrestamos.Repositories.Interfaces
{
    public interface IFondoRepository
    {
        Task<Fondo?> ObtenerFondoAsync();
        Task DescontarAsync(decimal monto);
    }
}
