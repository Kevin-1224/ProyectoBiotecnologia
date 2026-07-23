using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using Zoologico.ApiConsumer;
using Zoologico.Modelos;

namespace Zoologico.MVC.Controllers
{
    [Authorize]
    public class LotesCultivoController : Controller
    {
        // Helper to get current user ID
        private string? GetCurrentUserId()
        {
            var email = User.Identity?.Name;
            if (string.IsNullOrEmpty(email)) return null;
            var users = Crud<Usuario>.ReadAll()?.Data;
            return users?.FirstOrDefault(u => u.Email == email)?.Id;
        }

        // GET: LotesCultivo
        public IActionResult Index()
        {
            var result = Crud<LoteCultivo>.ReadAll();
            var list = result?.Data ?? new List<LoteCultivo>();

            if (User.IsInRole("Tesista"))
            {
                var currentUserId = GetCurrentUserId();
                list = list.Where(l => l.UsuarioId == currentUserId).ToList();
            }

            return View(list);
        }

        // GET: LotesCultivo/Details/5
        public IActionResult Details(string id)
        {
            var result = Crud<LoteCultivo>.ReadById(id);
            if (result == null || !result.Success || result.Data == null)
            {
                return NotFound();
            }

            var lote = result.Data;
            if (User.IsInRole("Tesista") && lote.UsuarioId != GetCurrentUserId())
            {
                return Forbid();
            }

            return View(lote);
        }

        // GET: LotesCultivo/Create
        [Authorize(Roles = "Administrador,Técnico")]
        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        // POST: LotesCultivo/Create
        [HttpPost]
        [Authorize(Roles = "Administrador,Técnico")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(LoteCultivo loteCultivo)
        {
            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return View(loteCultivo);
            }

            loteCultivo.FechaSiembra = DateTime.SpecifyKind(loteCultivo.FechaSiembra, DateTimeKind.Utc);
            var result = Crud<LoteCultivo>.Create(loteCultivo);
            if (result != null && result.Success)
            {
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, result?.Message ?? "Error al guardar el lote.");
            PopulateDropdowns();
            return View(loteCultivo);
        }

        // GET: LotesCultivo/Edit/5
        [Authorize(Roles = "Administrador,Técnico,Tesista")]
        public IActionResult Edit(string id)
        {
            var result = Crud<LoteCultivo>.ReadById(id);
            if (result == null || !result.Success || result.Data == null)
            {
                return NotFound();
            }

            var lote = result.Data;
            if (User.IsInRole("Tesista") && lote.UsuarioId != GetCurrentUserId())
            {
                return Forbid();
            }

            PopulateDropdowns(lote.UsuarioId);
            return View(lote);
        }

        // POST: LotesCultivo/Edit/5
        [HttpPost]
        [Authorize(Roles = "Administrador,Técnico,Tesista")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string id, LoteCultivo loteCultivo)
        {
            if (id != loteCultivo.Id)
            {
                return BadRequest();
            }

            var originalLote = Crud<LoteCultivo>.ReadById(id)?.Data;
            if (originalLote == null) return NotFound();

            if (User.IsInRole("Tesista") && originalLote.UsuarioId != GetCurrentUserId())
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                PopulateDropdowns(loteCultivo.UsuarioId);
                return View(loteCultivo);
            }

            // Tesista can't change the assigned user, force it to remain the same
            if (User.IsInRole("Tesista"))
            {
                loteCultivo.UsuarioId = originalLote.UsuarioId;
            }

            loteCultivo.FechaSiembra = DateTime.SpecifyKind(loteCultivo.FechaSiembra, DateTimeKind.Utc);
            var result = Crud<LoteCultivo>.Update(id.ToString(), loteCultivo);
            if (result != null && result.Success)
            {
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, result?.Message ?? "Error al actualizar el lote.");
            PopulateDropdowns(loteCultivo.UsuarioId);
            return View(loteCultivo);
        }

        // POST: LotesCultivo/Delete/5
        [HttpPost]
        [Authorize(Roles = "Administrador,Técnico")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string id)
        {
            var result = Crud<LoteCultivo>.Delete(id.ToString());
            if (result != null && result.Success)
            {
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index)); // Or show error
        }

        private void PopulateDropdowns(string? selectedUserId = null)
        {
            var plantas = Crud<PlantaMadre>.ReadAll()?.Data ?? new List<PlantaMadre>();
            ViewBag.PlantasMadre = new SelectList(plantas, "Id", "CodigoAsignado");

            var proyectos = Crud<Proyecto>.ReadAll()?.Data ?? new List<Proyecto>();
            ViewBag.Proyectos = new SelectList(proyectos, "Id", "NombreProyecto");

            var medios = Crud<MedioCultivo>.ReadAll()?.Data ?? new List<MedioCultivo>();
            ViewBag.MediosCultivo = new SelectList(medios, "Id", "Siglas");

            var ubicaciones = Crud<UbicacionFisica>.ReadAll()?.Data ?? new List<UbicacionFisica>();
            ViewBag.Ubicaciones = new SelectList(ubicaciones, "Id", "NombreCuerpo");
            ViewBag.UbicacionesData = ubicaciones; // Lista completa para el selector en cascada del Edit

            var fases = Crud<FaseCultivo>.ReadAll()?.Data ?? new List<FaseCultivo>();
            ViewBag.Fases = new SelectList(fases, "Id", "NombreFase");

            var tipos = Crud<TipoCultivo>.ReadAll()?.Data ?? new List<TipoCultivo>();
            ViewBag.Tipos = new SelectList(tipos, "Id", "NombreTipo");

            var usuarios = Crud<Usuario>.ReadAll()?.Data?.Where(u => u.Rol?.NombreRol == "Tesista" || u.Rol?.NombreRol == "Administrador").ToList() ?? new List<Usuario>();
            ViewBag.Usuarios = new SelectList(usuarios.Select(u => new { Id = u.Id, Nombre = $"{u.Nombres} {u.Apellidos}" }), "Id", "Nombre", selectedUserId);
        }

        // GET: LotesCultivo/MapaUbicaciones
        public IActionResult MapaUbicaciones()
        {
            var lotes = Crud<LoteCultivo>.ReadAll()?.Data ?? new List<LoteCultivo>();
            var ubicaciones = Crud<UbicacionFisica>.ReadAll()?.Data ?? new List<UbicacionFisica>();

            ViewBag.Ubicaciones = ubicaciones;
            ViewBag.Lotes = lotes;

            return View();
        }
    }
}




