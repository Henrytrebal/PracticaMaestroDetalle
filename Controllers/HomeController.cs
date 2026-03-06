using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Practica2MaestroDetalle.Models;

namespace Practica2MaestroDetalle.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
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
//Scaffold-DbContext "Server=(localdb)\MSSQLLocalDB;Database=GestorPaciente;Trusted_Connection=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models