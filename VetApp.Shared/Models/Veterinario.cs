namespace VetApp.Models;

public class Veterinario : Persona
{
    public string Especialidad { get; set; } = "Medicina General";
    public string NumeroLicencia { get; set; } = string.Empty;

    public Veterinario() { }

    public Veterinario(string nombre, string apellido, string telefono, string especialidad)
        : base(nombre, apellido, telefono)
    {
        Especialidad = especialidad;
    }

    public Veterinario(string nombre, string apellido, string telefono, string email, string especialidad, string numeroLicencia)
        : base(nombre, apellido, telefono, email)
    {
        Especialidad = especialidad;
        NumeroLicencia = numeroLicencia;
    }

    public override string ObtenerRol() => "Veterinario";
}
