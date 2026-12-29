using Ecommerce538.Data;
using Ecommerce538.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.EnvironmentVariables;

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
        [HttpGet]
        public IActionResult Create()
        {
            return View(); 
        }
        [HttpPost]
        public IActionResult Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error_Notification"] = "invalid Data"; 
                return View(); 
            }
            _context.Categories.Add(category);
            _context.SaveChanges();
            //Response.Cookies.Append("Successful_Notification" , "category created Successfully"); 
            TempData["Successful_Notification"] = "category created Successfully"; 
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Update(int id)
        {
            var category = _context.Categories.FirstOrDefault(c=>c.Id == id);
            if (category == null)
            {
                return RedirectToAction("NotfoundPage" , "Home");
            }
            return View(category);
        }
        [HttpPost]
        public IActionResult Update(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges(); 
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id )
        {
            var category = _context.Categories.FirstOrDefault(c=>c.Id == id);
            if (category == null)
            {
                return RedirectToAction("NotfoundPage", "Home");
            }
            _context.Categories.Remove(category);
            _context.SaveChanges(); 
            return RedirectToAction(nameof(Index));
        }

    }
}
