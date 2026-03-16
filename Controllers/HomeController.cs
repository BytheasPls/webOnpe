using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using webOnpe.Models;

namespace webOnpe.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }



        /* USADOS DE EJEMPLO: el controlador se encarga de manipular la muestra de vistas, 
         * como lo podemos ver con index y privacy, vistas que fueron generadas 
         * de manera predeterminada con el proyecto MVC.
        */
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ActasUbigeo()
        {
            return View();
        }

        public IActionResult ActasNumero()
        {
            return View();
        }

        public IActionResult Participacion()
        {
            return View();
        }

        public IActionResult ParticipacionTotal(string id)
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
