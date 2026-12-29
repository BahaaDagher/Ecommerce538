using Ecommerce538.CustomValidations;
using Ecommerce538.Data;
using Ecommerce538.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.Configuration.EnvironmentVariables;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce538.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BrandController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext(); 
        public IActionResult Index()
        {
            var brands = _context.Brands.AsQueryable(); 
            // filter 

            return View(brands.AsEnumerable());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View(); 
        }
        [HttpPost]
        public IActionResult Create(Brand brand , [MaxFileSize(1)]IFormFile ImageFile)
        {
            if (!ModelState.IsValid)
            {
                return View();  
            }
            if(ImageFile!= null && ImageFile.Length > 0)
            {
                //insert  into wwwroot
                // fileName 
                //var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName); 
                var fileName = Guid.NewGuid().ToString() +"-"+ ImageFile.FileName;

                // filePath 
                //var filePath = "D:\\EraaSoft\\538\\project\\Ecommerce538\\Ecommerce538\\wwwroot\\images\\brands\\"; 
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\brands" , fileName);

                // insertion on wwwroot
                using (var stream = System.IO.File.Create(filePath))
                {
                    ImageFile.CopyTo(stream);
                }
                //insert  into DB
                brand.Logo = fileName; 

            }
            _context.Brands.Add(brand);
            _context.SaveChanges(); 
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Update(int id)
        {
            var brand = _context.Brands.FirstOrDefault(c=>c.Id == id);
            if (brand == null)
            {
                return RedirectToAction("NotfoundPage" , "Home");
            }
            return View(brand);
        }
        [HttpPost]
        public IActionResult Update(Brand brand , IFormFile ImageFile)
        {
            var brandInDb = _context.Brands.AsNoTracking().FirstOrDefault(b => b.Id == brand.Id);


            if (ImageFile != null && ImageFile.Length > 0)
            {
                // insert 
                var fileName = Guid.NewGuid().ToString() + "-" + ImageFile.FileName;
      
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\brands", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    ImageFile.CopyTo(stream);
                }
                brand.Logo = fileName;
                
                // delete 
                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\brands", brandInDb.Logo);

                if (System.IO.File.Exists(oldFilePath)) 
                {
                    System.IO.File.Delete(oldFilePath); 
                }
            }
            else
            {
                brand.Logo = brandInDb.Logo; 
            }
            _context.Brands.Update(brand);
            _context.SaveChanges(); 
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id )
        {
            var brand = _context.Brands.FirstOrDefault(c=>c.Id == id);
            if (brand == null)
            {
                return RedirectToAction("NotfoundPage", "Home");
            }
            // delete 
            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\brands", brand.Logo);

            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }
            _context.Brands.Remove(brand);
            _context.SaveChanges(); 
            return RedirectToAction(nameof(Index));
        }
    }
}
