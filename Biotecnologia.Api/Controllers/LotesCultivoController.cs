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
    public class LotesCultivoController : ControllerBase
    {
        private readonly ZoologicoApiContext _context;

        public LotesCultivoController(ZoologicoApiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<List<LoteCultivo>>>> GetLotes()
        {
            try
            {
                var list = await _context.LotesCultivo
                    .Include(lc => lc.PlantaMadre)
                        .ThenInclude(pm => pm.Especie)
                    .Include(lc => lc.MedioCultivo)
                    .Include(lc => lc.Proyecto)
                    .Include(lc => lc.UbicacionFisica)
                    .Include(lc => lc.FaseCultivo)
                    .Include(lc => lc.TipoCultivo)
                    .Include(lc => lc.Usuario)
                    .ToListAsync();
                return ApiResult<List<LoteCultivo>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<LoteCultivo>>.Fail(ex.Message); }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResult<LoteCultivo>>> GetLote(string id)
        {
            try
            {
                var item = await _context.LotesCultivo
                    .Include(lc => lc.PlantaMadre)
                        .ThenInclude(pm => pm.Especie)
                    .Include(lc => lc.LotePadre)
                    .Include(lc => lc.MedioCultivo)
                    .Include(lc => lc.Proyecto)
                    .Include(lc => lc.UbicacionFisica)
                    .Include(lc => lc.FaseCultivo)
                    .Include(lc => lc.TipoCultivo)
                    .Include(lc => lc.Usuario)
                    .Include(lc => lc.SubLotes)
                    .Include(lc => lc.Muestras)
                    .FirstOrDefaultAsync(lc => lc.Id == id);
                if (item == null) return ApiResult<LoteCultivo>.Fail("Lote no encontrado");
                return ApiResult<LoteCultivo>.Ok(item);
            }
            catch (Exception ex) { return ApiResult<LoteCultivo>.Fail(ex.Message); }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult<LoteCultivo>>> PostLote(LoteCultivo lote)
        {
            try
            {
                // Limpiar navigations que vienen del cliente para evitar conflictos de tracking
                lote.PlantaMadre = null;
                lote.Proyecto = null;
                lote.MedioCultivo = null;
                lote.UbicacionFisica = null;
                lote.FaseCultivo = null;
                lote.TipoCultivo = null;
                lote.Usuario = null;
                lote.LotePadre = null;

                if (lote.CantidadMuestrasInicial > 0)
                {
                    lote.Muestras = new List<Muestra>();
                    string prefijo = lote.Id.Length >= 6 ? lote.Id.Substring(lote.Id.Length - 6) : lote.Id;
                    for (int i = 1; i <= lote.CantidadMuestrasInicial; i++)
                    {
                        lote.Muestras.Add(new Muestra
                        {
                            Id = $"MUE-{prefijo}-{i:D2}",
                            LoteCultivoId = lote.Id,
                            CodigoMuestra = $"{lote.CodigoTrazabilidad}-{i:D2}",
                            EstadoBiologico = "Introducción",
                            EstadoSalud = "Sano"
                        });
                    }
                }

                _context.LotesCultivo.Add(lote);
                await _context.SaveChangesAsync();
                return ApiResult<LoteCultivo>.Ok(lote);
            }
            catch (Exception ex) { return ApiResult<LoteCultivo>.Fail(ex.Message); }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResult<bool>>> PutLote(string id, LoteCultivo lote)
        {
            if (id != lote.Id) return ApiResult<bool>.Fail("El ID no coincide");
            try
            {
                var existing = await _context.LotesCultivo.FindAsync(id);
                if (existing == null) return ApiResult<bool>.Fail("Lote no encontrado");
                existing.IdPlantaMadre = lote.IdPlantaMadre;
                existing.IdLotePadre = lote.IdLotePadre;
                existing.CodigoTrazabilidad = lote.CodigoTrazabilidad;
                existing.NumeroRepique = lote.NumeroRepique;
                existing.FechaSiembra = lote.FechaSiembra;
                existing.IdMedioCultivo = lote.IdMedioCultivo;
                existing.IdProyecto = lote.IdProyecto;
                existing.IdUbicacionFisica = lote.IdUbicacionFisica;
                existing.IdFaseCultivo = lote.IdFaseCultivo;
                existing.IdTipoCultivo = lote.IdTipoCultivo;
                existing.UsuarioId = lote.UsuarioId;
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResult<bool>>> DeleteLote(string id)
        {
            try
            {
                var item = await _context.LotesCultivo.FindAsync(id);
                if (item == null) return ApiResult<bool>.Fail("Lote no encontrado");
                _context.LotesCultivo.Remove(item);
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }
    }
}


