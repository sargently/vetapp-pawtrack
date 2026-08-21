using VetApp.Models;

namespace VetApp.Services;

/// <summary>
/// Implementación alternativa en memoria (sin base de datos). Útil para
/// levantar la app rápido en una demo sin tener SQL Server instalado.
/// Actívala en Program.cs registrando esta clase en vez de EfClinicaDataService.
/// </summary>
public class InMemoryClinicaDataService : IClinicaDataService
{
    private readonly List<Dueno> _duenos = new();
    private readonly List<Veterinario> _veterinarios = new();
    private readonly List<Mascota> _mascotas = new();
    private readonly List<Cita> _citas = new();

    private int _nextDuenoId = 1;
    private int _nextVetId = 1;
    private int _nextMascotaId = 1;
    private int _nextCitaId = 1;

    public InMemoryClinicaDataService()
    {
        SembrarDatos();
    }

    public List<Dueno> ObtenerDuenos() => _duenos;
    public List<Veterinario> ObtenerVeterinarios() => _veterinarios;
    public List<Mascota> ObtenerMascotas() => _mascotas;
    public List<Cita> ObtenerCitas() => _citas.OrderBy(c => c.FechaHora).ToList();

    public List<Cita> ObtenerCitasDeHoy() =>
        _citas.Where(c => c.FechaHora.Date == DateTime.Today)
              .OrderBy(c => c.FechaHora)
              .ToList();

    public Mascota? ObtenerMascotaPorId(int id) => _mascotas.FirstOrDefault(m => m.Id == id);
    public Dueno? ObtenerDuenoPorId(int id) => _duenos.FirstOrDefault(d => d.Id == id);
    public Veterinario? ObtenerVeterinarioPorId(int id) => _veterinarios.FirstOrDefault(v => v.Id == id);

    public void AgregarCita(Cita cita)
    {
        cita.Id = _nextCitaId++;
        _citas.Add(cita);
    }

    public void AgregarMascota(Mascota mascota)
    {
        mascota.Id = _nextMascotaId++;
        _mascotas.Add(mascota);
    }

    public void AgregarDueno(Dueno dueno)
    {
        dueno.Id = _nextDuenoId++;
        _duenos.Add(dueno);
    }

    public void AgregarVeterinario(Veterinario veterinario)
    {
        veterinario.Id = _nextVetId++;
        _veterinarios.Add(veterinario);
    }

    public void ActualizarEstadoCita(int citaId, EstadoCita nuevoEstado)
    {
        var cita = _citas.FirstOrDefault(c => c.Id == citaId);
        if (cita is not null) cita.Estado = nuevoEstado;
    }

    private void SembrarDatos()
    {
        var d1 = new Dueno("Gabriela", "Ramírez", "809-555-0110", "gabriela@correo.com", "Av. Independencia 45");
        d1.Id = _nextDuenoId++;
        var d2 = new Dueno("Luis", "Fermín", "809-555-0122");
        d2.Id = _nextDuenoId++;
        _duenos.AddRange(new[] { d1, d2 });

        var v1 = new Veterinario("Ana", "Cabrera", "809-555-0301", "ana@vetpaw.com", "Medicina General", "VET-1042");
        v1.Id = _nextVetId++;
        var v2 = new Veterinario("Carlos", "Peña", "809-555-0388", "Cirugía");
        v2.Id = _nextVetId++;
        _veterinarios.AddRange(new[] { v1, v2 });

        var m1 = new Mascota("Toby", "Perro", "Labrador", new DateTime(2021, 3, 12), d1.Id) { PesoKg = 24.5 };
        m1.Id = _nextMascotaId++;
        m1.AgregarVacuna("Rabia");
        var m2 = new Mascota("Mishi", "Gato", d2.Id) { PesoKg = 4.1 };
        m2.Id = _nextMascotaId++;
        _mascotas.AddRange(new[] { m1, m2 });

        AgregarCita(new Cita(DateTime.Today.AddHours(9), "Vacunación anual", m1.Id, v1.Id));
        AgregarCita(new Cita(DateTime.Today.AddHours(11).AddMinutes(30), "Control de peso", m2.Id, v2.Id, "Paciente en dieta"));
        AgregarCita(new Cita(DateTime.Today.AddHours(15), "Revisión post-cirugía", m1.Id, v2.Id));
    }
}
