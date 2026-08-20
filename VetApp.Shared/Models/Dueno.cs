using System.ComponentModel.DataAnnotations.Schema;

namespace VetApp.Models;

public class Dueno : Persona
{
    public string Direccion { get; set; } = string.Empty;

    // La relación real con sus mascotas vive en Mascota.DuenoId (FK).
    // Esta lista no se mapea a la base de datos.
    [NotMapped]
    public List<int> MascotasIds { get; set; } = new();

    public Dueno() { }

    public Dueno(string nombre, string apellido, string telefono)
        : base(nombre, apellido, telefono) { }

    public Dueno(string nombre, string apellido, string telefono, string email, string direccion)
        : base(nombre, apellido, telefono, email)
    {
        Direccion = direccion;
    }

    public override string ObtenerRol() => "Dueño";
}
