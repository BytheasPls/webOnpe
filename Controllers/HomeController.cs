using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using webOnpe.Data;
using webOnpe.Models;

namespace webOnpe.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        ParticipacionData participacionData = new ParticipacionData();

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

        public IActionResult ActasNumero(string nroMesa)
        {
            if (string.IsNullOrEmpty(nroMesa))
            {
                return View();
            }
            var data = new ActasData();
            var modelo = data.GetGrupoVotacion(nroMesa);

            if (modelo == null)
            {
                ViewBag.Error = "EL NÚMERO DE MESA QUE HA INGRESADO NO EXISTE";
                return View();
            }
            return View(modelo);
        }

        public IActionResult Participacion()
        {
            var modelo = participacionData.ObtenerResumenGeneral();
            return View(modelo);
        }

        public IActionResult ParticipacionTotal(string id)
        {
            int inicio = (id == "Extranjero") ? 26 : 1;
            int fin = (id == "Extranjero") ? 99 : 25;
            var modelo = participacionData.ListarVotos(inicio, fin);

            ViewBag.Ambito = id;
            return View(modelo);
        }

        public IActionResult ParticipacionDetalle(string ambito, string dpto, string prov, string dist)
        {
            List<ParticipacionDTO> modelo = new List<ParticipacionDTO>();
            if (string.IsNullOrEmpty(ambito)) ambito = "Nacional";
            ViewBag.Ambito = ambito;
            ViewBag.EsNivelFinal = false;
            if (!string.IsNullOrEmpty(dist))
            {
                var datosDistrito = participacionData.ObtenerVotosPorCiudad(dist);
                if (datosDistrito != null)
                {
                    ViewBag.Dpto = dpto;
                    ViewBag.Prov = prov;
                    ViewBag.Dist = dist;
                    ViewBag.EsNivelFinal = true; // Flag para que la vista oculte la tabla
                    ViewBag.TituloTabla = (ambito == "Extranjero") ? "CIUDAD" : "DISTRITO";

                    // Ruta de navegación detallada
                    ViewBag.Ruta = $"Ámbito: {ambito} > {(ambito == "Extranjero" ? "Continente" : "Departamento")}: {dpto} > {(ambito == "Extranjero" ? "País" : "Provincia")}: {prov} > {(ambito == "Extranjero" ? "Ciudad" : "Distrito")}: {dist}";

                    modelo.Add(datosDistrito);
                }
            }
            else if (!string.IsNullOrEmpty(prov))
            {
                ViewBag.Dpto = dpto;
                ViewBag.Prov = prov;
                modelo = participacionData.ListarVotosProvincia(prov);
                ViewBag.TituloTabla = (ambito == "Extranjero") ? "CIUDAD" : "DISTRITO";
                ViewBag.Ruta = $"Ámbito: {ambito} > {(ambito == "Extranjero" ? "Continente" : "Departamento")}: {dpto} > {(ambito == "Extranjero" ? "País" : "Provincia")}: {prov}";
            }
            else if (!string.IsNullOrEmpty(dpto))
            {
                ViewBag.Dpto = dpto;
                modelo = participacionData.ListarVotosDepartamento(dpto);
                ViewBag.TituloTabla = (ambito == "Extranjero") ? "PAÍS" : "PROVINCIA";
                ViewBag.Ruta = $"Ámbito: {ambito} > {(ambito == "Extranjero" ? "Continente" : "Departamento")}: {dpto}";
            }
            else
            {
                if (ambito == "Extranjero")
                {
                    modelo = participacionData.GetParticipacionExtranjero();
                    ViewBag.TituloTabla = "CONTINENTE";
                }
                else
                {
                    modelo = participacionData.GetParticipacionNacional();
                    ViewBag.TituloTabla = "DEPARTAMENTO";
                }
                ViewBag.Ruta = $"Ámbito: {ambito}";
            }

            if (modelo != null && modelo.Any())
            {
                long sumEH = modelo.Sum(x => (long)(x.ElectoresHabiles ?? 0));
                long sumPT = modelo.Sum(x => (long)(x.ParticipacionTotal ?? 0));
                long sumAT = modelo.Sum(x => (long)(x.AusentismoTotal ?? 0));

                ViewBag.TotalPT = sumPT.ToString("N0");
                ViewBag.TotalAT = sumAT.ToString("N0");
                ViewBag.TotalEH = sumEH.ToString("N0");
                if (sumEH > 0)
                {
                    ViewBag.PorcPT = ((double)sumPT * 100 / sumEH).ToString("F3") + " %";
                    ViewBag.PorcAT = ((double)sumAT * 100 / sumEH).ToString("F3") + " %";
                }
                else
                {
                    ViewBag.PorcPT = "0.000 %";
                    ViewBag.PorcAT = "0.000 %";
                }
            }
            else
            {
                // Valores por defecto si la lista está vacía
                ViewBag.TotalPT = "0"; ViewBag.TotalAT = "0"; ViewBag.TotalEH = "0";
                ViewBag.PorcPT = "0.000 %"; ViewBag.PorcAT = "0.000 %";
            }
            return View("ParticipacionTotal", modelo);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
