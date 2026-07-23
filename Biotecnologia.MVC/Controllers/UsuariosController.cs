using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Zoologico.ApiConsumer;
using Zoologico.Modelos;

namespace Zoologico.MVC.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
    {
        public IActionResult Index()
        {
            var result = Crud<Usuario>.ReadAll();
            var usuarios = result?.Data ?? new List<Usuario>();

            var rolesResult = Crud<Rol>.ReadAll();
            var roles = rolesResult?.Data?.ToDictionary(r => r.Id, r => r.NombreRol) ?? new Dictionary<string, string>();

            ViewBag.Roles = roles;
            return View(usuarios);
        }

        public IActionResult Create()
        {
            PopulateDropdowns();
            return View(new Usuario());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Usuario usuario)
        {
            ModelState.Remove("Rol");
            ModelState.Remove("TipoIdentificacion");
            ModelState.Remove("Genero");
            ModelState.Remove("ProyectosUsuarios");
            ModelState.Remove("Monitoreos");
            ModelState.Remove("Documentos");
            ModelState.Remove("Reservas");
            ModelState.Remove("TareasOperativas");

            if (ModelState.IsValid)
            {
                var result = Crud<Usuario>.Create(usuario);
                if (result != null && result.Success)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Error al crear el usuario. " + (result?.Message ?? ""));
            }

            PopulateDropdowns();
            return View(usuario);
        }

        public IActionResult Edit(string id)
        {
            var result = Crud<Usuario>.ReadById(id);
            if (result == null || !result.Success || result.Data == null)
            {
                return NotFound();
            }

            PopulateDropdowns();
            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string id, Usuario usuario)
        {
            if (id != usuario.Id)
            {
                return BadRequest();
            }

            ModelState.Remove("Rol");
            ModelState.Remove("TipoIdentificacion");
            ModelState.Remove("Genero");
            ModelState.Remove("ProyectosUsuarios");
            ModelState.Remove("Monitoreos");
            ModelState.Remove("Documentos");
            ModelState.Remove("Reservas");
            ModelState.Remove("TareasOperativas");

            if (ModelState.IsValid)
            {
                var result = Crud<Usuario>.Update(id.ToString(), usuario);
                if (result != null && result.Success)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Error al actualizar el usuario. " + (result?.Message ?? ""));
            }

            PopulateDropdowns();
            return View(usuario);
        }
        
        [HttpPost]
        public IActionResult Delete(string id)
        {
            var result = Crud<Usuario>.Delete(id.ToString());
            if (result != null && result.Success)
            {
                return Ok();
            }
            return BadRequest(result?.Message);
        }

        private void PopulateDropdowns()
        {
            var roles = Crud<Rol>.ReadAll()?.Data ?? new List<Rol>();
            var tipos = Crud<TipoIdentificacion>.ReadAll()?.Data ?? new List<TipoIdentificacion>();
            var generos = Crud<GeneroUsuario>.ReadAll()?.Data ?? new List<GeneroUsuario>();

            ViewBag.Roles = new SelectList(roles, "Id", "NombreRol");
            ViewBag.TiposIdentificacion = new SelectList(tipos, "Id", "NombreTipo");
            ViewBag.Generos = new SelectList(generos, "Id", "NombreGenero");
        }

    }
}




