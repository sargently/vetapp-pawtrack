using VetApp.Components;
using VetApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Arquitectura distribuida: la presentación llama a VetApp.Api por HTTP en
// vez de acceder a la base de datos directamente. Ambos son procesos
// independientes que se pueden desplegar por separado.
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5201/";
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });
builder.Services.AddScoped<IClinicaDataService, ApiClinicaDataService>();

// Alternativa sin API/BD para demos rápidas (ver Services/InMemoryClinicaDataService.cs):
// builder.Services.AddSingleton<IClinicaDataService, InMemoryClinicaDataService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
