using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Zoologico.ApiConsumer;
using Zoologico.Modelos;
using Zoologico.MVC.Models;

namespace Zoologico.MVC.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Guest users cannot access the dashboard
            if (User.IsInRole("Invitado"))
            {
                return RedirectToAction("Index", "PlantasMadres");
            }

            // Fetch dashboard stats from API
            var especies = Crud<Especie>.ReadAll()?.Data ?? new List<Especie>();
            var mothers = Crud<PlantaMadre>.ReadAll()?.Data ?? new List<PlantaMadre>();
            var lotes = Crud<LoteCultivo>.ReadAll()?.Data ?? new List<LoteCultivo>();
            var proyectos = Crud<Proyecto>.ReadAll()?.Data ?? new List<Proyecto>();
            var logs = Crud<Bitacora>.ReadAll()?.Data ?? new List<Bitacora>();
            var muestras = Crud<Muestra>.ReadAll()?.Data ?? new List<Muestra>();

            ViewBag.TotalEspecies = especies.Count;
            ViewBag.TotalMothers = mothers.Count;
            ViewBag.TotalLotes = lotes.Count;
            ViewBag.TotalProyectos = proyectos.Count;
            ViewBag.RecentLogs = logs.Take(5).ToList();

            // Preparar eventos de calendario (próximos cambios de sustrato)
            var calendarEvents = muestras
                .Where(m => m.EstadoSalud != "Muerto")
                .Select(m => new
                {
                    id       = m.Id,
                    title    = m.CodigoMuestra,
                    sustrato = m.TipoSustrato,
                    estado   = m.EstadoSustrato,
                    loteId   = m.LoteCultivoId,
                    fechaProximoCambio = m.UltimoCambioSustrato.HasValue
                        ? m.UltimoCambioSustrato.Value.AddDays(14).ToString("yyyy-MM-dd")
                        : DateTime.UtcNow.ToString("yyyy-MM-dd"), // sin registro = hoy
                    dias = m.DiasDesdeUltimoCambioSustrato
                })
                .ToList();

            ViewBag.CalendarEventsJson = System.Text.Json.JsonSerializer.Serialize(calendarEvents);

            // Alertas urgentes para el modal de bienvenida
            var alertasUrgentes = muestras
                .Where(m => m.EstadoSustrato == "Vencido" && m.EstadoSalud != "Muerto")
                .Select(m => new
                {
                    id      = m.Id,
                    codigo  = m.CodigoMuestra,
                    sustrato = m.TipoSustrato,
                    loteId  = m.LoteCultivoId,
                    dias    = m.DiasDesdeUltimoCambioSustrato
                })
                .ToList();

            ViewBag.AlertasUrgentesJson = System.Text.Json.JsonSerializer.Serialize(alertasUrgentes);
            ViewBag.TotalAlertasUrgentes = alertasUrgentes.Count;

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




