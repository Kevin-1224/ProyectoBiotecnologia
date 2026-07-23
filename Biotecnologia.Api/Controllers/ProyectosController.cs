using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Zoologico.Api.Data;
using Zoologico.Modelos;

namespace Zoologico.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProyectosController : ControllerBase
    {
        private readonly ZoologicoApiContext _context;

        public ProyectosController(ZoologicoApiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<List<Proyecto>>>> GetProyectos()
        {
            try
            {
                var list = await _context.Proyectos.ToListAsync();
                return ApiResult<List<Proyecto>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<Proyecto>>.Fail(ex.Message); }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResult<Proyecto>>> GetProyecto(string id)
        {
            try
            {
                var item = await _context.Proyectos
                    .Include(p => p.ProyectosUsuarios)
                        .ThenInclude(pu => pu.Usuario)
                    .FirstOrDefaultAsync(p => p.Id == id);
                if (item == null) return ApiResult<Proyecto>.Fail("Proyecto no encontrado");
                return ApiResult<Proyecto>.Ok(item);
            }
            catch (Exception ex) { return ApiResult<Proyecto>.Fail(ex.Message); }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult<Proyecto>>> PostProyecto(Proyecto proyecto)
        {
            try
            {
                _context.Proyectos.Add(proyecto);
                await _context.SaveChangesAsync();
                return ApiResult<Proyecto>.Ok(proyecto);
            }
            catch (Exception ex) { return ApiResult<Proyecto>.Fail(ex.Message); }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResult<bool>>> PutProyecto(string id, Proyecto proyecto)
        {
            if (id != proyecto.Id) return ApiResult<bool>.Fail("El ID no coincide");
            try
            {
                var existing = await _context.Proyectos.FindAsync(id);
                if (existing == null) return ApiResult<bool>.Fail("Proyecto no encontrado");
                existing.NombreProyecto = proyecto.NombreProyecto;
                existing.Descripcion = proyecto.Descripcion;
                existing.TipoProyecto = proyecto.TipoProyecto;
                existing.Estado = proyecto.Estado;
                existing.FechaInicio = proyecto.FechaInicio;
                existing.FechaFin = proyecto.FechaFin;
                if (!string.IsNullOrEmpty(proyecto.IdPlantaMadre))
                    existing.IdPlantaMadre = proyecto.IdPlantaMadre;
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResult<bool>>> DeleteProyecto(string id)
        {
            try
            {
                var item = await _context.Proyectos.FindAsync(id);
                if (item == null) return ApiResult<bool>.Fail("Proyecto no encontrado");

                // Verificar si existen lotes asociados a este proyecto
                var lotesAsociados = await _context.LotesCultivo
                    .Where(lc => lc.IdProyecto == id)
                    .CountAsync();

                if (lotesAsociados > 0)
                    return ApiResult<bool>.Fail(
                        $"No se puede eliminar: el proyecto tiene {lotesAsociados} lote(s) de propagaci\u00f3n asociado(s). Reasigne o elimine los lotes primero.");

                _context.Proyectos.Remove(item);
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        // ProyectosUsuarios
        [HttpGet("{proyectoId}/usuarios")]
        public async Task<ActionResult<ApiResult<List<ProyectoUsuario>>>> GetProyectoUsuarios(string proyectoId)
        {
            try
            {
                var list = await _context.ProyectosUsuarios
                    .Include(pu => pu.Usuario)
                    .Where(pu => pu.IdProyecto == proyectoId)
                    .ToListAsync();
                return ApiResult<List<ProyectoUsuario>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<ProyectoUsuario>>.Fail(ex.Message); }
        }

        [HttpPost("{proyectoId}/usuarios")]
        public async Task<ActionResult<ApiResult<ProyectoUsuario>>> PostProyectoUsuario(string proyectoId, ProyectoUsuario pu)
        {
            try
            {
                pu.IdProyecto = proyectoId;
                _context.ProyectosUsuarios.Add(pu);
                await _context.SaveChangesAsync();
                return ApiResult<ProyectoUsuario>.Ok(pu);
            }
            catch (Exception ex) { return ApiResult<ProyectoUsuario>.Fail(ex.Message); }
        }
    }
}


