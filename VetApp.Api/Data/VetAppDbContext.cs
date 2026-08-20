using Microsoft.EntityFrameworkCore;
using VetApp.Models;

namespace VetApp.Api.Data;

public class VetAppDbContext : DbContext
{
    public VetAppDbContext(DbContextOptions<VetAppDbContext> options) : base(options) { }

    public DbSet<Dueno> Duenos => Set<Dueno>();
    public DbSet<Veterinario> Veterinarios => Set<Veterinario>();
    public DbSet<Mascota> Mascotas => Set<Mascota>();
    public DbSet<Cita> Citas => Set<Cita>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Persona es abstracta: Dueno y Veterinario se mapean con
        // TPH (Table-per-Hierarchy) en una sola tabla "Personas" con
        // una columna discriminadora "TipoPersona".
        modelBuilder.Entity<Persona>()
            .ToTable("Personas")
            .HasDiscriminator<string>("TipoPersona")
            .HasValue<Dueno>("Dueno")
            .HasValue<Veterinario>("Veterinario");

        modelBuilder.Entity<Persona>().Property(p => p.Nombre).HasMaxLength(80).IsRequired();
        modelBuilder.Entity<Persona>().Property(p => p.Apellido).HasMaxLength(80).IsRequired();
        modelBuilder.Entity<Persona>().Property(p => p.Telefono).HasMaxLength(30).IsRequired();

        modelBuilder.Entity<Mascota>()
            .HasOne<Dueno>()
            .WithMany()
            .HasForeignKey(m => m.DuenoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Cita>()
            .HasOne<Mascota>()
            .WithMany()
            .HasForeignKey(c => c.MascotaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Cita>()
            .HasOne<Veterinario>()
            .WithMany()
            .HasForeignKey(c => c.VeterinarioId)
            .OnDelete(DeleteBehavior.Restrict);

        // Guarda el enum como texto ("Programada", "Completada"...) en vez de int,
        // para que la tabla sea legible directamente en SQL Server.
        modelBuilder.Entity<Cita>()
            .Property(c => c.Estado)
            .HasConversion<string>()
            .HasMaxLength(20);
    }
}
