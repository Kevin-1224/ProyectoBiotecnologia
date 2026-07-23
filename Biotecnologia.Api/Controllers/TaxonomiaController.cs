using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Zoologico.Api.Data;
using Zoologico.Modelos;

namespace Zoologico.Api.Controllers
{
    /// <summary>
    /// Controlador encargado de gestionar la taxonomía (Dominios, Reinos, Filos, Clases, etc.) de las especies.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class TaxonomiaController : ControllerBase
    {
        private readonly ZoologicoApiContext _context;

        public TaxonomiaController(ZoologicoApiContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene la lista completa de dominios taxonómicos registrados.
        /// </summary>
        /// <returns>Una respuesta con la lista de dominios.</returns>
        [HttpGet("dominios")]
        public async Task<ActionResult<ApiResult<List<Dominio>>>> GetDominios()
        {
            var list = await _context.Dominios.ToListAsync();
            return ApiResult<List<Dominio>>.Ok(list);
        }

        [HttpGet("reinos")]
        public async Task<ActionResult<ApiResult<List<Reino>>>> GetReinos()
        {
            var list = await _context.Reinos.Include(r => r.Dominio).ToListAsync();
            return ApiResult<List<Reino>>.Ok(list);
        }

        [HttpGet("reinos/by-dominio/{dominioId}")]
        public async Task<ActionResult<ApiResult<List<Reino>>>> GetReinosByDominio(string dominioId)
        {
            var list = await _context.Reinos.Where(r => r.DominioId == dominioId).ToListAsync();
            return ApiResult<List<Reino>>.Ok(list);
        }

        [HttpGet("filos")]
        public async Task<ActionResult<ApiResult<List<Filo>>>> GetFilos()
        {
            var list = await _context.Filos.Include(f => f.Reino).ToListAsync();
            return ApiResult<List<Filo>>.Ok(list);
        }

        [HttpGet("filos/by-reino/{reinoId}")]
        public async Task<ActionResult<ApiResult<List<Filo>>>> GetFilosByReino(string reinoId)
        {
            var list = await _context.Filos.Where(f => f.ReinoId == reinoId).ToListAsync();
            return ApiResult<List<Filo>>.Ok(list);
        }

        [HttpGet("clases")]
        public async Task<ActionResult<ApiResult<List<Clase>>>> GetClases()
        {
            var list = await _context.Clases.Include(c => c.Filo).ToListAsync();
            return ApiResult<List<Clase>>.Ok(list);
        }

        [HttpGet("clases/by-filo/{filoId}")]
        public async Task<ActionResult<ApiResult<List<Clase>>>> GetClasesByFilo(string filoId)
        {
            var list = await _context.Clases.Where(c => c.FiloId == filoId).ToListAsync();
            return ApiResult<List<Clase>>.Ok(list);
        }

        [HttpGet("ordenes")]
        public async Task<ActionResult<ApiResult<List<Orden>>>> GetOrdenes()
        {
            var list = await _context.Ordenes.Include(o => o.Clase).ToListAsync();
            return ApiResult<List<Orden>>.Ok(list);
        }

        [HttpGet("ordenes/by-clase/{claseId}")]
        public async Task<ActionResult<ApiResult<List<Orden>>>> GetOrdenesByClase(string claseId)
        {
            var list = await _context.Ordenes.Where(o => o.ClaseId == claseId).ToListAsync();
            return ApiResult<List<Orden>>.Ok(list);
        }

        [HttpGet("familias")]
        public async Task<ActionResult<ApiResult<List<Familia>>>> GetFamilias()
        {
            var list = await _context.Familias.Include(f => f.Orden).ToListAsync();
            return ApiResult<List<Familia>>.Ok(list);
        }

        [HttpGet("familias/by-orden/{ordenId}")]
        public async Task<ActionResult<ApiResult<List<Familia>>>> GetFamiliasByOrden(string ordenId)
        {
            var list = await _context.Familias.Where(f => f.OrdenId == ordenId).ToListAsync();
            return ApiResult<List<Familia>>.Ok(list);
        }

        [HttpGet("generos")]
        public async Task<ActionResult<ApiResult<List<Genero>>>> GetGeneros()
        {
            var list = await _context.Generos.Include(g => g.Familia).ToListAsync();
            return ApiResult<List<Genero>>.Ok(list);
        }

        [HttpGet("generos/by-familia/{familiaId}")]
        public async Task<ActionResult<ApiResult<List<Genero>>>> GetGenerosByFamilia(string familiaId)
        {
            var list = await _context.Generos.Where(g => g.FamiliaId == familiaId).ToListAsync();
            return ApiResult<List<Genero>>.Ok(list);
        }

        /// <summary>
        /// Obtiene la lista completa de especies con su género asociado.
        /// </summary>
        /// <returns>Una respuesta con la lista de especies.</returns>
        [HttpGet("especies")]
        public async Task<ActionResult<ApiResult<List<Especie>>>> GetEspecies()
        {
            var list = await _context.Especies.Include(e => e.Genero).ToListAsync();
            return ApiResult<List<Especie>>.Ok(list);
        }

        [HttpGet("especies/by-genero/{generoId}")]
        public async Task<ActionResult<ApiResult<List<Especie>>>> GetEspeciesByGenero(string generoId)
        {
            var list = await _context.Especies.Where(e => e.GeneroId == generoId).ToListAsync();
            return ApiResult<List<Especie>>.Ok(list);
        }

        [HttpPost("filos")]
        public async Task<ActionResult<ApiResult<Filo>>> PostFilo(Filo model)
        {
            try
            {
                _context.Filos.Add(model);
                await _context.SaveChangesAsync();
                return ApiResult<Filo>.Ok(model);
            }
            catch (Exception ex) { return ApiResult<Filo>.Fail(ex.Message); }
        }

        [HttpPost("clases")]
        public async Task<ActionResult<ApiResult<Clase>>> PostClase(Clase model)
        {
            try
            {
                _context.Clases.Add(model);
                await _context.SaveChangesAsync();
                return ApiResult<Clase>.Ok(model);
            }
            catch (Exception ex) { return ApiResult<Clase>.Fail(ex.Message); }
        }

        [HttpPost("ordenes")]
        public async Task<ActionResult<ApiResult<Orden>>> PostOrden(Orden model)
        {
            try
            {
                _context.Ordenes.Add(model);
                await _context.SaveChangesAsync();
                return ApiResult<Orden>.Ok(model);
            }
            catch (Exception ex) { return ApiResult<Orden>.Fail(ex.Message); }
        }

        [HttpPost("familias")]
        public async Task<ActionResult<ApiResult<Familia>>> PostFamilia(Familia model)
        {
            try
            {
                _context.Familias.Add(model);
                await _context.SaveChangesAsync();
                return ApiResult<Familia>.Ok(model);
            }
            catch (Exception ex) { return ApiResult<Familia>.Fail(ex.Message); }
        }

        [HttpPost("generos")]
        public async Task<ActionResult<ApiResult<Genero>>> PostGenero(Genero model)
        {
            try
            {
                _context.Generos.Add(model);
                await _context.SaveChangesAsync();
                return ApiResult<Genero>.Ok(model);
            }
            catch (Exception ex) { return ApiResult<Genero>.Fail(ex.Message); }
        }

        [HttpPost("especies")]
        public async Task<ActionResult<ApiResult<Especie>>> PostEspecie(Especie model)
        {
            try
            {
                _context.Especies.Add(model);
                await _context.SaveChangesAsync();
                return ApiResult<Especie>.Ok(model);
            }
            catch (Exception ex) { return ApiResult<Especie>.Fail(ex.Message); }
        }

        [HttpPut("especies/{id}")]
        public async Task<ActionResult<ApiResult<bool>>> PutEspecie(string id, Especie model)
        {
            if (id != model.Id) return ApiResult<bool>.Fail("El ID no coincide");
            try
            {
                _context.Entry(model).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        [HttpDelete("especies/{id}")]
        public async Task<ActionResult<ApiResult<bool>>> DeleteEspecie(string id)
        {
            try
            {
                var item = await _context.Especies.FindAsync(id);
                if (item == null) return ApiResult<bool>.Fail("No encontrado");
                _context.Especies.Remove(item);
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }
    }
}


