using Microsoft.AspNetCore.Mvc;

namespace SistemaPrestamos.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
