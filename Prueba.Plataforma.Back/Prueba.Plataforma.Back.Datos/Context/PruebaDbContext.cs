using Microsoft.EntityFrameworkCore;
using Prueba.Plataforma.Back.Datos.Models.Operacion;
using Prueba.Plataforma.Back.Datos.Models.Seguridad;

namespace Prueba.Plataforma.Back.Datos.Context
{
    public class PruebaDbContext : DbContext
    {
        public PruebaDbContext(DbContextOptions<PruebaDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuario { get; set; } = default!;
        public DbSet<Equipo> Equipo { get; set; } = default!;
        public DbSet<Partido> Partido { get; set; } = default!;
        public DbSet<Gol> Gol { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Correo)
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Documento)
                .IsUnique();

            // SQL Server no permite múltiples rutas de cascade hacia la misma tabla
            modelBuilder.Entity<Partido>()
                .HasOne(p => p.LocalTeam)
                .WithMany()
                .HasForeignKey(p => p.LocalTeamId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Partido>()
                .HasOne(p => p.VisitanteTeam)
                .WithMany()
                .HasForeignKey(p => p.VisitanteTeamId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Gol>()
                .HasOne(g => g.Partido)
                .WithMany()
                .HasForeignKey(g => g.PartidoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Gol>()
                .HasOne(g => g.Equipo)
                .WithMany()
                .HasForeignKey(g => g.EquipoId)
                .OnDelete(DeleteBehavior.NoAction);

            base.OnModelCreating(modelBuilder);
        }
    }
}