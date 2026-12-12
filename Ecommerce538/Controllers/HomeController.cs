using Ecommerce538.Models;
using Ecommerce538.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Ecommerce538.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public ViewResult Welcome()
        {
            return View();
        }

        public ViewResult PersonalInfo()
        {
            var PersonsInDb = new List<Person>(){
                new Person(){Id = 1  , Name = "Ahmed" , Address = "Cairo" , Salary = 10000} ,
                new Person(){Id = 2  , Name = "Asmaa" , Address = "Alex" , Salary = 20000} ,
                new Person(){Id = 3  , Name = "Ali" , Address = "Giza" , Salary = 30000} ,
            };

            var count = PersonsInDb.Count(); 

            return View(new PersonVM
            {
                Persons = PersonsInDb,
                Count = count
            }); 
        }






        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
