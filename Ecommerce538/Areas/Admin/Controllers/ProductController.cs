using Ecommerce538.Data;
using Ecommerce538.Models;
using Ecommerce538.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.Configuration.EnvironmentVariables;

namespace Ecommerce538.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext(); 
        public IActionResult Index(ProductFilterVM filter)
        {
            var products = _context.Products.AsQueryable();
            products = products.Include(p => p.Category).Include(p => p.Brand);
            // filter 
            if (filter.ProductName != null)
            {
                products = products.Where(p => p.Name.Contains(filter.ProductName));
                ViewBag.ProductName = filter.ProductName;
            }
            if (filter.MinPrice > 0)
            {
                products = products.Where(p => p.Price - (p.Price * p.Discount / 100) >= filter.MinPrice);
                ViewBag.MinPrice = filter.MinPrice;

            }
            if (filter.MaxPrice > 0)
            {
                products = products.Where(p => p.Price - (p.Price * p.Discount / 100) >= filter.MaxPrice);
                ViewBag.MaxPrice = filter.MaxPrice;

            }
            if (filter.CategoryId > 0)
            {
                products = products.Where(p => p.CategoryId == filter.CategoryId);
                ViewBag.CategoryId = filter.CategoryId;

            }
            if (filter.BrandId > 0)
            {
                products = products.Where(p => p.BrandId == filter.BrandId);
                ViewBag.BrandId = filter.BrandId;
            }
            if (filter.IsLowQuantity)
            {
                products = products.OrderBy(p=>p.Quantity); 
                ViewBag.IsLowQuantity = filter.IsLowQuantity;
            }
            //ViewData["Categories"] = _context.Categories.ToList();
            ViewBag.Categories = _context.Categories.ToList();
            //ViewBag.Brands = _context.Brands.ToList();
            ViewData["Brands"] = _context.Brands.ToList();
            ViewBag.TotalPages = (int)Math.Ceiling(products.Count() / 8.0);
            ViewBag.CurrentPage = filter.Page;

            products = products.Skip((filter.Page - 1) * 8).Take(8);


            return View(products.AsEnumerable());
        }
        [HttpGet]
        public IActionResult Create()
        {
            var categories = _context.Categories; 
            var brands = _context.Brands; 
            return View(new ProductVM()
            {
                Categories = categories,
                Brands = brands
            }); 
        }
        [HttpPost]
        public IActionResult Create(Product product , IFormFile ImageFile  , IEnumerable<IFormFile> SubImages , IEnumerable<string> Colors )
        {
            if(ImageFile!= null && ImageFile.Length > 0)
            {
                //insert  into wwwroot
                // fileName 
                //var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName); 
                var fileName = Guid.NewGuid().ToString() +"-"+ ImageFile.FileName;

                // filePath 
                //var filePath = "D:\\EraaSoft\\538\\project\\Ecommerce538\\Ecommerce538\\wwwroot\\images\\products\\"; 
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\products" , fileName);

                // insertion on wwwroot
                using (var stream = System.IO.File.Create(filePath))
                {
                    ImageFile.CopyTo(stream);
                }
                //insert  into DB
                product.MainImg = fileName; 
            }
            var savedProduct =  _context.Products.Add(product);
            _context.SaveChanges(); 
            if(SubImages != null && SubImages.Count()>0)
            {
                foreach(var item in SubImages )
                {
                    var fileName = Guid.NewGuid().ToString() + "-" + item.FileName;
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\products\\product_subImages", fileName);
                    // insertion on wwwroot
                    using (var stream = System.IO.File.Create(filePath))
                    {
                        item.CopyTo(stream);
                    }
                    //insert  into DB
                    _context.ProductSubImages.Add(new ProductSubImage()
                    {
                        Img = fileName,
                        ProductId = savedProduct.Entity.Id
                    }); 
                }
                _context.SaveChanges(); 
            }
            if(Colors!= null && Colors.Count()>0)
            {
                foreach(var item in Colors)
                {
                    _context.ProductColors.Add(new ProductColor()
                    {
                        Color = item , 
                        ProductId = savedProduct.Entity.Id
                    }); 
                }
                _context.SaveChanges(); 
            }
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Update(int id)
        {
            var product = _context.Products.FirstOrDefault(c=>c.Id == id);
            if (product == null)
            {
                return RedirectToAction("NotfoundPage" , "Home");
            }
            var categories = _context.Categories;
            var brands = _context.Brands;
            return View(new ProductVM()
            {
                Product = product,
                Categories = categories,
                Brands = brands,
                ProductSubImages = _context.ProductSubImages.Where(p=>p.ProductId == id) , 
                ProductColors = _context.ProductColors.Where(p=>p.ProductId == id) , 
            }); 
        }
        [HttpPost]
        public IActionResult Update(Product product , IFormFile ImageFile, IEnumerable<IFormFile> SubImages, IEnumerable<string> Colors)
        {
            var productInDb = _context.Products.AsNoTracking().FirstOrDefault(b => b.Id == product.Id);


            if (ImageFile != null && ImageFile.Length > 0)
            {
                // insert 
                var fileName = Guid.NewGuid().ToString() + "-" + ImageFile.FileName;
      
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\products", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    ImageFile.CopyTo(stream);
                }
                product.MainImg = fileName;
                
                // delete 
                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\products", productInDb.MainImg);

                if (System.IO.File.Exists(oldFilePath)) 
                {
                    System.IO.File.Delete(oldFilePath); 
                }
            }
            else
            {
                product.MainImg = productInDb.MainImg; 
            }
            _context.Products.Update(product);
            _context.SaveChanges();

            if (SubImages != null && SubImages.Count() > 0)
            {
                // delete 
                var oldImages = _context.ProductSubImages.Where(p=>p.ProductId == product.Id);
                // delete from wwwroot 

                foreach(var item in oldImages)
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\products\\product_subImages", item.Img);

                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }
                // delete from DB 
                _context.ProductSubImages.RemoveRange(oldImages);
                _context.SaveChanges();

                // insert 
                foreach (var item in SubImages)
                {
                    var fileName = Guid.NewGuid().ToString() + "-" + item.FileName;
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\products\\product_subImages", fileName);
                    // insertion on wwwroot
                    using (var stream = System.IO.File.Create(filePath))
                    {
                        item.CopyTo(stream);
                    }
                    //insert  into DB
                    _context.ProductSubImages.Add(new ProductSubImage()
                    {
                        Img = fileName,
                        ProductId = product.Id
                    });
                }
                _context.SaveChanges();
            }
            if (Colors != null && Colors.Count() > 0)
            {
                var oldColors = _context.ProductColors.Where(p => p.ProductId == product.Id);
                _context.ProductColors.RemoveRange(oldColors); 
                foreach (var item in Colors)
                {
                    _context.ProductColors.Add(new ProductColor()
                    {
                        Color = item,
                        ProductId = product.Id
                    });
                }
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id )
        {
            var product = _context.Products.FirstOrDefault(c=>c.Id == id);
            if (product == null)
            {
                return RedirectToAction("NotfoundPage", "Home");
            }
            // delete 
            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\products\\", product.MainImg);

            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }
            // delete subImages
            // 
            var subImages = _context.ProductSubImages.Where(p=>p.ProductId == id );
            foreach(var item in subImages)
            {
                var oldSubImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\products\\product_subImages", item.Img);

                if (System.IO.File.Exists(oldSubImagePath))
                {
                    System.IO.File.Delete(oldSubImagePath);
                }
            }

            _context.Products.Remove(product);
            _context.SaveChanges(); 
            return RedirectToAction(nameof(Index));
        }

        public IActionResult DeleteSubImage(int productId , string img)
        {
            var productSubImage = _context.ProductSubImages.FirstOrDefault(p=>p.ProductId == productId && p.Img == img);

            _context.ProductSubImages.Remove(productSubImage);
            _context.SaveChanges();
            var oldSubImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\products\\product_subImages", productSubImage.Img);

            if (System.IO.File.Exists(oldSubImagePath))
            {
                System.IO.File.Delete(oldSubImagePath);
            }
            return RedirectToAction(nameof(Update), new { id = productSubImage.ProductId });
        }
    }
}
