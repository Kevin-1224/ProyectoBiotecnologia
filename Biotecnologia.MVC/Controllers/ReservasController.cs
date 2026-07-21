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
    public class ReservasController : Controller
    {
        // GET: Reservas
        public IActionResult Index()
        {
            var result = Crud<ReservaEquipo>.ReadAll();
            var list = result?.Data ?? new List<ReservaEquipo>();
            
            // Order by date descending by default
            return View(list.OrderByDescending(r => r.FechaInicio).ToList());
        }

        // GET: Reservas/Create
        public IActionResult Create()
        {
            PopulateDropdowns();
            return View(new ReservaEquipo { FechaInicio = DateTime.Now, FechaFin = DateTime.Now.AddHours(2) });
        }

        // POST: Reservas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ReservaEquipo reserva)
        {
            // Set user id automatically
            reserva.IdUsuario = GetCurrentUserId();

            ModelState.Remove("Equipo");
            ModelState.Remove("Usuario");
            ModelState.Remove("IdUsuario");

            if (ModelState.IsValid)
            {
                var result = Crud<ReservaEquipo>.Create(reserva);
                if (result != null && result.Success)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, result?.Message ?? "Error al crear reserva");
            }
            
            PopulateDropdowns();
            return View(reserva);
        }

        // GET: Reservas/Edit/5
        public IActionResult Edit(string id)
        {
            var result = Crud<ReservaEquipo>.ReadById(id);
            if (result == null || !result.Success || result.Data == null)
            {
                return NotFound();
            }

            // Only allow edit if it's an admin
            if (!User.IsInRole("Administrador"))
            {
                return Forbid();
            }

            PopulateDropdowns();
            return View(result.Data);
        }

        // POST: Reservas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string id, ReservaEquipo reserva)
        {
            if (id != reserva.Id) return BadRequest();

            ModelState.Remove("Equipo");
            ModelState.Remove("Usuario");
            ModelState.Remove("IdUsuario");

            if (ModelState.IsValid)
            {
                var existing = Crud<ReservaEquipo>.ReadById(id);
                if (existing?.Data == null) return NotFound();

                if (!User.IsInRole("Administrador"))
                {
                    return Forbid();
                }

                // Preserve original User ID
                reserva.IdUsuario = existing.Data.IdUsuario;

                var result = Crud<ReservaEquipo>.Update(id, reserva);
                if (result != null && result.Success)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, result?.Message ?? "Error al actualizar reserva");
            }

            PopulateDropdowns();
            return View(reserva);
        }

        // POST: Reservas/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string id)
        {
            var existing = Crud<ReservaEquipo>.ReadById(id);
            if (existing?.Data != null)
            {
                if (User.IsInRole("Administrador"))
                {
                    Crud<ReservaEquipo>.Delete(id);
                }
            }
            return RedirectToAction(nameof(Index));
        }

        private void PopulateDropdowns()
        {
            var equiposResult = Crud<Equipo>.ReadAll();
            var equipos = equiposResult?.Data ?? new List<Equipo>();
            ViewBag.Equipos = new SelectList(equipos, "Id", "Nombre");
        }

        private string? GetCurrentUserId()
        {
            var email = User.Identity?.Name;
            if (string.IsNullOrEmpty(email)) return null;

            var usuariosResult = Crud<Usuario>.ReadAll();
            if (usuariosResult != null && usuariosResult.Success && usuariosResult.Data != null)
            {
                var user = usuariosResult.Data.FirstOrDefault(u => u.Email == email);
                if (user != null) return user.Id;
            }
            return null;
        }
    }
}




