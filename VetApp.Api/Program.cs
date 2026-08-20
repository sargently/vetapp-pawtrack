using Microsoft.EntityFrameworkCore;
using VetApp.Api.Data;
using VetApp.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContextFactory<VetAppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

// El DbContext "de trabajo" para las peticiones HTTP normales (scoped).
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IDbContextFactory<VetAppDbContext>>().CreateDbContext());

builder.Services.AddEndpointsApiExplorer();

// Permite que el frontend Blazor (otro proceso/puerto) llame a esta API.
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<VetAppDbContext>>();
    using var context = factory.CreateDbContext();
    DbInitializer.Seed(context);
}

app.UseCors();

app.MapDuenoEndpoints();
app.MapVeterinarioEndpoints();
app.MapMascotaEndpoints();
app.MapCitaEndpoints();

app.Run();
