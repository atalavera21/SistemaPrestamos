using Dapper;

using SistemaPrestamos.Data;
using SistemaPrestamos.Models.Entities;
using SistemaPrestamos.Repositories.Interfaces;


namespace SistemaPrestamos.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly DapperContext _context;

        public ClienteRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cliente>> ObtenerTodosAsync()
        {
            var sql = "SELECT * FROM Clientes WHERE Activo = 1 ORDER BY Nombre";
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<Cliente>(sql);
        }

        public async Task<Cliente?> ObtenerPorIdAsync(int id)
        {
            var sql = "SELECT * FROM Clientes WHERE Id = @Id";
            using var conn = _context.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Cliente>(sql, new { Id = id });
        }

        public async Task<Cliente?> ObtenerPorDniAsync(string dni)
        {
            var sql = "SELECT * FROM Clientes WHERE Dni = @Dni";
            using var conn = _context.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Cliente>(sql, new { Dni = dni });
        }

        public async Task<int> CrearAsync(Cliente cliente)
        {
            var sql = @"INSERT INTO Clientes (Dni, Nombre, Apellido, Telefono, Direccion, FechaRegistro, Activo)
                    VALUES (@Dni, @Nombre, @Apellido, @Telefono, @Direccion, @FechaRegistro, @Activo);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using var conn = _context.CreateConnection();
            return await conn.QuerySingleAsync<int>(sql, cliente);
        }
    }
}
