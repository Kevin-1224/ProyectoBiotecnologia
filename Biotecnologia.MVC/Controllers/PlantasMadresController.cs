using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Zoologico.ApiConsumer;
using Zoologico.Modelos;

namespace Zoologico.MVC.Controllers
{
    [Authorize]
    public class PlantasMadresController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public PlantasMadresController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: PlantasMadres
        public IActionResult Index()
        {
            var result = Crud<PlantaMadre>.ReadAll();
            var list = result?.Data ?? new List<PlantaMadre>();
            return View(list);
        }

        // GET: PlantasMadres/Details/5
        public IActionResult Details(string id)
        {
            var result = Crud<PlantaMadre>.ReadById(id);
            if (result == null || !result.Success || result.Data == null)
            {
                return NotFound();
            }
            return View(result.Data);
        }

        // GET: PlantasMadres/Create
        [Authorize(Roles = "Administrador,Técnico")]
        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        // POST: PlantasMadres/Create
        [HttpPost]
        [Authorize(Roles = "Administrador,Técnico")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PlantaMadre plantaMadre, IFormFile? fotoUpload)
        {
            ModelState.Remove("UrlFotografia");
            ModelState.Remove("Especie");
            ModelState.Remove("Proyecto");
            ModelState.Remove("Usuario");
            ModelState.Remove("TipoExplante");
            ModelState.Remove("Origen");
            
            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return View(plantaMadre);
            }

            if (fotoUpload != null && fotoUpload.Length > 0)
            {
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "plantasmadres");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }
                var uniqueFileName = System.Guid.NewGuid().ToString() + "_" + fotoUpload.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await fotoUpload.CopyToAsync(fileStream);
                }
                plantaMadre.UrlFotografia = "/images/plantasmadres/" + uniqueFileName;
            }

            var result = Crud<PlantaMadre>.Create(plantaMadre);
            if (result != null && result.Success)
            {
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, result?.Message ?? "Error al guardar la planta madre.");
            PopulateDropdowns();
            return View(plantaMadre);
        }

        // GET: PlantasMadres/Edit/5
        [Authorize(Roles = "Administrador,Técnico")]
        public IActionResult Edit(string id)
        {
            var result = Crud<PlantaMadre>.ReadById(id);
            if (result == null || !result.Success || result.Data == null)
            {
                return NotFound();
            }
            PopulateDropdowns();
            return View(result.Data);
        }

        // POST: PlantasMadres/Edit/5
        [HttpPost]
        [Authorize(Roles = "Administrador,Técnico")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, PlantaMadre plantaMadre, IFormFile? fotoUpload)
        {
            if (id != plantaMadre.Id)
            {
                return BadRequest();
            }

            ModelState.Remove("UrlFotografia");
            ModelState.Remove("Especie");
            ModelState.Remove("Proyecto");
            ModelState.Remove("Usuario");
            ModelState.Remove("TipoExplante");
            ModelState.Remove("Origen");

            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return View(plantaMadre);
            }

            if (fotoUpload != null && fotoUpload.Length > 0)
            {
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "plantasmadres");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }
                var uniqueFileName = System.Guid.NewGuid().ToString() + "_" + fotoUpload.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await fotoUpload.CopyToAsync(fileStream);
                }
                plantaMadre.UrlFotografia = "/images/plantasmadres/" + uniqueFileName;
            }

            var result = Crud<PlantaMadre>.Update(id.ToString(), plantaMadre);
            if (result != null && result.Success)
            {
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, result?.Message ?? "Error al actualizar la planta madre.");
            PopulateDropdowns();
            return View(plantaMadre);
        }

        // POST: PlantasMadres/Delete/5
        [HttpPost]
        [Authorize(Roles = "Administrador,Técnico")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string id)
        {
            var result = Crud<PlantaMadre>.Delete(id.ToString());
            return RedirectToAction(nameof(Index));
        }

        private void PopulateDropdowns()
        {
            var proyectos = Crud<Proyecto>.ReadAll()?.Data ?? new List<Proyecto>();
            var dominios = Crud<Dominio>.ReadAll()?.Data ?? new List<Dominio>();
            var usuarios = Crud<Usuario>.ReadAll()?.Data ?? new List<Usuario>();

            ViewBag.Proyectos = new SelectList(proyectos, "Id", "NombreProyecto");
            ViewBag.Dominios = new SelectList(dominios, "Id", "NombreDominio");
            ViewBag.Usuarios = new SelectList(usuarios, "Id", "Nombres");
        }

        // ─── AJAX: Taxonomía en cascada ───────────────────────────────────────────

        [HttpGet]
        public IActionResult GetReinosByDominio(string dominioId)
        {
            var list = Crud<Reino>.ReadAll()?.Data?.Where(r => r.DominioId == dominioId)
                       .Select(r => new { r.Id, r.NombreReino }) ?? Enumerable.Empty<object>();
            return Json(list);
        }

        [HttpGet]
        public IActionResult GetFilosByReino(string reinoId)
        {
            var list = Crud<Filo>.ReadAll()?.Data?.Where(f => f.ReinoId == reinoId)
                       .Select(f => new { f.Id, f.NombreFilo }) ?? Enumerable.Empty<object>();
            return Json(list);
        }

        [HttpGet]
        public IActionResult GetClasesByFilo(string filoId)
        {
            var list = Crud<Clase>.ReadAll()?.Data?.Where(c => c.FiloId == filoId)
                       .Select(c => new { c.Id, c.NombreClase }) ?? Enumerable.Empty<object>();
            return Json(list);
        }

        [HttpGet]
        public IActionResult GetOrdenesByClase(string claseId)
        {
            var list = Crud<Orden>.ReadAll()?.Data?.Where(o => o.ClaseId == claseId)
                       .Select(o => new { o.Id, o.NombreOrden }) ?? Enumerable.Empty<object>();
            return Json(list);
        }

        [HttpGet]
        public IActionResult GetFamiliasByOrden(string ordenId)
        {
            var list = Crud<Familia>.ReadAll()?.Data?.Where(f => f.OrdenId == ordenId)
                       .Select(f => new { f.Id, f.NombreFamilia }) ?? Enumerable.Empty<object>();
            return Json(list);
        }

        [HttpGet]
        public IActionResult GetGenerosByFamilia(string familiaId)
        {
            var list = Crud<Genero>.ReadAll()?.Data?.Where(g => g.FamiliaId == familiaId)
                       .Select(g => new { g.Id, g.NombreGenero }) ?? Enumerable.Empty<object>();
            return Json(list);
        }

        [HttpGet]
        public IActionResult GetEspeciesByGenero(string generoId)
        {
            var list = Crud<Especie>.ReadAll()?.Data?.Where(e => e.GeneroId == generoId)
                       .Select(e => new { e.Id, e.NombreCientifico, e.NombreComun }) ?? Enumerable.Empty<object>();
            return Json(list);
        }
    }
}




