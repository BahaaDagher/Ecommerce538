using Ecommerce538.Data;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce538.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext(); 
        public IActionResult Index()
        {
            var categories = _context.Categories.AsQueryable(); 
            // filter 

            return View(categories.AsEnumerable());
        }
    }
}
