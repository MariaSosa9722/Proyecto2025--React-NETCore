using Domain.DTO;
using Microsoft.AspNetCore.Mvc;
using WepApi91.Services;

namespace WepApi91.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioServices _usuarioServices;

        public UsuariosController(IUsuarioServices usuarioServices)
        {
            _usuarioServices = usuarioServices;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerLista()
        {
            var result = await _usuarioServices.ObtenerUsuarios();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerUsuario(int id)
        {
            var result = await _usuarioServices.ObtenerUsuario(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] UsuarioResponse request)
        {
            var result = await _usuarioServices.CrearUsuario(request);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] UsuarioResponse request)
        {
            var result = await _usuarioServices.ActualizarUsuario(id, request);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var result = await _usuarioServices.EliminarUsuario(id);
            return Ok(result);
        }

      
    }

   
}