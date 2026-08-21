using System.Net.Http.Json;
using VetApp.Models;

namespace VetApp.Services;

/// <summary>
/// Implementación distribuida: la capa de presentación (este proyecto Blazor)
/// no toca la base de datos directamente. Llama a VetApp.Api por HTTP, que es
/// un proceso/servicio separado y el único que habla con SQL Server.
/// </summary>
public class ApiClinicaDataService : IClinicaDataService
{
    private readonly HttpClient _http;

    public ApiClinicaDataService(HttpClient http)
    {
        _http = http;
    }

    public List<Dueno> ObtenerDuenos() =>
        _http.GetFromJsonAsync<List<Dueno>>("api/duenos").GetAwaiter().GetResult() ?? new();

    public List<Veterinario> ObtenerVeterinarios() =>
        _http.GetFromJsonAsync<List<Veterinario>>("api/veterinarios").GetAwaiter().GetResult() ?? new();

    public List<Mascota> ObtenerMascotas() =>
        _http.GetFromJsonAsync<List<Mascota>>("api/mascotas").GetAwaiter().GetResult() ?? new();

    public List<Cita> ObtenerCitas() =>
        _http.GetFromJsonAsync<List<Cita>>("api/citas").GetAwaiter().GetResult() ?? new();

    public List<Cita> ObtenerCitasDeHoy() =>
        _http.GetFromJsonAsync<List<Cita>>("api/citas/hoy").GetAwaiter().GetResult() ?? new();

    public Mascota? ObtenerMascotaPorId(int id) => ObtenerOAlgo<Mascota>($"api/mascotas/{id}");

    public Dueno? ObtenerDuenoPorId(int id) => ObtenerOAlgo<Dueno>($"api/duenos/{id}");

    public Veterinario? ObtenerVeterinarioPorId(int id) => ObtenerOAlgo<Veterinario>($"api/veterinarios/{id}");

    private T? ObtenerOAlgo<T>(string url) where T : class
    {
        try
        {
            return _http.GetFromJsonAsync<T>(url).GetAwaiter().GetResult();
        }
        catch (HttpRequestException)
        {
            return null; // 404 u otro error de red: se trata como "no encontrado"
        }
    }

    public void AgregarCita(Cita cita) =>
        _http.PostAsJsonAsync("api/citas", cita).GetAwaiter().GetResult();

    public void AgregarMascota(Mascota mascota) =>
        _http.PostAsJsonAsync("api/mascotas", mascota).GetAwaiter().GetResult();

    public void AgregarDueno(Dueno dueno) =>
        _http.PostAsJsonAsync("api/duenos", dueno).GetAwaiter().GetResult();

    public void AgregarVeterinario(Veterinario veterinario) =>
        _http.PostAsJsonAsync("api/veterinarios", veterinario).GetAwaiter().GetResult();

    public void ActualizarEstadoCita(int citaId, EstadoCita nuevoEstado) =>
        _http.PatchAsJsonAsync($"api/citas/{citaId}/estado", nuevoEstado.ToString()).GetAwaiter().GetResult();
}
