using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Models.DTOs.UsuarioDto;
using ToDoList.Services;

namespace ToDoList.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsuariosController(UsuarioService usuarioService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<UsuarioResponseDto>>> Get() =>
            Ok(await usuarioService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioResponseDto>> GetById(Guid id)
        {
            var usuario = await usuarioService.GetByIdAsync(id);
            return usuario is not null ? Ok(usuario) : NotFound();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(Guid id, UsuarioUpdateDto dto)
        {
            var usuarioId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (usuarioId != id) return Forbid();

            var (usuario, erro) = await usuarioService.AtualizarAsync(id, dto);
            if (erro != null) return BadRequest(new { message = erro });
            return usuario is null ? NotFound() : Ok(usuario);
        }
    }
}
