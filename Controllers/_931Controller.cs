using ABMLiqSueldos.Models;
using ABMLiqSueldos.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ABMLiqSueldos.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class _931Controller : ControllerBase
    {
        private readonly _931Repository _repo;
        public _931Controller(_931Repository _931Repository)
        {
            _repo = _931Repository;
        }

        [HttpGet(Name = "Valores")]
        public async Task<IActionResult> ABM_931Seleccionar()
        {
            var data = await _repo.ABM_931Seleccionar();
            return Ok(data);
        }
        [HttpPut]
        public async Task<IActionResult> Actualizar([FromBody] _931 request)
        {
            try
            {
                
                int idUsuario = int.Parse(
                                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                                );
                var filas = await _repo.ABM_931Actualizar(
                    request.id,
                    request.valor,
                   idUsuario
                );

                if (filas > 0)
                    return Ok(new
                    {
                        mensaje = "Actualizado correctamente"
                    });
            

                return NotFound(new
                {
                    mensaje = "No se encontró el registro"
                });
        }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = ex.Message
                });
            }
        }
    }
}
