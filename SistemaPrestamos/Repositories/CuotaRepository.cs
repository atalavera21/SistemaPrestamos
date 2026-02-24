using Dapper;

using SistemaPrestamos.Data;
using SistemaPrestamos.Models.Entities;
using SistemaPrestamos.Repositories.Interfaces;

namespace SistemaPrestamos.Repositories
{
    public class CuotaRepository : ICuotaRepository
    {
        private readonly DapperContext _context;

        public CuotaRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cuota>> ObtenerPorPrestamoAsync(int prestamoId)
        {
            var sql = "SELECT * FROM Cuotas WHERE PrestamoId = @PrestamoId ORDER BY NumeroCuota";
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<Cuota>(sql, new { PrestamoId = prestamoId });
        }

        public async Task CrearVariasAsync(IEnumerable<Cuota> cuotas)
        {
            var sql = @"INSERT INTO Cuotas (PrestamoId, NumeroCuota, FechaVencimiento, MontoCapital, MontoInteres, MontoTotal, Estado)
                    VALUES (@PrestamoId, @NumeroCuota, @FechaVencimiento, @MontoCapital, @MontoInteres, @MontoTotal, @Estado)";
            using var conn = _context.CreateConnection();
            await conn.ExecuteAsync(sql, cuotas.Select(c => new
            {
                c.PrestamoId,
                c.NumeroCuota,
                c.FechaVencimiento,
                c.MontoCapital,
                c.MontoInteres,
                c.MontoTotal,
                Estado = (int)c.Estado
            }));
        }
    }
}
