# IdentityCore (FixDesk)

Aplicación ASP.NET Core MVC para gestión de tickets internos de soporte técnico, con autenticación/autorización usando **ASP.NET Core Identity** y persistencia en **PostgreSQL** con **Entity Framework Core**.

## ¿Qué hace este proyecto?

- Registro e inicio de sesión de usuarios.
- Asignación de claims al registrarse:
  - `cargo`: `Supervisor` o `Tecnico`
  - `nombre`: nombre del usuario
- Gestión de tickets:
  - Técnicos: ven solo sus tickets.
  - Supervisores: ven todos los tickets.
- Panel de supervisor protegido por policy (`SoloSupervisores`).

## Tecnologías usadas

- .NET 10 (ASP.NET Core MVC)
- ASP.NET Core Identity
- Entity Framework Core
- PostgreSQL (Npgsql)

## Requisitos previos

- .NET SDK 10 instalado
- PostgreSQL en ejecución
- Una base de datos creada (por ejemplo `fixdesk_db`)

## Configuración

1. Edita la cadena de conexión en `appsettings.json` (y/o `appsettings.Development.json`):

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5433;Database=fixdesk_db;Username=postgres;Password=postgres123"
}
```

2. Restaura dependencias:

```bash
dotnet restore
```

3. Aplica migraciones a la base de datos:

```bash
dotnet ef database update
```

## Cómo ejecutar el programa

```bash
dotnet run
```

Con el perfil de desarrollo, la app queda disponible en:

- `http://localhost:5188`
- `https://localhost:7296`

## Comandos de los paquetes NuGet instalados

```bash
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore --version 9.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 10.0.7
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 9.0.0
```

## Estructura principal

- `Controllers/AccountController.cs`: registro, login, logout y acceso denegado.
- `Controllers/TicketController.cs`: listado, creación y panel de supervisor.
- `Data/AppDbContext.cs`: contexto EF Core (Identity + `Tickets`).
- `Migrations/`: esquema inicial de Identity y tickets.
- `Views/`: vistas MVC de autenticación, tickets y panel.
