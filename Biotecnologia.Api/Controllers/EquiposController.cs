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
    public class EquiposController : ControllerBase
    {
        private readonly ZoologicoApiContext _context;

        public EquiposController(ZoologicoApiContext context)
        {
            _context = context;
        }

        // =====================================================
        // EQUIPOS
        // =====================================================

        [HttpGet]
        public async Task<ActionResult<ApiResult<List<Equipo>>>> GetEquipos()
        {
            try
            {
                var list = await _context.Equipos.ToListAsync();
                return ApiResult<List<Equipo>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<Equipo>>.Fail(ex.Message); }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResult<Equipo>>> GetEquipo(string id)
        {
            try
            {
                var item = await _context.Equipos
                    .Include(e => e.Reservas)
                        .ThenInclude(r => r.Usuario)
                    .FirstOrDefaultAsync(e => e.Id == id);
                if (item == null) return ApiResult<Equipo>.Fail("Equipo no encontrado");
                return ApiResult<Equipo>.Ok(item);
            }
            catch (Exception ex) { return ApiResult<Equipo>.Fail(ex.Message); }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult<Equipo>>> PostEquipo(Equipo equipo)
        {
            try
            {
                _context.Equipos.Add(equipo);
                await _context.SaveChangesAsync();
                return ApiResult<Equipo>.Ok(equipo);
            }
            catch (Exception ex) { return ApiResult<Equipo>.Fail(ex.Message); }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResult<bool>>> PutEquipo(string id, Equipo equipo)
        {
            if (id != equipo.Id) return ApiResult<bool>.Fail("El ID no coincide");
            try
            {
                var existing = await _context.Equipos.FindAsync(id);
                if (existing == null) return ApiResult<bool>.Fail("Equipo no encontrado");
                existing.CodigoInventario = equipo.CodigoInventario;
                existing.Nombre = equipo.Nombre;
                existing.Marca = equipo.Marca;
                existing.Modelo = equipo.Modelo;
                existing.Estado = equipo.Estado;
                existing.FechaProximoMantenimiento = equipo.FechaProximoMantenimiento;
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResult<bool>>> DeleteEquipo(string id)
        {
            try
            {
                var item = await _context.Equipos.FindAsync(id);
                if (item == null) return ApiResult<bool>.Fail("Equipo no encontrado");
                _context.Equipos.Remove(item);
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        // =====================================================
        // RESERVAS EQUIPO
        // =====================================================

        [HttpGet("reservas")]
        public async Task<ActionResult<ApiResult<List<ReservaEquipo>>>> GetReservas()
        {
            try
            {
                var list = await _context.ReservasEquipo
                    .Include(r => r.Equipo)
                    .Include(r => r.Usuario)
                    .ToListAsync();
                return ApiResult<List<ReservaEquipo>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<ReservaEquipo>>.Fail(ex.Message); }
        }

        [HttpGet("reservas/{id}")]
        public async Task<ActionResult<ApiResult<ReservaEquipo>>> GetReserva(string id)
        {
            try
            {
                var reserva = await _context.ReservasEquipo
                    .Include(r => r.Equipo)
                    .Include(r => r.Usuario)
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (reserva == null) return ApiResult<ReservaEquipo>.Fail("Reserva no encontrada");
                return ApiResult<ReservaEquipo>.Ok(reserva);
            }
            catch (Exception ex) { return ApiResult<ReservaEquipo>.Fail(ex.Message); }
        }

        [HttpPost("reservas")]
        public async Task<ActionResult<ApiResult<ReservaEquipo>>> PostReserva(ReservaEquipo reserva)
        {
            try
            {
                _context.ReservasEquipo.Add(reserva);
                await _context.SaveChangesAsync();
                return ApiResult<ReservaEquipo>.Ok(reserva);
            }
            catch (Exception ex) { return ApiResult<ReservaEquipo>.Fail(ex.InnerException?.Message ?? ex.Message); }
        }

        [HttpPut("reservas/{id}")]
        public async Task<ActionResult<ApiResult<bool>>> PutReserva(string id, ReservaEquipo reserva)
        {
            if (id != reserva.Id) return ApiResult<bool>.Fail("El ID no coincide");
            try
            {
                var existing = await _context.ReservasEquipo.FindAsync(id);
                if (existing == null) return ApiResult<bool>.Fail("Reserva no encontrada");
                existing.Estado = reserva.Estado;
                existing.FechaInicio = reserva.FechaInicio;
                existing.FechaFin = reserva.FechaFin;
                existing.IdEquipo = reserva.IdEquipo;
                existing.NombreEstudiante = reserva.NombreEstudiante;
                existing.ApellidoEstudiante = reserva.ApellidoEstudiante;
                existing.CorreoEstudiante = reserva.CorreoEstudiante;
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        [HttpDelete("reservas/{id}")]
        public async Task<ActionResult<ApiResult<bool>>> DeleteReserva(string id)
        {
            try
            {
                var item = await _context.ReservasEquipo.FindAsync(id);
                if (item == null) return ApiResult<bool>.Fail("Reserva no encontrada");
                _context.ReservasEquipo.Remove(item);
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        // =====================================================
        // REACTIVOS
        // =====================================================

        [HttpGet("reactivos")]
        public async Task<ActionResult<ApiResult<List<Reactivo>>>> GetReactivos()
        {
            try
            {
                var list = await _context.Reactivos.ToListAsync();
                return ApiResult<List<Reactivo>>.Ok(list);
            }
            catch (Exception ex) { return ApiResult<List<Reactivo>>.Fail(ex.Message); }
        }

        [HttpPost("reactivos")]
        public async Task<ActionResult<ApiResult<Reactivo>>> PostReactivo(Reactivo reactivo)
        {
            try
            {
                _context.Reactivos.Add(reactivo);
                await _context.SaveChangesAsync();
                return ApiResult<Reactivo>.Ok(reactivo);
            }
            catch (Exception ex) { return ApiResult<Reactivo>.Fail(ex.Message); }
        }

        [HttpPut("reactivos/{id}")]
        public async Task<ActionResult<ApiResult<bool>>> PutReactivo(string id, Reactivo reactivo)
        {
            if (id != reactivo.Id) return ApiResult<bool>.Fail("El ID no coincide");
            try
            {
                var existing = await _context.Reactivos.FindAsync(id);
                if (existing == null) return ApiResult<bool>.Fail("Reactivo no encontrado");
                existing.Nombre = reactivo.Nombre;
                existing.StockActual = reactivo.StockActual;
                existing.UnidadMedida = reactivo.UnidadMedida;
                existing.StockMinimo = reactivo.StockMinimo;
                existing.FechaCaducidad = reactivo.FechaCaducidad;
                existing.ProveedorComprador = reactivo.ProveedorComprador;
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }

        [HttpDelete("reactivos/{id}")]
        public async Task<ActionResult<ApiResult<bool>>> DeleteReactivo(string id)
        {
            try
            {
                var item = await _context.Reactivos.FindAsync(id);
                if (item == null) return ApiResult<bool>.Fail("Reactivo no encontrado");
                _context.Reactivos.Remove(item);
                await _context.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex) { return ApiResult<bool>.Fail(ex.Message); }
        }
    }
}


