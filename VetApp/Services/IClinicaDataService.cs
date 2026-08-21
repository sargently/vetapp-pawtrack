using VetApp.Models;

namespace VetApp.Services;

/// <summary>
/// Contrato de la capa de acceso a datos. Las páginas Razor solo conocen
/// esta interfaz, nunca el DbContext directamente.
/// </summary>
public interface IClinicaDataService
{
    List<Dueno> ObtenerDuenos();
    List<Veterinario> ObtenerVeterinarios();
    List<Mascota> ObtenerMascotas();
    List<Cita> ObtenerCitas();
    List<Cita> ObtenerCitasDeHoy();

    Mascota? ObtenerMascotaPorId(int id);
    Dueno? ObtenerDuenoPorId(int id);
    Veterinario? ObtenerVeterinarioPorId(int id);

    void AgregarCita(Cita cita);
    void AgregarMascota(Mascota mascota);
    void AgregarDueno(Dueno dueno);
    void AgregarVeterinario(Veterinario veterinario);
    void ActualizarEstadoCita(int citaId, EstadoCita nuevoEstado);
}
