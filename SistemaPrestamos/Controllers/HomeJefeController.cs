using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPrestamos.Helpers;

namespace SistemaPrestamos.Controllers
{
    [Authorize(Roles = Roles.Jefe)]
    public class HomeJefeController : Controller
    {
        public IActionResult Index() => View();
    }
}
