using SistemaPrestamos.Helpers;
using SistemaPrestamos.Models.Entities;
using SistemaPrestamos.Models.Enums;
using SistemaPrestamos.Models.ViewModels;
using SistemaPrestamos.Repositories.Interfaces;
using SistemaPrestamos.Services.Interfaces;

namespace SistemaPrestamos.Services
{
    public class PrestamoService : IPrestamoService
    {
        private readonly IPrestamoRepository _prestamoRepo;
        private readonly ICuotaRepository _cuotaRepo;
        private readonly IFondoRepository _fondoRepo;
        private readonly IClienteRepository _clienteRepo;

        public PrestamoService(
            IPrestamoRepository prestamoRepo,
            ICuotaRepository cuotaRepo,
            IFondoRepository fondoRepo,
            IClienteRepository clienteRepo)
        {
            _prestamoRepo = prestamoRepo;
            _cuotaRepo = cuotaRepo;
            _fondoRepo = fondoRepo;
            _clienteRepo = clienteRepo;
        }

        public async Task<IEnumerable<Prestamo>> ObtenerTodosAsync()
            => await _prestamoRepo.ObtenerTodosAsync();

        public async Task<PrestamoDetalleVM?> ObtenerDetalleAsync(int id)
        {
            var prestamo = await _prestamoRepo.ObtenerPorIdAsync(id);
            if (prestamo == null) return null;

            var cuotas = await _cuotaRepo.ObtenerPorPrestamoAsync(id);

            return new PrestamoDetalleVM
            {
                Id = prestamo.Id,
                NombreCliente = $"{prestamo.Cliente?.Nombre} {prestamo.Cliente?.Apellido}",
                DniCliente = prestamo.Cliente?.Dni ?? "",
                Monto = prestamo.Monto,
                TasaInteresMensual = prestamo.TasaInteresMensual,
                PlazoMeses = prestamo.PlazoMeses,
                FechaSolicitud = prestamo.FechaSolicitud,
                FechaDesembolso = prestamo.FechaDesembolso,
                Estado = prestamo.Estado,
                Observaciones = prestamo.Observaciones,
                Cuotas = cuotas.ToList()
            };
        }

        public async Task<(bool Success, string Message, int Id)> CrearAsync(PrestamoFormVM vm)
        {
            var cliente = await _clienteRepo.ObtenerPorIdAsync(vm.ClienteId);
            if (cliente == null)
                return (false, "Cliente no encontrado", 0);

            var prestamo = new Prestamo
            {
                ClienteId = vm.ClienteId,
                Monto = vm.Monto,
                TasaInteresMensual = vm.TasaInteresMensual,
                PlazoMeses = vm.PlazoMeses,
                FechaSolicitud = DateTime.Now,
                Estado = EstadoPrestamo.Solicitado,
                Observaciones = vm.Observaciones
            };

            var prestamoId = await _prestamoRepo.CrearAsync(prestamo);
            return (true, "Solicitud de préstamo creada correctamente", prestamoId);
        }

        public async Task<(bool Success, string Message)> DesembolsarAsync(int id)
        {
            var prestamo = await _prestamoRepo.ObtenerPorIdAsync(id);
            if (prestamo == null)
                return (false, "Préstamo no encontrado");

            if (prestamo.Estado != EstadoPrestamo.Solicitado)
                return (false, "Solo se pueden desembolsar préstamos en estado Solicitado");

            var fondo = await _fondoRepo.ObtenerFondoAsync();
            if (fondo == null || fondo.SaldoDisponible < prestamo.Monto)
                return (false, $"Saldo insuficiente. Disponible: S/. {fondo?.SaldoDisponible:N2}");

            // Generar cronograma de cuotas
            var cuotas = CalculadoraCuotas.GenerarCronograma(
                id, prestamo.Monto, prestamo.TasaInteresMensual, prestamo.PlazoMeses);

            await _cuotaRepo.CrearVariasAsync(cuotas);
            await _fondoRepo.DescontarAsync(prestamo.Monto);
            await _prestamoRepo.ActualizarEstadoAsync(id, (int)EstadoPrestamo.Desembolsado, DateTime.Now);

            return (true, "Préstamo desembolsado correctamente");
        }
    }
}
