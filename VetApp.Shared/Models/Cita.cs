namespace VetApp.Models;

public class Cita
{
    public int Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public int MascotaId { get; set; }
    public int VeterinarioId { get; set; }
    public EstadoCita Estado { get; set; } = EstadoCita.Programada;
    public string? Notas { get; set; }

    public Cita() { }

    public Cita(DateTime fechaHora, string motivo, int mascotaId, int veterinarioId)
    {
        FechaHora = fechaHora;
        Motivo = motivo;
        MascotaId = mascotaId;
        VeterinarioId = veterinarioId;
    }

    public Cita(DateTime fechaHora, string motivo, int mascotaId, int veterinarioId, string notas)
        : this(fechaHora, motivo, mascotaId, veterinarioId)
    {
        Notas = notas;
    }
}
