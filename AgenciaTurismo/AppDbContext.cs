using Microsoft.EntityFrameworkCore;
using AgenciaTurismo.Models;

namespace AgenciaTurismo
{
    public class AppDbContext : DbContext
    {
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Destino> Destinos => Set<Destino>();
        public DbSet<PacoteTuristico> Pacotes => Set<PacoteTuristico>();
        public DbSet<Reserva> Reservas => Set<Reserva>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<PacoteTuristico>()
                .HasMany(p => p.Destinos)
                .WithMany();
            
            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Cliente)
                .WithMany(c => c.Reservas)
                .HasForeignKey(r => r.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.PacoteTuristico)
                .WithMany(p => p.Reservas)
                .HasForeignKey(r => r.PacoteTuristicoId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<Reserva>()
                .HasIndex(r => new { r.ClienteId, r.PacoteTuristicoId, r.DataReserva })
                .IsUnique();
            
            modelBuilder.Entity<PacoteTuristico>()
                .HasQueryFilter(p => !p.IsDeleted);

            modelBuilder.Entity<Cliente>()
                .HasQueryFilter(c => !c.IsDeleted);

            modelBuilder.Entity<Reserva>()
                .HasQueryFilter(r => !r.Cliente.IsDeleted && !r.PacoteTuristico.IsDeleted);
        }
    }

    public static class DemoSeed
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Clientes.Any()) return;

            var clientes = new[]
            {
                new Cliente { Nome = "Ana Silva",   Email = "ana@teste.com" },
                new Cliente { Nome = "Bruno Costa", Email = "bruno@teste.com" }
            };

            var destinos = new[]
            {
                new Destino { Cidade = "Rio de Janeiro", Pais = "Brasil" },
                new Destino { Cidade = "Lisboa",         Pais = "Portugal" },
                new Destino { Cidade = "Cusco",          Pais = "Peru" }
            };

            var pacote1 = new PacoteTuristico
            {
                Titulo = "Trilha Inca",
                DataInicio = DateTime.Today.AddDays(30),
                CapacidadeMaxima = 2,
                Preco = 3500M,
                Destinos = new List<Destino> { destinos[2] }
            };

            var pacote2 = new PacoteTuristico
            {
                Titulo = "Carnaval RJ",
                DataInicio = DateTime.Today.AddDays(120),
                CapacidadeMaxima = 3,
                Preco = 2800M,
                Destinos = new List<Destino> { destinos[0] }
            };

            db.AddRange(clientes);
            db.AddRange(destinos);
            db.AddRange(pacote1, pacote2);
            db.SaveChanges();
        }
    }
}
