using Microsoft.EntityFrameworkCore;
using VetApp.Api.Data;
using VetApp.Models;

namespace VetApp.Api.Endpoints;

public static class VeterinarioEndpoints
{
    public static void MapVeterinarioEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/api/veterinarios").WithTags("Veterinarios");

        grupo.MapGet("/", async (VetAppDbContext db) =>
            await db.Veterinarios.AsNoTracking().OrderBy(v => v.Nombre).ToListAsync());

        grupo.MapGet("/{id:int}", async (int id, VetAppDbContext db) =>
            await db.Veterinarios.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id)
                is Veterinario vet ? Results.Ok(vet) : Results.NotFound());

        grupo.MapPost("/", async (Veterinario vet, VetAppDbContext db) =>
        {
            db.Veterinarios.Add(vet);
            await db.SaveChangesAsync();
            return Results.Created($"/api/veterinarios/{vet.Id}", vet);
        });
    }
}
