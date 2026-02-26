using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPrestamos.Helpers;
using SistemaPrestamos.Models.ViewModels;
using SistemaPrestamos.Services.Interfaces;

namespace SistemaPrestamos.Controllers
{
    [Authorize(Roles = $"{Roles.Usuario},{Roles.Jefe}")]
    public class PrestamosController : Controller
    {
        private readonly IPrestamoService _prestamoService;
        private readonly IClienteService _clienteService;

        public PrestamosController(IPrestamoService prestamoService, IClienteService clienteService)
        {
            _prestamoService = prestamoService;
            _clienteService = clienteService;
        }

        public async Task<IActionResult> Index()
        {
            var prestamos = await _prestamoService.ObtenerTodosAsync();
            return View(prestamos);
        }

        public async Task<IActionResult> Crear()
        {
            ViewBag.Clientes = await _clienteService.ObtenerTodosAsync();
            return View(new PrestamoFormVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(PrestamoFormVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Clientes = await _clienteService.ObtenerTodosAsync();
                return View(vm);
            }

            var (success, message, id) = await _prestamoService.CrearAsync(vm);
            if (!success)
            {
                ModelState.AddModelError("", message);
                ViewBag.Clientes = await _clienteService.ObtenerTodosAsync();
                return View(vm);
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Detalle), new { id });
        }

        public async Task<IActionResult> Detalle(int id)
        {
            var detalle = await _prestamoService.ObtenerDetalleAsync(id);
            if (detalle == null) return NotFound();
            return View(detalle);
        }

        [Authorize(Roles = Roles.Jefe)]
        [HttpPost]
        public async Task<IActionResult> Desembolsar(int id)
        {
            var (success, message) = await _prestamoService.DesembolsarAsync(id);
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Detalle), new { id });
        }
    }
}
