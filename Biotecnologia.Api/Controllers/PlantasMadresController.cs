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
    public class PlantasMadresController : ControllerBase
    {
        private readonly IRepository<PlantaMadre> _repo;
        private readonly ZoologicoApiContext _context;

        public PlantasMadresController(IRepository<PlantaMadre> repo, ZoologicoApiContext context)
        {
            _repo = repo;
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<List<PlantaMadre>>>> GetPlantasMadres()
        {
            try
            {
                var list = await _context.PlantasMadre
                    .Include(pm => pm.Especie)
                        .ThenInclude(e => e.Genero)
                            .ThenInclude(g => g.Familia)


                    .Include(pm => pm.Usuario)
                    .ToListAsync();
                return ApiResult<List<PlantaMadre>>.Ok(list);
            }
            catch (Exception ex)
            {
                return ApiResult<List<PlantaMadre>>.Fail(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResult<PlantaMadre>>> GetPlantaMadre(string id)
        {
            try
            {
                var item = await _context.PlantasMadre
                    .Include(pm => pm.Especie)
                        .ThenInclude(e => e.Genero)
                            .ThenInclude(g => g.Familia)


                    .Include(pm => pm.Usuario)
                    .FirstOrDefaultAsync(pm => pm.Id == id);

                if (item == null) return ApiResult<PlantaMadre>.Fail("Planta madre no encontrada");
                return ApiResult<PlantaMadre>.Ok(item);
            }
            catch (Exception ex)
            {
                return ApiResult<PlantaMadre>.Fail(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult<PlantaMadre>>> PostPlantaMadre(PlantaMadre plantaMadre)
        {
            try
            {
                await _repo.AddAsync(plantaMadre);
                await _repo.SaveChangesAsync();
                return ApiResult<PlantaMadre>.Ok(plantaMadre);
            }
            catch (Exception ex)
            {
                return ApiResult<PlantaMadre>.Fail(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResult<bool>>> PutPlantaMadre(string id, PlantaMadre plantaMadre)
        {
            if (id != plantaMadre.Id) return ApiResult<bool>.Fail("El ID no coincide");

            try
            {
                var existing = await _context.PlantasMadre.FindAsync(id);
                if (existing == null) return ApiResult<bool>.Fail("Planta madre no encontrada");

                existing.IdEspecie = plantaMadre.IdEspecie;
                existing.CodigoAsignado = plantaMadre.CodigoAsignado;
                existing.UrlFotografia = plantaMadre.UrlFotografia;
                existing.EstadoFitosanitario = plantaMadre.EstadoFitosanitario;
                existing.TipoExplante = plantaMadre.TipoExplante;
                existing.Origen = plantaMadre.Origen;
                existing.UsuarioId = plantaMadre.UsuarioId;

                await _repo.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                return ApiResult<bool>.Fail(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResult<bool>>> DeletePlantaMadre(string id)
        {
            try
            {
                var item = await _repo.GetByIdAsync(id);
                if (item == null) return ApiResult<bool>.Fail("Planta madre no encontrada");

                _repo.Delete(item);
                await _repo.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                return ApiResult<bool>.Fail(ex.Message);
            }
        }
    }
}


