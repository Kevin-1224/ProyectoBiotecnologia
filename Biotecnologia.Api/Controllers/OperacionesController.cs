using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Zoologico.Api.Data;
using Zoologico.Modelos;

namespace Zoologico.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OperacionesController : ControllerBase
    {
        private readonly ZoologicoApiContext _context;

        public OperacionesController(ZoologicoApiContext context)
        {
            _context = context;
        }

        // =====================================================
        // MONITOREOS FITOSANITARIOS
        // =====================================================

        [HttpGet("monitoreos")]
        public async Task<ActionResult<ApiResult<List<MonitoreoFitosanitario>>>> GetMonitoreos()
        {
            try
            {
                var list = await _context.MonitoreosFitosanitarios
                    .Include(m => m.LoteCultivo)
                    .Include(m => m.Usuario)
                    .OrderByDescending(m => m.FechaEvaluacion)
                    .ToListAsync();
                return ApiResult<List<MonitoreoFitosanitario>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<MonitoreoFitosanitario>>.Fail(ex.Message); }
        }

        [HttpGet("monitoreos/bylote/{loteId}")]
        public async Task<ActionResult<ApiResult<List<MonitoreoFitosanitario>>>> GetMonitoreosByLote(string loteId)
        {
            try
            {
                var list = await _context.MonitoreosFitosanitarios
                    .Include(m => m.Usuario)
                    .Where(m => m.IdLoteCultivo == loteId)
                    .OrderByDescending(m => m.FechaEvaluacion)
                    .ToListAsync();
                return ApiResult<List<MonitoreoFitosanitario>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<MonitoreoFitosanitario>>.Fail(ex.Message); }
        }

        [HttpPost("monitoreos")]
        public async Task<ActionResult<ApiResult<MonitoreoFitosanitario>>> PostMonitoreo(MonitoreoFitosanitario monitoreo)
        {
            try
            {
                _context.MonitoreosFitosanitarios.Add(monitoreo);
                await _context.SaveChangesAsync();
                return ApiResult<MonitoreoFitosanitario>.Ok(monitoreo);
            }
            catch (Exception ex) { return ApiResult<MonitoreoFitosanitario>.Fail(ex.Message); }
        }

        // =====================================================
        // PERMISOS AMBIENTALES
        // =====================================================

        [HttpGet("permisos")]
        public async Task<ActionResult<ApiResult<List<PermisoAmbiental>>>> GetPermisos()
        {
            try
            {
                var list = await _context.PermisosAmbientales
                    .Include(p => p.PlantaMadre)
                    .ToListAsync();
                return ApiResult<List<PermisoAmbiental>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<PermisoAmbiental>>.Fail(ex.Message); }
        }

        [HttpPost("permisos")]
        public async Task<ActionResult<ApiResult<PermisoAmbiental>>> PostPermiso(PermisoAmbiental permiso)
        {
            try
            {
                _context.PermisosAmbientales.Add(permiso);
                await _context.SaveChangesAsync();
                return ApiResult<PermisoAmbiental>.Ok(permiso);
            }
            catch (Exception ex) { return ApiResult<PermisoAmbiental>.Fail(ex.Message); }
        }

        // =====================================================
        // DOCUMENTOS
        // =====================================================

        [HttpGet("documentos")]
        public async Task<ActionResult<ApiResult<List<Documento>>>> GetDocumentos()
        {
            try
            {
                var list = await _context.Documentos
                    .Include(d => d.Usuario)
                    .Include(d => d.LoteCultivo)
                    .Include(d => d.Proyecto)
                    .OrderByDescending(d => d.FechaSubida)
                    .ToListAsync();
                return ApiResult<List<Documento>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<Documento>>.Fail(ex.Message); }
        }

        [HttpPost("documentos")]
        public async Task<ActionResult<ApiResult<Documento>>> PostDocumento(Documento documento)
        {
            try
            {
                _context.Documentos.Add(documento);
                await _context.SaveChangesAsync();
                return ApiResult<Documento>.Ok(documento);
            }
            catch (Exception ex) { return ApiResult<Documento>.Fail(ex.Message); }
        }

        [HttpDelete("documentos/{id}")]
        public async Task<ActionResult<ApiResult<bool>>> DeleteDocumento(string id)
        {
            try
            {
                var item = await _context.Documentos.FindAsync(id);
                if (item == null) return ApiResult<bool>.Fail("Documento no encontrado");
                _context.Documentos.Remove(item);
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        // =====================================================
        // TAREAS OPERATIVAS
        // =====================================================

        [HttpGet("tareas")]
        public async Task<ActionResult<ApiResult<List<TareaOperativa>>>> GetTareas()
        {
            try
            {
                var list = await _context.TareasOperativas
                    .Include(t => t.Usuario)
                    .OrderByDescending(t => t.FechaAsignacion)
                    .ToListAsync();
                return ApiResult<List<TareaOperativa>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<TareaOperativa>>.Fail(ex.Message); }
        }

        [HttpPost("tareas")]
        public async Task<ActionResult<ApiResult<TareaOperativa>>> PostTarea(TareaOperativa tarea)
        {
            try
            {
                _context.TareasOperativas.Add(tarea);
                await _context.SaveChangesAsync();
                return ApiResult<TareaOperativa>.Ok(tarea);
            }
            catch (Exception ex) { return ApiResult<TareaOperativa>.Fail(ex.Message); }
        }

        [HttpPut("tareas/{id}")]
        public async Task<ActionResult<ApiResult<bool>>> PutTarea(string id, TareaOperativa tarea)
        {
            if (id != tarea.Id) return ApiResult<bool>.Fail("El ID no coincide");
            try
            {
                var existing = await _context.TareasOperativas.FindAsync(id);
                if (existing == null) return ApiResult<bool>.Fail("Tarea no encontrada");
                existing.TipoTarea = tarea.TipoTarea;
                existing.Estado = tarea.Estado;
                existing.FechaCompletada = tarea.FechaCompletada;
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }
    }
}


