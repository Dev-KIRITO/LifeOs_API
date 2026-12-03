using System.Security.Claims;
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
        private static readonly string DummyPasswordHash = BCrypt.Net.BCrypt.HashPassword("senha-ficticia-para-timing");

        private readonly AppDbContext _context;
        private readonly AuthService _authService;
        private readonly UsuarioService _usuarioService;
        private readonly IConfiguration _config;


        public AuthController(AppDbContext context, AuthService authservice, UsuarioService usuarioservice,
            IConfiguration config)
        {
            _context = context;
            _authService = authservice;
            _usuarioService = usuarioservice;
            _config = config;
        }

        private static string CookieName(IConfiguration config) =>
            config[AuthCookieDefaults.ConfigurationKey] ?? AuthCookieDefaults.Name;

        private CookieOptions BuildCookieOptions(DateTimeOffset? expires = null)
        {
            var sameSiteRaw = _config["Auth:SameSite"]?.Trim();
            var sameSite = sameSiteRaw?.ToUpperInvariant() switch
            {
                "NONE" => SameSiteMode.None,
                "STRICT" => SameSiteMode.Strict,
                _ => SameSiteMode.Lax
            };

            var secureRaw = _config["Auth:Secure"]?.Trim();
            var secure = secureRaw?.ToUpperInvariant() switch
            {
                "TRUE" => true,
                "FALSE" => false,
                // Auto: Secure apenas quando a requisição chega por HTTPS.
                // Em Docker/HTTP local (http://localhost:5026) o navegador
                // descartaria um cookie Secure — por isso segue Request.IsHttps.
                _ => Request.IsHttps
            };

            // SameSite=None só é aceito pelo navegador com Secure;
            // em HTTP puro o cookie não será enviado de qualquer forma.
            if (sameSite == SameSiteMode.None)
                secure = true;

            var options = new CookieOptions
            {
                HttpOnly = true,
                SameSite = sameSite,
                Secure = secure,
                Path = _config["Auth:CookiePath"] ?? "/",
                IsEssential = true
            };

            if (expires.HasValue)
                options.Expires = expires;

            return options;
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioResponseDto>> GetById(Guid id)
        {
            var usuarioId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (usuarioId != id) return Forbid();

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
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Não foi possível criar a conta. Tente novamente mais tarde." });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            // Busca o usuário pelo e-mail (case-insensitive + trim)
            var emailNorm = dto.Email.Trim().ToLower();
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email.ToLower() == emailNorm);

            // Sempre executa o BCrypt.Verify para evitar timing attack (enumeração de usuários)
            var hashParaVerificar = usuario?.PasswordHash ?? DummyPasswordHash;
            var senhaValida = BCrypt.Net.BCrypt.Verify(dto.Senha, hashParaVerificar);

            if (usuario == null || !senhaValida)
            {
                return Unauthorized(new { message = "E-mail ou senha inválidos." });
            }

            // Gera o Token JWT usando o serviço que criamos
            var token = _authService.GerarToken(usuario);

            // Cookie HttpOnly com expiração alinhada ao JWT emitido
            var jwtValidTo = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler()
                .ReadJwtToken(token).ValidTo;
            var cookieExpires = new DateTimeOffset(DateTime.SpecifyKind(jwtValidTo, DateTimeKind.Utc));

            Response.Cookies.Append(CookieName(_config), token, BuildCookieOptions(cookieExpires));

            return Ok(new
            {
                token = token,
                usuario = new { usuario.Id, usuario.Nome, usuario.Email }
            });
        }

        [Authorize]
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete(CookieName(_config), BuildCookieOptions());
            return NoContent();
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<UsuarioResponseDto>> Me()
        {
            var usuarioId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var usuario = await _usuarioService.GetByIdAsync(usuarioId);
            return usuario is not null ? Ok(usuario) : NotFound();
        }

        [Authorize]
        [HttpPost("trocar-senha")]
        public async Task<IActionResult> TrocarSenha([FromBody] TrocarSenhaDto dto)
        {
            var usuarioId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var (ok, erro) = await _usuarioService.TrocarSenhaAsync(usuarioId, dto.SenhaAtual, dto.NovaSenha);

            if (erro != null) return BadRequest(new { message = erro });
            return ok ? NoContent() : NotFound();
        }
    }
}
