using SistemaPrestamos.Models.Entities;
using SistemaPrestamos.Models.ViewModels;
using SistemaPrestamos.Repositories.Interfaces;
using SistemaPrestamos.Services.Interfaces;

namespace SistemaPrestamos.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepo;

        public ClienteService(IClienteRepository clienteRepo)
        {
            _clienteRepo = clienteRepo;
        }

        public async Task<IEnumerable<Cliente>> ObtenerTodosAsync()
            => await _clienteRepo.ObtenerTodosAsync();

        public async Task<Cliente?> ObtenerPorIdAsync(int id)
            => await _clienteRepo.ObtenerPorIdAsync(id);

        public async Task<(bool Success, string Message, int Id)> CrearAsync(ClienteVM vm)
        {
            var existe = await _clienteRepo.ObtenerPorDniAsync(vm.Dni);
            if (existe != null)
                return (false, $"Ya existe un cliente con el DNI {vm.Dni}", 0);

            var cliente = new Cliente
            {
                Dni = vm.Dni,
                Nombre = vm.Nombre,
                Apellido = vm.Apellido,
                Telefono = vm.Telefono,
                Direccion = vm.Direccion,
                FechaRegistro = DateTime.Now,
                Activo = true
            };

            var id = await _clienteRepo.CrearAsync(cliente);
            return (true, "Cliente registrado correctamente", id);
        }
    }
}
