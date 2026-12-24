
using Microsoft.AspNetCore.Mvc;

namespace MyTea.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
