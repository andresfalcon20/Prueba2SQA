using Microsoft.AspNetCore.Mvc;
using Prueba2.Models;
using Prueba2.Services;
using System.Diagnostics;
using static Prueba2.Services.Service;

namespace Prueba2.Controllers
{
    public class HomeController : Controller
    {
        private readonly Service _f1Service;

        public HomeController(Service f1Service)
        {
            _f1Service = f1Service;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 15; 
            var allDrivers = await _f1Service.GetDriversAsync();

            var driversOnPage = allDrivers
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)allDrivers.Count / pageSize);

            return View(driversOnPage);
        }

        public async Task<IActionResult> Details(string id)
        {
            var allDrivers = await _f1Service.GetDriversAsync();
            var driver = allDrivers.FirstOrDefault(d => d.DriverId == id);

            if (driver == null)
            {
                return NotFound();
            }

            return View(driver);
        }
    }
}
