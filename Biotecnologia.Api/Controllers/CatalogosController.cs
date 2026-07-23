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
    public class CatalogosController : ControllerBase
    {
        private readonly ZoologicoApiContext _context;

        public CatalogosController(ZoologicoApiContext context)
        {
            _context = context;
        }

        // =====================================================
        // ROLES
        // =====================================================

        [HttpGet("roles")]
        public async Task<ActionResult<ApiResult<List<Rol>>>> GetRoles()
        {
            try
            {
                var list = await _context.Roles.ToListAsync();
                return ApiResult<List<Rol>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<Rol>>.Fail(ex.Message); }
        }

        [HttpGet("roles/{id}")]
        public async Task<ActionResult<ApiResult<Rol>>> GetRol(string id)
        {
            try
            {
                var item = await _context.Roles.FindAsync(id);
                if (item == null) return ApiResult<Rol>.Fail("Rol no encontrado");
                return ApiResult<Rol>.Ok(item);
            }
            catch (Exception ex) { return ApiResult<Rol>.Fail(ex.Message); }
        }

        [HttpPost("roles")]
        public async Task<ActionResult<ApiResult<Rol>>> PostRol(Rol rol)
        {
            try
            {
                _context.Roles.Add(rol);
                await _context.SaveChangesAsync();
                return ApiResult<Rol>.Ok(rol);
            }
            catch (Exception ex) { return ApiResult<Rol>.Fail(ex.Message); }
        }

        [HttpPut("roles/{id}")]
        public async Task<ActionResult<ApiResult<bool>>> PutRol(string id, Rol rol)
        {
            if (id != rol.Id) return ApiResult<bool>.Fail("El ID no coincide");
            try
            {
                var existing = await _context.Roles.FindAsync(id);
                if (existing == null) return ApiResult<bool>.Fail("Rol no encontrado");
                existing.NombreRol = rol.NombreRol;
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        [HttpDelete("roles/{id}")]
        public async Task<ActionResult<ApiResult<bool>>> DeleteRol(string id)
        {
            try
            {
                var item = await _context.Roles.FindAsync(id);
                if (item == null) return ApiResult<bool>.Fail("Rol no encontrado");
                _context.Roles.Remove(item);
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        // =====================================================
        // TIPOS IDENTIFICACIÓN
        // =====================================================

        [HttpGet("tiposidentificacion")]
        public async Task<ActionResult<ApiResult<List<TipoIdentificacion>>>> GetTiposIdentificacion()
        {
            try
            {
                var list = await _context.TiposIdentificacion.ToListAsync();
                return ApiResult<List<TipoIdentificacion>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<TipoIdentificacion>>.Fail(ex.Message); }
        }

        [HttpGet("tiposidentificacion/{id}")]
        public async Task<ActionResult<ApiResult<TipoIdentificacion>>> GetTipoIdentificacion(string id)
        {
            try
            {
                var item = await _context.TiposIdentificacion.FindAsync(id);
                if (item == null) return ApiResult<TipoIdentificacion>.Fail("Tipo de identificación no encontrado");
                return ApiResult<TipoIdentificacion>.Ok(item);
            }
            catch (Exception ex) { return ApiResult<TipoIdentificacion>.Fail(ex.Message); }
        }

        [HttpPost("tiposidentificacion")]
        public async Task<ActionResult<ApiResult<TipoIdentificacion>>> PostTipoIdentificacion(TipoIdentificacion tipo)
        {
            try
            {
                _context.TiposIdentificacion.Add(tipo);
                await _context.SaveChangesAsync();
                return ApiResult<TipoIdentificacion>.Ok(tipo);
            }
            catch (Exception ex) { return ApiResult<TipoIdentificacion>.Fail(ex.Message); }
        }

        [HttpPut("tiposidentificacion/{id}")]
        public async Task<ActionResult<ApiResult<bool>>> PutTipoIdentificacion(string id, TipoIdentificacion tipo)
        {
            if (id != tipo.Id) return ApiResult<bool>.Fail("El ID no coincide");
            try
            {
                var existing = await _context.TiposIdentificacion.FindAsync(id);
                if (existing == null) return ApiResult<bool>.Fail("Tipo de identificación no encontrado");
                existing.NombreTipo = tipo.NombreTipo;
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        [HttpDelete("tiposidentificacion/{id}")]
        public async Task<ActionResult<ApiResult<bool>>> DeleteTipoIdentificacion(string id)
        {
            try
            {
                var item = await _context.TiposIdentificacion.FindAsync(id);
                if (item == null) return ApiResult<bool>.Fail("Tipo de identificación no encontrado");
                _context.TiposIdentificacion.Remove(item);
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        // =====================================================
        // TIPOS PLANTA
        // =====================================================

        [HttpGet("tiposplanta")]
        public async Task<ActionResult<ApiResult<List<TipoPlanta>>>> GetTiposPlanta()
        {
            try
            {
                var list = await _context.TiposPlanta.ToListAsync();
                return ApiResult<List<TipoPlanta>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<TipoPlanta>>.Fail(ex.Message); }
        }

        [HttpGet("tiposplanta/{id}")]
        public async Task<ActionResult<ApiResult<TipoPlanta>>> GetTipoPlanta(string id)
        {
            try
            {
                var item = await _context.TiposPlanta.FindAsync(id);
                if (item == null) return ApiResult<TipoPlanta>.Fail("Tipo de planta no encontrado");
                return ApiResult<TipoPlanta>.Ok(item);
            }
            catch (Exception ex) { return ApiResult<TipoPlanta>.Fail(ex.Message); }
        }

        [HttpPost("tiposplanta")]
        public async Task<ActionResult<ApiResult<TipoPlanta>>> PostTipoPlanta(TipoPlanta tipo)
        {
            try
            {
                _context.TiposPlanta.Add(tipo);
                await _context.SaveChangesAsync();
                return ApiResult<TipoPlanta>.Ok(tipo);
            }
            catch (Exception ex) { return ApiResult<TipoPlanta>.Fail(ex.Message); }
        }

        [HttpPut("tiposplanta/{id}")]
        public async Task<ActionResult<ApiResult<bool>>> PutTipoPlanta(string id, TipoPlanta tipo)
        {
            if (id != tipo.Id) return ApiResult<bool>.Fail("El ID no coincide");
            try
            {
                var existing = await _context.TiposPlanta.FindAsync(id);
                if (existing == null) return ApiResult<bool>.Fail("Tipo de planta no encontrado");
                existing.Nombre = tipo.Nombre;
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        [HttpDelete("tiposplanta/{id}")]
        public async Task<ActionResult<ApiResult<bool>>> DeleteTipoPlanta(string id)
        {
            try
            {
                var item = await _context.TiposPlanta.FindAsync(id);
                if (item == null) return ApiResult<bool>.Fail("Tipo de planta no encontrado");
                _context.TiposPlanta.Remove(item);
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        // =====================================================
        // FASES CULTIVO
        // =====================================================

        [HttpGet("fasescultivo")]
        public async Task<ActionResult<ApiResult<List<FaseCultivo>>>> GetFasesCultivo()
        {
            try
            {
                var list = await _context.FasesCultivo.ToListAsync();
                return ApiResult<List<FaseCultivo>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<FaseCultivo>>.Fail(ex.Message); }
        }

        [HttpPost("fasescultivo")]
        public async Task<ActionResult<ApiResult<FaseCultivo>>> PostFaseCultivo(FaseCultivo fase)
        {
            try
            {
                _context.FasesCultivo.Add(fase);
                await _context.SaveChangesAsync();
                return ApiResult<FaseCultivo>.Ok(fase);
            }
            catch (Exception ex) { return ApiResult<FaseCultivo>.Fail(ex.Message); }
        }

        // =====================================================
        // TIPOS CULTIVO
        // =====================================================

        [HttpGet("tiposcultivo")]
        public async Task<ActionResult<ApiResult<List<TipoCultivo>>>> GetTiposCultivo()
        {
            try
            {
                var list = await _context.TiposCultivo.ToListAsync();
                return ApiResult<List<TipoCultivo>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<TipoCultivo>>.Fail(ex.Message); }
        }

        [HttpPost("tiposcultivo")]
        public async Task<ActionResult<ApiResult<TipoCultivo>>> PostTipoCultivo(TipoCultivo tipo)
        {
            try
            {
                _context.TiposCultivo.Add(tipo);
                await _context.SaveChangesAsync();
                return ApiResult<TipoCultivo>.Ok(tipo);
            }
            catch (Exception ex) { return ApiResult<TipoCultivo>.Fail(ex.Message); }
        }

        // =====================================================
        // MEDIOS CULTIVO
        // =====================================================

        [HttpGet("medioscultivo")]
        public async Task<ActionResult<ApiResult<List<MedioCultivo>>>> GetMediosCultivo()
        {
            try
            {
                var list = await _context.MediosCultivo.ToListAsync();
                return ApiResult<List<MedioCultivo>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<MedioCultivo>>.Fail(ex.Message); }
        }

        [HttpPost("medioscultivo")]
        public async Task<ActionResult<ApiResult<MedioCultivo>>> PostMedioCultivo(MedioCultivo medio)
        {
            try
            {
                _context.MediosCultivo.Add(medio);
                await _context.SaveChangesAsync();
                return ApiResult<MedioCultivo>.Ok(medio);
            }
            catch (Exception ex) { return ApiResult<MedioCultivo>.Fail(ex.Message); }
        }

        // =====================================================
        // UBICACIONES FÍSICAS
        // =====================================================

        [HttpGet("ubicaciones")]
        public async Task<ActionResult<ApiResult<List<UbicacionFisica>>>> GetUbicaciones()
        {
            try
            {
                var list = await _context.UbicacionesFisicas.ToListAsync();
                return ApiResult<List<UbicacionFisica>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<UbicacionFisica>>.Fail(ex.Message); }
        }

        [HttpPost("ubicaciones")]
        public async Task<ActionResult<ApiResult<UbicacionFisica>>> PostUbicacion(UbicacionFisica ubicacion)
        {
            try
            {
                _context.UbicacionesFisicas.Add(ubicacion);
                await _context.SaveChangesAsync();
                return ApiResult<UbicacionFisica>.Ok(ubicacion);
            }
            catch (Exception ex) { return ApiResult<UbicacionFisica>.Fail(ex.Message); }
        }

        [HttpPut("ubicaciones/{id}")]
        public async Task<ActionResult<ApiResult<bool>>> PutUbicacion(string id, UbicacionFisica ubicacion)
        {
            if (id != ubicacion.Id) return ApiResult<bool>.Fail("El ID no coincide");
            try
            {
                var existing = await _context.UbicacionesFisicas.FindAsync(id);
                if (existing == null) return ApiResult<bool>.Fail("Ubicación no encontrada");
                existing.NombreCuerpo = ubicacion.NombreCuerpo;
                existing.NumeroPiso = ubicacion.NumeroPiso;
                existing.EstadoUbicacion = ubicacion.EstadoUbicacion;
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        [HttpGet("ubicaciones/{id}")]
        public async Task<ActionResult<ApiResult<UbicacionFisica>>> GetUbicacion(string id)
        {
            try
            {
                var item = await _context.UbicacionesFisicas.FindAsync(id);
                if (item == null) return ApiResult<UbicacionFisica>.Fail("Ubicación no encontrada");
                return ApiResult<UbicacionFisica>.Ok(item);
            }
            catch (Exception ex) { return ApiResult<UbicacionFisica>.Fail(ex.Message); }
        }

        // =====================================================
        // GÉNEROS DE USUARIO
        // =====================================================

        [HttpGet("generosusuarios")]
        public async Task<ActionResult<ApiResult<List<GeneroUsuario>>>> GetGenerosUsuario()
        {
            try
            {
                var list = await _context.GenerosUsuarios.ToListAsync();
                return ApiResult<List<GeneroUsuario>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<GeneroUsuario>>.Fail(ex.Message); }
        }

        [HttpGet("generosusuarios/{id}")]
        public async Task<ActionResult<ApiResult<GeneroUsuario>>> GetGeneroUsuario(string id)
        {
            try
            {
                var item = await _context.GenerosUsuarios.FindAsync(id);
                if (item == null) return ApiResult<GeneroUsuario>.Fail("Género no encontrado");
                return ApiResult<GeneroUsuario>.Ok(item);
            }
            catch (Exception ex) { return ApiResult<GeneroUsuario>.Fail(ex.Message); }
        }
    }
}
