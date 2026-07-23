using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Zoologico.ApiConsumer;
using Zoologico.Modelos;

namespace Zoologico.MVC.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class TaxonomiaController : Controller
    {
        private static readonly string UrlBase = "http://localhost:5051/api/";

        // ─── Página principal: listado de especies con jerarquía completa ───────

        public IActionResult Index()
        {
            var dominios = Crud<Dominio>.ReadAll()?.Data ?? new List<Dominio>();
            var reinos   = Crud<Reino>.ReadAll()?.Data   ?? new List<Reino>();
            var filos    = Crud<Filo>.ReadAll()?.Data    ?? new List<Filo>();
            var clases   = Crud<Clase>.ReadAll()?.Data   ?? new List<Clase>();
            var ordenes  = Crud<Orden>.ReadAll()?.Data   ?? new List<Orden>();
            var familias = Crud<Familia>.ReadAll()?.Data ?? new List<Familia>();
            var generos  = Crud<Genero>.ReadAll()?.Data  ?? new List<Genero>();
            var especies = Crud<Especie>.ReadAll()?.Data ?? new List<Especie>();

            ViewBag.Dominios = dominios;
            ViewBag.Reinos   = reinos;
            ViewBag.Filos    = filos;
            ViewBag.Clases   = clases;
            ViewBag.Ordenes  = ordenes;
            ViewBag.Familias = familias;
            ViewBag.Generos  = generos;
            ViewBag.Especies = especies;

            return View();
        }

        // ─── GET: Taxonomia/Create ───────────────────────────────────────────────

        public IActionResult Create()
        {
            CargarDominiosYReinos();
            return View();
        }

        // ─── POST: Taxonomia/Create ──────────────────────────────────────────────

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TaxonomiaCreateViewModel vm)
        {
            // Dominio y Reino son fijos, no los validamos ni modificamos
            ModelState.Remove("DominioId");
            ModelState.Remove("ReinoId");

            if (!ModelState.IsValid)
            {
                CargarDominiosYReinos();
                return View(vm);
            }

            try
            {
                // 1. Obtener o crear Filo
                string filoId = ObtenerOCrearFilo(vm.ReinoId, vm.NombreFilo);
                if (filoId == null)
                {
                    ModelState.AddModelError("NombreFilo", "No se pudo crear el Filo.");
                    CargarDominiosYReinos();
                    return View(vm);
                }

                // 2. Obtener o crear Clase
                string claseId = ObtenerOCrearClase(filoId, vm.NombreClase);
                if (claseId == null)
                {
                    ModelState.AddModelError("NombreClase", "No se pudo crear la Clase.");
                    CargarDominiosYReinos();
                    return View(vm);
                }

                // 3. Obtener o crear Orden
                string ordenId = ObtenerOCrearOrden(claseId, vm.NombreOrden);
                if (ordenId == null)
                {
                    ModelState.AddModelError("NombreOrden", "No se pudo crear el Orden.");
                    CargarDominiosYReinos();
                    return View(vm);
                }

                // 4. Obtener o crear Familia
                string familiaId = ObtenerOCrearFamilia(ordenId, vm.NombreFamilia);
                if (familiaId == null)
                {
                    ModelState.AddModelError("NombreFamilia", "No se pudo crear la Familia.");
                    CargarDominiosYReinos();
                    return View(vm);
                }

                // 5. Obtener o crear Género
                string generoId = ObtenerOCrearGenero(familiaId, vm.NombreGenero);
                if (generoId == null)
                {
                    ModelState.AddModelError("NombreGenero", "No se pudo crear el Género.");
                    CargarDominiosYReinos();
                    return View(vm);
                }

                // 6. Crear Especie
                var especie = new Especie
                {
                    Id              = Guid.NewGuid().ToString(),
                    GeneroId        = generoId,
                    NombreCientifico = vm.NombreCientifico,
                    NombreComun     = vm.NombreComun,
                    Descripcion     = vm.Descripcion ?? string.Empty
                };

                var result = Crud<Especie>.Create(especie);
                if (result != null && result.Success)
                {
                    TempData["Success"] = $"Taxonomía creada correctamente. Especie: {vm.NombreCientifico}";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, result?.Message ?? "Error al guardar la especie.");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error inesperado: " + ex.Message);
            }

            CargarDominiosYReinos();
            return View(vm);
        }

        // ─── AJAX: Reinos por Dominio (para el selector de Reino) ───────────────

        [HttpGet]
        public IActionResult GetReinosByDominio(string dominioId)
        {
            var reinos = Crud<Reino>.ReadAll()?.Data?
                .Where(r => r.DominioId == dominioId)
                .Select(r => new { id = r.Id, nombre = r.NombreReino })
                ?? Enumerable.Empty<object>();
            return Json(reinos);
        }

        // ─── AJAX: Filos existentes por Reino (sugerencias) ─────────────────────

        [HttpGet]
        public IActionResult GetFilosByReino(string reinoId)
        {
            var filos = Crud<Filo>.ReadAll()?.Data?
                .Where(f => f.ReinoId == reinoId)
                .Select(f => new { id = f.Id, nombre = f.NombreFilo })
                ?? Enumerable.Empty<object>();
            return Json(filos);
        }

        // ─── AJAX: Clases existentes por Filo (sugerencias) ─────────────────────

        [HttpGet]
        public IActionResult GetClasesByFilo(string filoId)
        {
            var clases = Crud<Clase>.ReadAll()?.Data?
                .Where(c => c.FiloId == filoId)
                .Select(c => new { id = c.Id, nombre = c.NombreClase })
                ?? Enumerable.Empty<object>();
            return Json(clases);
        }

        // ─── AJAX: Ordenes existentes por Clase (sugerencias) ───────────────────

        [HttpGet]
        public IActionResult GetOrdenesByClase(string claseId)
        {
            var ordenes = Crud<Orden>.ReadAll()?.Data?
                .Where(o => o.ClaseId == claseId)
                .Select(o => new { id = o.Id, nombre = o.NombreOrden })
                ?? Enumerable.Empty<object>();
            return Json(ordenes);
        }

        // ─── AJAX: Familias existentes por Orden (sugerencias) ──────────────────

        [HttpGet]
        public IActionResult GetFamiliasByOrden(string ordenId)
        {
            var familias = Crud<Familia>.ReadAll()?.Data?
                .Where(f => f.OrdenId == ordenId)
                .Select(f => new { id = f.Id, nombre = f.NombreFamilia })
                ?? Enumerable.Empty<object>();
            return Json(familias);
        }

        // ─── AJAX: Géneros existentes por Familia (sugerencias) ─────────────────

        [HttpGet]
        public IActionResult GetGenerosByFamilia(string familiaId)
        {
            var generos = Crud<Genero>.ReadAll()?.Data?
                .Where(g => g.FamiliaId == familiaId)
                .Select(g => new { id = g.Id, nombre = g.NombreGenero })
                ?? Enumerable.Empty<object>();
            return Json(generos);
        }

        // ─── Helpers privados ────────────────────────────────────────────────────

        private void CargarDominiosYReinos()
        {
            var dominios = Crud<Dominio>.ReadAll()?.Data ?? new List<Dominio>();
            var reinos   = Crud<Reino>.ReadAll()?.Data   ?? new List<Reino>();
            ViewBag.Dominios = new SelectList(dominios, "Id", "NombreDominio");
            ViewBag.Reinos   = reinos; // se filtra por JS según dominio seleccionado
        }

        private string ObtenerOCrearFilo(string reinoId, string nombreFilo)
        {
            // Buscar si ya existe uno con ese nombre y reino
            var existente = Crud<Filo>.ReadAll()?.Data?
                .FirstOrDefault(f => f.ReinoId == reinoId &&
                                     string.Equals(f.NombreFilo, nombreFilo, StringComparison.OrdinalIgnoreCase));
            if (existente != null) return existente.Id;

            var nuevo = new Filo { Id = Guid.NewGuid().ToString(), ReinoId = reinoId, NombreFilo = nombreFilo };
            var res = PostTaxonomia("filos", nuevo);
            return res ? nuevo.Id : null;
        }

        private string ObtenerOCrearClase(string filoId, string nombreClase)
        {
            var existente = Crud<Clase>.ReadAll()?.Data?
                .FirstOrDefault(c => c.FiloId == filoId &&
                                     string.Equals(c.NombreClase, nombreClase, StringComparison.OrdinalIgnoreCase));
            if (existente != null) return existente.Id;

            var nuevo = new Clase { Id = Guid.NewGuid().ToString(), FiloId = filoId, NombreClase = nombreClase };
            var res = PostTaxonomia("clases", nuevo);
            return res ? nuevo.Id : null;
        }

        private string ObtenerOCrearOrden(string claseId, string nombreOrden)
        {
            var existente = Crud<Orden>.ReadAll()?.Data?
                .FirstOrDefault(o => o.ClaseId == claseId &&
                                     string.Equals(o.NombreOrden, nombreOrden, StringComparison.OrdinalIgnoreCase));
            if (existente != null) return existente.Id;

            var nuevo = new Orden { Id = Guid.NewGuid().ToString(), ClaseId = claseId, NombreOrden = nombreOrden };
            var res = PostTaxonomia("ordenes", nuevo);
            return res ? nuevo.Id : null;
        }

        private string ObtenerOCrearFamilia(string ordenId, string nombreFamilia)
        {
            var existente = Crud<Familia>.ReadAll()?.Data?
                .FirstOrDefault(f => f.OrdenId == ordenId &&
                                     string.Equals(f.NombreFamilia, nombreFamilia, StringComparison.OrdinalIgnoreCase));
            if (existente != null) return existente.Id;

            var nuevo = new Familia { Id = Guid.NewGuid().ToString(), OrdenId = ordenId, NombreFamilia = nombreFamilia };
            var res = PostTaxonomia("familias", nuevo);
            return res ? nuevo.Id : null;
        }

        private string ObtenerOCrearGenero(string familiaId, string nombreGenero)
        {
            var existente = Crud<Genero>.ReadAll()?.Data?
                .FirstOrDefault(g => g.FamiliaId == familiaId &&
                                     string.Equals(g.NombreGenero, nombreGenero, StringComparison.OrdinalIgnoreCase));
            if (existente != null) return existente.Id;

            var nuevo = new Genero { Id = Guid.NewGuid().ToString(), FamiliaId = familiaId, NombreGenero = nombreGenero };
            var res = PostTaxonomia("generos", nuevo);
            return res ? nuevo.Id : null;
        }

        private bool PostTaxonomia<T>(string endpoint, T data)
        {
            try
            {
                using var client = new HttpClient();
                var json    = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp    = client.PostAsync($"{UrlBase}Taxonomia/{endpoint}", content).Result;
                return resp.IsSuccessStatusCode;
            }
            catch { return false; }
        }
    }

    // ─── ViewModel ──────────────────────────────────────────────────────────────

    public class TaxonomiaCreateViewModel
    {
        // Dominio y Reino son de sólo lectura en el formulario
        public string DominioId  { get; set; } = string.Empty;
        public string ReinoId    { get; set; } = string.Empty;

        // Niveles editables: el admin los escribe (o elige de sugerencias)
        public string NombreFilo     { get; set; } = string.Empty;
        public string NombreClase    { get; set; } = string.Empty;
        public string NombreOrden    { get; set; } = string.Empty;
        public string NombreFamilia  { get; set; } = string.Empty;
        public string NombreGenero   { get; set; } = string.Empty;

        // Datos de la Especie
        public string NombreCientifico { get; set; } = string.Empty;
        public string NombreComun      { get; set; } = string.Empty;
        public string? Descripcion     { get; set; }
    }
}
