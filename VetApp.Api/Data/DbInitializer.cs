using Microsoft.EntityFrameworkCore;
using VetApp.Models;

namespace VetApp.Api.Data;

public static class DbInitializer
{
    /// <summary>
    /// Aplica migraciones pendientes y, si la base está vacía, la llena con
    /// datos de ejemplo para poder probar la aplicación de inmediato.
    /// </summary>
    public static void Seed(VetAppDbContext context)
    {
        context.Database.Migrate();

        if (context.Duenos.Any()) return;

        var d1 = new Dueno("Gabriela", "Ramírez", "809-555-0110", "gabriela@correo.com", "Av. Independencia 45");
        var d2 = new Dueno("Luis", "Fermín", "809-555-0122");
        context.Duenos.AddRange(d1, d2);

        var v1 = new Veterinario("Ana", "Cabrera", "809-555-0301", "ana@vetpaw.com", "Medicina General", "VET-1042");
        var v2 = new Veterinario("Carlos", "Peña", "809-555-0388", "Cirugía");
        context.Veterinarios.AddRange(v1, v2);

        // Se guarda primero para obtener los Id generados por la base de datos
        // antes de crear las mascotas y citas que dependen de ellos.
        context.SaveChanges();

        var m1 = new Mascota("Toby", "Perro", "Labrador", new DateTime(2021, 3, 12), d1.Id) { PesoKg = 24.5 };
        var m2 = new Mascota("Mishi", "Gato", d2.Id) { PesoKg = 4.1 };
        context.Mascotas.AddRange(m1, m2);
        context.SaveChanges();

        context.Citas.AddRange(
            new Cita(DateTime.Today.AddHours(9), "Vacunación anual", m1.Id, v1.Id),
            new Cita(DateTime.Today.AddHours(11).AddMinutes(30), "Control de peso", m2.Id, v2.Id, "Paciente en dieta"),
            new Cita(DateTime.Today.AddHours(15), "Revisión post-cirugía", m1.Id, v2.Id)
        );
        context.SaveChanges();
    }
}
