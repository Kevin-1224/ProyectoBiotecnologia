using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Zoologico.ApiConsumer;
using Zoologico.Modelos;

namespace Zoologico.MVC.Controllers
{
    [Authorize(Roles = "Administrador,Técnico,Tesista")]
    public class MuestrasController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MuestrasController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        private string? GetCurrentUserId()
        {
            var email = User.Identity?.Name;
            if (string.IsNullOrEmpty(email)) return null;
            var users = Crud<Usuario>.ReadAll()?.Data;
            return users?.FirstOrDefault(u => u.Email == email)?.Id;
        }

        // GET: Muestras/Edit/5
        public IActionResult Edit(string id)
        {
            var result = Crud<Muestra>.ReadById(id);
            if (result == null || !result.Success || result.Data == null)
            {
                return NotFound();
            }

            var muestra = result.Data;
            
            // Authorization check
            if (User.IsInRole("Tesista"))
            {
                var loteResult = Crud<LoteCultivo>.ReadById(muestra.LoteCultivoId);
                if (loteResult?.Data?.UsuarioId != GetCurrentUserId())
                {
                    return Forbid();
                }
            }

            return View(muestra);
        }

        // POST: Muestras/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Muestra muestra, IFormFile? fotoUpload, bool cambioSustrato = false)
        {
            if (id != muestra.Id)
            {
                return BadRequest();
            }

            var originalResult = Crud<Muestra>.ReadById(id);
            if (originalResult == null || !originalResult.Success || originalResult.Data == null)
            {
                return NotFound();
            }
            var originalMuestra = originalResult.Data;

            // Authorization check
            if (User.IsInRole("Tesista"))
            {
                var loteResult = Crud<LoteCultivo>.ReadById(muestra.LoteCultivoId);
                if (loteResult?.Data?.UsuarioId != GetCurrentUserId())
                {
                    return Forbid();
                }
            }

            ModelState.Remove("LoteCultivo");
            ModelState.Remove("TipoSustrato");
            ModelState.Remove("UrlFotografia");
            ModelState.Remove("Observaciones");

            bool tipoSustratoModificado = originalMuestra.TipoSustrato != muestra.TipoSustrato;
            bool isCambioSustratoChecked = cambioSustrato || Request.Form["cambioSustrato"].ToString().Contains("true");

            if (ModelState.IsValid)
            {
                originalMuestra.EstadoBiologico = muestra.EstadoBiologico;
                originalMuestra.EstadoSalud = muestra.EstadoSalud;
                originalMuestra.Observaciones = muestra.Observaciones;
                originalMuestra.TipoSustrato = muestra.TipoSustrato;

                // Registrar cambio de sustrato si se marcó el checkbox o si cambió el tipo de sustrato
                if (isCambioSustratoChecked || tipoSustratoModificado)
                {
                    originalMuestra.UltimoCambioSustrato = DateTime.UtcNow;
                }

                if (fotoUpload != null && fotoUpload.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "muestras");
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
                    originalMuestra.UrlFotografia = "/images/muestras/" + uniqueFileName;
                }
                else
                {
                    originalMuestra.UrlFotografia = muestra.UrlFotografia ?? originalMuestra.UrlFotografia ?? string.Empty;
                }

                var result = Crud<Muestra>.Update(id.ToString(), originalMuestra);
                if (result != null && result.Success)
                {
                    return RedirectToAction("Details", "LotesCultivo", new { id = muestra.LoteCultivoId });
                }
                ModelState.AddModelError(string.Empty, result?.Message ?? "Error al actualizar la muestra.");
            }

            // Restore submitted values to originalMuestra in case we need to return the view
            originalMuestra.EstadoBiologico = muestra.EstadoBiologico ?? originalMuestra.EstadoBiologico;
            originalMuestra.EstadoSalud = muestra.EstadoSalud ?? originalMuestra.EstadoSalud;
            originalMuestra.Observaciones = muestra.Observaciones ?? originalMuestra.Observaciones;
            originalMuestra.TipoSustrato = muestra.TipoSustrato ?? originalMuestra.TipoSustrato;

            return View(originalMuestra);
        }
    }
}




