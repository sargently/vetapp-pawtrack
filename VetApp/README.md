# PawTrack — Agenda de Citas para Veterinaria

Proyecto Final — Programación Orientada a Objetos
**Autora:** Gabriela Aidil Ramírez Castillo

Sistema de gestión para una clínica veterinaria: control de mascotas, dueños,
veterinarios y citas médicas.

## Arquitectura distribuida — dos servicios independientes

```
VetApp.Shared/   → Modelos de dominio compartidos (Persona, Dueno, Veterinario, Mascota, Cita)
VetApp.Api/      → Web API (ASP.NET Core + EF Core + SQL Server). Es el ÚNICO
                    proceso que toca la base de datos. Expone /api/duenos,
                    /api/veterinarios, /api/mascotas, /api/citas.
VetApp/          → Frontend Blazor. No conoce SQL Server ni EF Core: solo
                    conoce IClinicaDataService y llama a VetApp.Api por HTTP.
```

Estos dos servicios (`VetApp.Api` y `VetApp`) se ejecutan como **procesos separados**,
cada uno en su propio puerto, y se pueden desplegar en máquinas distintas —
eso es lo que satisface el requisito de arquitectura distribuida.

## Cómo ejecutar (dos terminales)

Requisitos: .NET SDK 10, SQL Server accesible, `dotnet-ef` instalado
(`dotnet tool install --global dotnet-ef`).

**Terminal 1 — la API (arranca primero):**
```bash
cd VetApp.Api
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```
Queda escuchando en `http://localhost:5201`. Puedes ver los endpoints en
`http://localhost:5201/swagger`. Al iniciar crea la base de datos y siembra
datos de ejemplo si está vacía.

**Terminal 2 — el frontend Blazor:**
```bash
cd VetApp
dotnet restore
dotnet run
```
Abre la URL que te muestre la consola (normalmente `http://localhost:5000`).
Si cambias el puerto de la API, ajusta `ApiBaseUrl` en `VetApp/appsettings.json`.

## Alternativa sin base de datos (solo para probar el frontend rápido)

En `VetApp/Program.cs` puedes comentar el registro de `ApiClinicaDataService`
y usar `InMemoryClinicaDataService` en su lugar — no necesita la API ni SQL
Server, pero tampoco persiste datos.

## Conceptos de POO aplicados

| Concepto | Dónde |
|---|---|
| Clase abstracta + método abstracto | `Persona.ObtenerRol()` (VetApp.Shared) |
| Herencia | `Dueno` y `Veterinario` heredan de `Persona` |
| Constructores sobrecargados | `Persona`, `Mascota`, `Cita` |
| Sobrecarga de métodos | `Mascota.CalcularEdad()` / `CalcularEdad(DateTime)` |
| Encapsulamiento | Propiedades con getters/setters; la presentación solo accede vía `IClinicaDataService` |

## Mapeo de la base de datos (VetApp.Api)

- `Persona` (abstracta) se mapea con **TPH** (Table-per-Hierarchy): una tabla
  `Personas` con columna discriminadora `TipoPersona`.
- `Mascota.DuenoId`, `Cita.MascotaId` y `Cita.VeterinarioId` son llaves foráneas.
- `Cita.Estado` (enum) se guarda como texto legible en SQL Server.

## Próximos pasos

- Autenticación entre `VetApp` y `VetApp.Api` (hoy la API es abierta en desarrollo).
- Documento de requerimientos y diagrama de clases: ver carpeta `docs/` del repositorio.
