using System.Diagnostics;
using AspCorewebAppMVC.Models;
using Microsoft.AspNetCore.Mvc;
using AspCorewebAppMVC.Data;

namespace AspCorewebAppMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
            public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.TotalStudents = _context.Students.Count();
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
