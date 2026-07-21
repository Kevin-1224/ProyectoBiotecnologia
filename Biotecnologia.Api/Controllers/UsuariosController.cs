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
    public class UsuariosController : ControllerBase
    {
        private readonly IRepository<Usuario> _repo;
        private readonly ZoologicoApiContext _context;

        public UsuariosController(IRepository<Usuario> repo, ZoologicoApiContext context)
        {
            _repo = repo;
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<List<Usuario>>>> GetUsuarios()
        {
            try
            {
                var list = await _context.Usuarios
                    .Include(u => u.Rol)
                    .Include(u => u.TipoIdentificacion)
                    .Include(u => u.Genero)
                    .ToListAsync();
                return ApiResult<List<Usuario>>.Ok(list);
            }
            catch (Exception ex)
            {
                return ApiResult<List<Usuario>>.Fail(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResult<Usuario>>> GetUsuario(string id)
        {
            try
            {
                var user = await _context.Usuarios
                    .Include(u => u.Rol)
                    .Include(u => u.TipoIdentificacion)
                    .Include(u => u.Genero)
                    .FirstOrDefaultAsync(u => u.Id == id);
                if (user == null) return ApiResult<Usuario>.Fail("Usuario no encontrado");
                return ApiResult<Usuario>.Ok(user);
            }
            catch (Exception ex)
            {
                return ApiResult<Usuario>.Fail(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult<Usuario>>> PostUsuario(Usuario usuario)
        {
            try
            {
                // Encrypt password before saving
                usuario.ContrasenaHash = SecurityHelper.HashPassword(usuario.ContrasenaHash);
                await _repo.AddAsync(usuario);
                await _repo.SaveChangesAsync();
                return ApiResult<Usuario>.Ok(usuario);
            }
            catch (Exception ex)
            {
                return ApiResult<Usuario>.Fail(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResult<bool>>> PutUsuario(string id, Usuario usuario)
        {
            if (id != usuario.Id) return ApiResult<bool>.Fail("El ID no coincide");

            try
            {
                var existing = await _context.Usuarios.FindAsync(id);
                if (existing == null) return ApiResult<bool>.Fail("Usuario no encontrado");

                // Update editable fields
                existing.Nombres = usuario.Nombres;
                existing.Apellidos = usuario.Apellidos;
                existing.Email = usuario.Email;
                existing.IdRol = usuario.IdRol;
                existing.IdTipoIdentificacion = usuario.IdTipoIdentificacion;
                existing.NumeroIdentificacion = usuario.NumeroIdentificacion;
                existing.IdGenero = usuario.IdGenero;
                existing.IntentosFallidos = usuario.IntentosFallidos;
                existing.CuentaBloqueada = usuario.CuentaBloqueada;

                // If password was updated, hash it; otherwise keep existing
                if (!string.IsNullOrEmpty(usuario.ContrasenaHash) && usuario.ContrasenaHash != existing.ContrasenaHash)
                {
                    existing.ContrasenaHash = SecurityHelper.HashPassword(usuario.ContrasenaHash);
                }

                await _repo.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                return ApiResult<bool>.Fail(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResult<bool>>> DeleteUsuario(string id)
        {
            try
            {
                var user = await _repo.GetByIdAsync(id);
                if (user == null) return ApiResult<bool>.Fail("Usuario no encontrado");

                _repo.Delete(user);
                await _repo.SaveChangesAsync();
                return ApiResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                return ApiResult<bool>.Fail(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResult<Usuario>>> Login([FromBody] LoginRequest request)
        {
            try
            {
                var user = await _context.Usuarios
                    .Include(u => u.Rol)
                    .FirstOrDefaultAsync(u => u.Email == request.Email);
                if (user == null)
                {
                    return ApiResult<Usuario>.Fail("Credenciales incorrectas");
                }

                // Check if account is locked
                if (user.CuentaBloqueada == true)
                {
                    return ApiResult<Usuario>.Fail("La cuenta está bloqueada. Contacte al administrador.");
                }

                if (!SecurityHelper.VerifyPassword(request.Contrasena, user.ContrasenaHash))
                {
                    // Increment failed attempts
                    user.IntentosFallidos++;
                    if (user.IntentosFallidos >= 5)
                    {
                        user.CuentaBloqueada = true;
                    }
                    await _context.SaveChangesAsync();
                    return ApiResult<Usuario>.Fail("Credenciales incorrectas");
                }

                // Reset failed attempts on successful login
                user.IntentosFallidos = 0;
                await _context.SaveChangesAsync();

                return ApiResult<Usuario>.Ok(user);
            }
            catch (Exception ex)
            {
                return ApiResult<Usuario>.Fail(ex.Message);
            }
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
    }
}


