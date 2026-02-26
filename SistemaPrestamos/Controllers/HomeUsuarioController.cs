using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPrestamos.Helpers;

namespace SistemaPrestamos.Controllers
{
    [Authorize(Roles = Roles.Usuario)]
    public class HomeUsuarioController : Controller
    {
        public IActionResult Index() => View();
    }
}
