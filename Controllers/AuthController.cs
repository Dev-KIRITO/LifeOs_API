using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Models.DTOs.Auth;
using ToDoList.Models.DTOs.UsuarioDto;
using ToDoList.Services;

namespace ToDoList.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly AuthService _authService;
        private readonly UsuarioService _usuarioService;


        public AuthController(AppDbContext context, AuthService authservice, UsuarioService usuarioservice)
        {
            _context = context;
            _authService = authservice;
            _usuarioService = usuarioservice;
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioResponseDto>> GetById(Guid id)
        {
            var usuario = await _usuarioService.GetByIdAsync(id);
            return usuario is not null ? Ok(usuario) : NotFound();
        }

        [HttpPost("Register")]
        public async Task<ActionResult<UsuarioResponseDto>> Post(UsuarioCreateDto dto)
        {
            try
            {
                var novoUsuario = await _usuarioService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = novoUsuario.Id }, novoUsuario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            // Busca o usuário pelo e-mail (case-insensitive + trim)
            var emailNorm = dto.Email.Trim().ToLower();
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email.ToLower() == emailNorm);

            // Verifica se o usuário existe e se a senha (Hash) é válida
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.PasswordHash))
            {
                return Unauthorized(new { message = "E-mail ou senha inválidos." });
            }

            // Gera o Token JWT usando o serviço que criamos
            var token = _authService.GerarToken(usuario);

            return Ok(new
            {
                token = token,
                usuario = new { usuario.Id, usuario.Nome, usuario.Email }
            });
        }
    }
}
