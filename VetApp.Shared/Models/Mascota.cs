using System.ComponentModel.DataAnnotations.Schema;

namespace VetApp.Models;

public class Mascota
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty;
    public string Raza { get; set; } = string.Empty;
    public DateTime? FechaNacimiento { get; set; }
    public double PesoKg { get; set; }
    public int DuenoId { get; set; }

    // Historial de vacunas: se maneja en memoria por ahora.
    // Para persistirlo, conviene una tabla propia Vacuna(MascotaId, Nombre, Fecha).
    [NotMapped]
    public List<string> Vacunas { get; set; } = new();

    public Mascota() { }

    public Mascota(string nombre, string especie, int duenoId)
    {
        Nombre = nombre;
        Especie = especie;
        DuenoId = duenoId;
    }

    public Mascota(string nombre, string especie, string raza, DateTime fechaNacimiento, int duenoId)
        : this(nombre, especie, duenoId)
    {
        Raza = raza;
        FechaNacimiento = fechaNacimiento;
    }

    /// <summary>Sobrecarga: edad calculada respecto a hoy.</summary>
    public int CalcularEdad()
    {
        if (FechaNacimiento is null) return 0;
        return CalcularEdad(FechaNacimiento.Value, DateTime.Today);
    }

    /// <summary>Sobrecarga: edad calculada respecto a una fecha de referencia dada.</summary>
    public int CalcularEdad(DateTime fechaReferencia)
    {
        if (FechaNacimiento is null) return 0;
        return CalcularEdad(FechaNacimiento.Value, fechaReferencia);
    }

    private static int CalcularEdad(DateTime nacimiento, DateTime referencia)
    {
        int edad = referencia.Year - nacimiento.Year;
        if (nacimiento.Date > referencia.AddYears(-edad)) edad--;
        return Math.Max(edad, 0);
    }

    public void AgregarVacuna(string vacuna) => Vacunas.Add(vacuna);
}
