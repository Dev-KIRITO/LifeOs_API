using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ToDoList.Models.Entities;

namespace ToDoList.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Tarefa> Tarefas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Projeto> Projetos { get; set; }
        public DbSet<Habito> Habitos { get; set; }
        public DbSet<HabitoRegistro> HabitoRegistros { get; set; }
        public DbSet<EventoAgenda> Eventos { get; set; }
        public DbSet<ItemCompra> ItemCompras { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Usuario - TODO USUÁRIO É ADMINISTRADOR DA PRÓPRIA CONTA
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Declara que todo usuário criado é Administrador (libera permissão direto ao criar a conta)
            modelBuilder.Entity<Usuario>()
                .Property(u => u.Role)
                .HasDefaultValue("Administrador")
                .IsRequired()
                .HasMaxLength(30);

            modelBuilder.Entity<Usuario>()
                .Property(u => u.Perfil)
                .HasDefaultValue("Administrador")
                .IsRequired()
                .HasMaxLength(30);

            // Tarefa
            modelBuilder.Entity<Tarefa>()
                .HasOne(t => t.Usuario)
                .WithMany(u => u.Tarefas)
                .HasForeignKey(t => t.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Tarefa>()
                .HasOne(t => t.Categoria)
                .WithMany(c => c.Tarefas)
                .HasForeignKey(t => t.CategoriaId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Tarefa>()
                .HasOne(t => t.Projeto)
                .WithMany(p => p.Tarefas)
                .HasForeignKey(t => t.ProjetoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Tarefa>()
                .HasIndex(t => new { t.UsuarioId, t.Status });
            modelBuilder.Entity<Tarefa>()
                .HasIndex(t => new { t.UsuarioId, t.DataVencimento });

            // Comentario
            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Tarefa)
                .WithMany(t => t.Comentarios)
                .HasForeignKey(c => c.TarefaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Usuario)
                .WithMany(u => u.Comentarios)
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);

            // Categoria
            modelBuilder.Entity<Categoria>()
                .HasOne(c => c.Usuario)
                .WithMany(u => u.Categorias)
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Categoria>()
                .HasIndex(c => new { c.UsuarioId, c.Nome })
                .IsUnique();

            // Projeto
            modelBuilder.Entity<Projeto>()
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Projetos)
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Projeto>()
                .HasIndex(p => new { p.UsuarioId, p.Nome })
                .IsUnique();

            // Habito
            modelBuilder.Entity<Habito>()
                .HasOne(h => h.Usuario)
                .WithMany(u => u.Habitos)
                .HasForeignKey(h => h.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Habito>()
                .HasIndex(h => new { h.UsuarioId, h.Nome })
                .IsUnique();

            // HabitoRegistro - DateOnly converter
            var dateOnlyConverter = new ValueConverter<DateOnly, DateTime>(
                d => d.ToDateTime(TimeOnly.MinValue),
                d => DateOnly.FromDateTime(d));
            modelBuilder.Entity<HabitoRegistro>()
                .Property(r => r.Data)
                .HasConversion(dateOnlyConverter);
            modelBuilder.Entity<HabitoRegistro>()
                .HasOne(r => r.Habito)
                .WithMany(h => h.Registros)
                .HasForeignKey(r => r.HabitoId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<HabitoRegistro>()
                .HasIndex(r => new { r.HabitoId, r.Data })
                .IsUnique();

            // EventoAgenda
            modelBuilder.Entity<EventoAgenda>()
                .HasOne(e => e.Usuario)
                .WithMany(u => u.Eventos)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<EventoAgenda>()
                .HasIndex(e => new { e.UsuarioId, e.DataInicio });

            // ItemCompra
            modelBuilder.Entity<ItemCompra>()
                .HasOne(i => i.Usuario)
                .WithMany(u => u.ItemCompras)
                .HasForeignKey(i => i.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ItemCompra>()
                .HasOne(i => i.Categoria)
                .WithMany(c => c.ItemCompras)
                .HasForeignKey(i => i.CategoriaId)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<ItemCompra>()
                .HasIndex(i => new { i.UsuarioId, i.Comprado });
            modelBuilder.Entity<ItemCompra>()
                .Property(i => i.Quantidade)
                .HasPrecision(10, 2);
        }
    }
}