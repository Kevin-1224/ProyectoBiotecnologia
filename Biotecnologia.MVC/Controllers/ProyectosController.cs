using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Zoologico.ApiConsumer;
using Zoologico.Modelos;

namespace Zoologico.MVC.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ProyectosController : Controller
    {
        // GET: Proyectos
        public IActionResult Index()
        {
            var result = Crud<Proyecto>.ReadAll();
            if (result != null && result.Success && result.Data != null)
            {
                return View(result.Data);
            }
            return View(new List<Proyecto>());
        }

        private void LoadPlantasMadres()
        {
            var pmResult = Crud<PlantaMadre>.ReadAll();
            var plantas = pmResult != null && pmResult.Success && pmResult.Data != null 
                            ? pmResult.Data 
                            : new List<PlantaMadre>();
            ViewBag.PlantasMadres = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(plantas, "Id", "CodigoAsignado");
        }

        // GET: Proyectos/Create
        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        // POST: Proyectos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Proyecto proyecto)
        {
            ModelState.Remove("PlantaMadre");
            ModelState.Remove("ProyectosUsuarios");
            ModelState.Remove("LotesCultivo");
            ModelState.Remove("Documentos");

            if (ModelState.IsValid)
            {
                var result = Crud<Proyecto>.Create(proyecto);
                if (result != null && result.Success)
                {
                    TempData["Success"] = "Proyecto creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, result?.Message ?? "Error al crear el proyecto.");
            }
            PopulateDropdowns();
            return View(proyecto);
        }

        // GET: Proyectos/Edit/5
        public IActionResult Edit(string id)
        {
            var result = Crud<Proyecto>.ReadById(id);
            if (result == null || !result.Success || result.Data == null)
            {
                return NotFound();
            }
            PopulateDropdowns();
            return View(result.Data);
        }

        // POST: Proyectos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string id, Proyecto proyecto)
        {
            if (id != proyecto.Id)
            {
                return NotFound();
            }

            ModelState.Remove("PlantaMadre");
            ModelState.Remove("ProyectosUsuarios");
            ModelState.Remove("LotesCultivo");
            ModelState.Remove("Documentos");

            if (ModelState.IsValid)
            {
                var result = Crud<Proyecto>.Update(id.ToString(), proyecto);
                if (result != null && result.Success)
                {
                    TempData["Success"] = "Proyecto actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, result?.Message ?? "Error al actualizar el proyecto.");
            }
            PopulateDropdowns();
            return View(proyecto);
        }

        // POST: Proyectos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string id)
        {
            var result = Crud<Proyecto>.Delete(id.ToString());
            if (result == null || !result.Success)
            {
                TempData["Error"] = result?.Message ?? "No se pudo eliminar el proyecto.";
            }
            else
            {
                TempData["Success"] = "Proyecto eliminado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void PopulateDropdowns()
        {
            var plantas = Crud<PlantaMadre>.ReadAll()?.Data ?? new List<PlantaMadre>();
            ViewBag.PlantasMadre = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(plantas, "Id", "CodigoAsignado");
        }
    }
}




