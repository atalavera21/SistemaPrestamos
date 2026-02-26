using Dapper;
using SistemaPrestamos.Data;
using SistemaPrestamos.Models.Entities;
using SistemaPrestamos.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaPrestamos.Repositories
{
    public class PrestamoRepository : IPrestamoRepository
    {
        private readonly DapperContext _context;

        public PrestamoRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Prestamo>> ObtenerTodosAsync()
        {
            var sql = @"SELECT p.*, c.Nombre, c.Apellido, c.Dni
                    FROM Prestamos p
                    INNER JOIN Clientes c ON p.ClienteId = c.Id
                    ORDER BY p.FechaSolicitud DESC";
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<Prestamo, Cliente, Prestamo>(sql,
                (prestamo, cliente) => { prestamo.Cliente = cliente; return prestamo; },
                splitOn: "Nombre");
        }

        public async Task<Prestamo?> ObtenerPorIdAsync(int id)
        {
            var sql = @"SELECT p.*, c.Nombre, c.Apellido, c.Dni
                    FROM Prestamos p
                    INNER JOIN Clientes c ON p.ClienteId = c.Id
                    WHERE p.Id = @Id";
            using var conn = _context.CreateConnection();
            var result = await conn.QueryAsync<Prestamo, Cliente, Prestamo>(sql,
                (prestamo, cliente) => { prestamo.Cliente = cliente; return prestamo; },
                new { Id = id }, splitOn: "Nombre");
            return result.FirstOrDefault();
        }

        public async Task<IEnumerable<Prestamo>> ObtenerPorClienteAsync(int clienteId)
        {
            var sql = "SELECT * FROM Prestamos WHERE ClienteId = @ClienteId ORDER BY FechaSolicitud DESC";
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<Prestamo>(sql, new { ClienteId = clienteId });
        }

        public async Task<int> CrearAsync(Prestamo prestamo)
        {
            var sql = @"INSERT INTO Prestamos (ClienteId, Monto, TasaInteresMensual, PlazoMeses, FechaSolicitud, Estado, Observaciones)
                    VALUES (@ClienteId, @Monto, @TasaInteresMensual, @PlazoMeses, @FechaSolicitud, @Estado, @Observaciones);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using var conn = _context.CreateConnection();
            return await conn.QuerySingleAsync<int>(sql, new
            {
                prestamo.ClienteId,
                prestamo.Monto,
                prestamo.TasaInteresMensual,
                prestamo.PlazoMeses,
                prestamo.FechaSolicitud,
                Estado = (int)prestamo.Estado,
                prestamo.Observaciones
            });
        }

        public async Task ActualizarEstadoAsync(int id, int estado, DateTime? fechaDesembolso)
        {
            var sql = @"UPDATE Prestamos 
                    SET Estado = @Estado, FechaDesembolso = @FechaDesembolso
                    WHERE Id = @Id";
            using var conn = _context.CreateConnection();
            await conn.ExecuteAsync(sql, new { Id = id, Estado = estado, FechaDesembolso = fechaDesembolso });
        }
    }
}
