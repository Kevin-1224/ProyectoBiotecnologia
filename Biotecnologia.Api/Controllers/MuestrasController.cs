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
    public class MuestrasController : ControllerBase
    {
        private readonly ZoologicoApiContext _context;

        public MuestrasController(ZoologicoApiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<List<Muestra>>>> GetMuestras()
        {
            try
            {
                var list = await _context.Muestras
                    .Include(m => m.LoteCultivo)
                    .ToListAsync();
                return ApiResult<List<Muestra>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<Muestra>>.Fail(ex.Message); }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResult<Muestra>>> GetMuestra(string id)
        {
            try
            {
                var item = await _context.Muestras
                    .Include(m => m.LoteCultivo)
                    .FirstOrDefaultAsync(m => m.Id == id);
                if (item == null) return ApiResult<Muestra>.Fail("Muestra no encontrada");
                return ApiResult<Muestra>.Ok(item);
            }
            catch (Exception ex) { return ApiResult<Muestra>.Fail(ex.Message); }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult<Muestra>>> PostMuestra(Muestra muestra)
        {
            try
            {
                _context.Muestras.Add(muestra);
                await _context.SaveChangesAsync();
                return ApiResult<Muestra>.Ok(muestra);
            }
            catch (Exception ex) { return ApiResult<Muestra>.Fail(ex.Message); }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResult<bool>>> PutMuestra(string id, Muestra muestra)
        {
            if (id != muestra.Id) return ApiResult<bool>.Fail("El ID no coincide");
            try
            {
                var existing = await _context.Muestras.FindAsync(id);
                if (existing == null) return ApiResult<bool>.Fail("Muestra no encontrada");
                existing.CodigoMuestra = muestra.CodigoMuestra;
                existing.EstadoBiologico = muestra.EstadoBiologico;
                existing.EstadoSalud = muestra.EstadoSalud;
                existing.Observaciones = muestra.Observaciones;
                existing.UrlFotografia = muestra.UrlFotografia;
                existing.UltimaModificacion = DateTime.UtcNow;
                existing.TipoSustrato = muestra.TipoSustrato;
                existing.UltimoCambioSustrato = muestra.UltimoCambioSustrato;

                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResult<bool>>> DeleteMuestra(string id)
        {
            try
            {
                var muestra = await _context.Muestras.FindAsync(id);
                if (muestra == null) return ApiResult<bool>.Fail("Muestra no encontrada");

                _context.Muestras.Remove(muestra);
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        /// <summary>
        /// Retorna muestras con sustrato vencido (>= 14 días) o próximo a vencer (>= 7 días).
        /// </summary>
        [HttpGet("alertas-sustrato")]
        public async Task<ActionResult<ApiResult<List<Muestra>>>> GetAlertasSustrato()
        {
            try
            {
                var fechaLimite = DateTime.UtcNow.AddDays(-7);
                var list = await _context.Muestras
                    .Include(m => m.LoteCultivo)
                    .Where(m => m.UltimoCambioSustrato == null ||
                                m.UltimoCambioSustrato <= fechaLimite)
                    .ToListAsync();
                return ApiResult<List<Muestra>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<Muestra>>.Fail(ex.Message); }
        }
    }
}


