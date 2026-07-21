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
    public class BitacorasController : ControllerBase
    {
        private readonly ZoologicoApiContext _context;

        public BitacorasController(ZoologicoApiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<List<Bitacora>>>> GetBitacoras()
        {
            try
            {
                var list = await _context.Bitacora
                    .OrderByDescending(b => b.FechaHora)
                    .Take(200) // limit to recent 200 logs
                    .ToListAsync();
                return ApiResult<List<Bitacora>>.Ok(list);
            }
            catch (Exception ex)
            {
                return ApiResult<List<Bitacora>>.Fail(ex.Message);
            }
        }
    }
}


