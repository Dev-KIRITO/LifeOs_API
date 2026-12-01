using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Models.DTOs.UsuarioDto;

namespace ToDoList.Services
{
    public class UsuarioService(AppDbContext context)
    {
        public async Task<List<UsuarioResponseDto>> GetAllAsync()
        {
            var usuarios = await context.Usuarios
                //.Include(u => u.Tarefas)
                .AsNoTracking()
                .ToListAsync();

            return usuarios.Select(u => u.ToResponse()).ToList();
        }

        public async Task<UsuarioResponseDto?> GetByIdAsync(Guid id)
        {
            var usuario = await context.Usuarios
                    //.Include(u => u.Tarefas)
                    .FirstOrDefaultAsync(u => u.Id == id);

            return usuario?.ToResponse();
        }

        public async Task<UsuarioResponseDto> CreateAsync(UsuarioCreateDto dto)
        {
            var emailNorm = dto.Email.Trim().ToLower();
            var emailExiste = await context.Usuarios
                .AnyAsync(u => u.Email.ToLower() == emailNorm);

            if (emailExiste)
            {
                throw new InvalidOperationException("Este e-mail já está sendo utilizado");
            }

            var usuario = dto.ToEntity();

            usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha);

            context.Usuarios.Add(usuario);
            await context.SaveChangesAsync();

            return usuario.ToResponse();
        }

        public async Task<(UsuarioResponseDto? dto, string? erro)> AtualizarAsync(Guid id, UsuarioUpdateDto dto)
        {
            var usuario = await context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
            if (usuario is null) return (null, null);

            var emailNorm = dto.Email.Trim().ToLower();
            var emailExiste = await context.Usuarios
                .AnyAsync(u => u.Id != id && u.Email.ToLower() == emailNorm);
            if (emailExiste)
                return (null, "Este e-mail já está sendo utilizado");

            usuario.Nome = dto.Nome.Trim();
            usuario.Email = emailNorm;
            await context.SaveChangesAsync();

            return (usuario.ToResponse(), null);
        }

        public async Task<(bool ok, string? erro)> TrocarSenhaAsync(Guid id, string senhaAtual, string novaSenha)
        {
            var usuario = await context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
            if (usuario is null) return (false, null);

            if (!BCrypt.Net.BCrypt.Verify(senhaAtual, usuario.PasswordHash))
                return (false, "Senha atual incorreta.");

            usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(novaSenha);
            await context.SaveChangesAsync();

            return (true, null);
        }

    }
}
