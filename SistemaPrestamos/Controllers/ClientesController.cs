using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPrestamos.Helpers;
using SistemaPrestamos.Models.ViewModels;
using SistemaPrestamos.Services.Interfaces;

namespace SistemaPrestamos.Controllers
{
    [Authorize(Roles = $"{Roles.Usuario},{Roles.Jefe}")]
    public class ClientesController : Controller
    {
        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        public async Task<IActionResult> Index()
        {
            var clientes = await _clienteService.ObtenerTodosAsync();
            return View(clientes);
        }

        public IActionResult Crear() => View(new ClienteVM());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ClienteVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var (success, message, id) = await _clienteService.CrearAsync(vm);
            if (!success)
            {
                ModelState.AddModelError("", message);
                return View(vm);
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Detalle(int id)
        {
            var cliente = await _clienteService.ObtenerPorIdAsync(id);
            if (cliente == null) return NotFound();
            return View(cliente);
        }
    }
}
