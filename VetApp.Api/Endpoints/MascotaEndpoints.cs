using Microsoft.EntityFrameworkCore;
using VetApp.Api.Data;
using VetApp.Models;

namespace VetApp.Api.Endpoints;

public static class MascotaEndpoints
{
    public static void MapMascotaEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/api/mascotas").WithTags("Mascotas");

        grupo.MapGet("/", async (VetAppDbContext db) =>
            await db.Mascotas.AsNoTracking().OrderBy(m => m.Nombre).ToListAsync());

        grupo.MapGet("/{id:int}", async (int id, VetAppDbContext db) =>
            await db.Mascotas.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id)
                is Mascota mascota ? Results.Ok(mascota) : Results.NotFound());

        grupo.MapPost("/", async (Mascota mascota, VetAppDbContext db) =>
        {
            db.Mascotas.Add(mascota);
            await db.SaveChangesAsync();
            return Results.Created($"/api/mascotas/{mascota.Id}", mascota);
        });
    }
}
