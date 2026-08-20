namespace VetApp.Models;

/// <summary>
/// Clase abstracta base para cualquier persona relacionada a la clínica
/// (Dueño, Veterinario). Encapsula los datos y comportamiento comunes.
/// </summary>
public abstract class Persona
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string? Email { get; set; }

    protected Persona() { }

    protected Persona(string nombre, string apellido, string telefono)
    {
        Nombre = nombre;
        Apellido = apellido;
        Telefono = telefono;
    }

    protected Persona(string nombre, string apellido, string telefono, string email)
        : this(nombre, apellido, telefono)
    {
        Email = email;
    }

    public string NombreCompleto => $"{Nombre} {Apellido}";

    /// <summary>
    /// Método abstracto: cada clase derivada define su propio rol dentro de la clínica.
    /// </summary>
    public abstract string ObtenerRol();
}
