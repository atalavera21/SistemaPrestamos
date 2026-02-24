using Dapper;

using SistemaPrestamos.Data;
using SistemaPrestamos.Models.Entities;
using SistemaPrestamos.Repositories.Interfaces;

namespace SistemaPrestamos.Repositories
{
    public class FondoRepository : IFondoRepository
    {
        private readonly DapperContext _context;

        public FondoRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<Fondo?> ObtenerFondoAsync()
        {
            var sql = "SELECT TOP 1 * FROM Fondo";
            using var conn = _context.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Fondo>(sql);
        }

        public async Task DescontarAsync(decimal monto)
        {
            var sql = @"UPDATE TOP(1) Fondo 
                    SET SaldoDisponible = SaldoDisponible - @Monto,
                        TotalDesembolsado = TotalDesembolsado + @Monto,
                        UltimaActualizacion = GETDATE()";
            using var conn = _context.CreateConnection();
            await conn.ExecuteAsync(sql, new { Monto = monto });
        }
    }
}
