using Microsoft.EntityFrameworkCore;
using VetApp.Api.Data;
using VetApp.Models;

namespace VetApp.Api.Endpoints;

public static class DuenoEndpoints
{
    public static void MapDuenoEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/api/duenos").WithTags("Duenos");

        grupo.MapGet("/", async (VetAppDbContext db) =>
            await db.Duenos.AsNoTracking().OrderBy(d => d.Nombre).ToListAsync());

        grupo.MapGet("/{id:int}", async (int id, VetAppDbContext db) =>
            await db.Duenos.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id)
                is Dueno dueno ? Results.Ok(dueno) : Results.NotFound());

        grupo.MapPost("/", async (Dueno dueno, VetAppDbContext db) =>
        {
            db.Duenos.Add(dueno);
            await db.SaveChangesAsync();
            return Results.Created($"/api/duenos/{dueno.Id}", dueno);
        });
    }
}
