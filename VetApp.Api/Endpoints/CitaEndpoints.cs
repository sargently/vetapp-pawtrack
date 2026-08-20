using Microsoft.EntityFrameworkCore;
using VetApp.Api.Data;
using VetApp.Models;

namespace VetApp.Api.Endpoints;

public static class CitaEndpoints
{
    public static void MapCitaEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/api/citas").WithTags("Citas");

        grupo.MapGet("/", async (VetAppDbContext db) =>
            await db.Citas.AsNoTracking().OrderBy(c => c.FechaHora).ToListAsync());

        grupo.MapGet("/hoy", async (VetAppDbContext db) =>
        {
            var hoy = DateTime.Today;
            return await db.Citas.AsNoTracking()
                .Where(c => c.FechaHora.Date == hoy)
                .OrderBy(c => c.FechaHora)
                .ToListAsync();
        });

        grupo.MapPost("/", async (Cita cita, VetAppDbContext db) =>
        {
            db.Citas.Add(cita);
            await db.SaveChangesAsync();
            return Results.Created($"/api/citas/{cita.Id}", cita);
        });
    }
}
