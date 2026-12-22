using Microsoft.AspNetCore.Mvc;

namespace Ecommerce538.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult NotfoundPage()
        {
            return View();
        }
    }
}
