# Prueba Técnica Postobón — Plataforma de Gestión Deportiva

Sistema web para gestión de equipos, partidos, goles y tabla de posiciones de un torneo de fútbol.

---

## Backend — `Prueba.Plataforma.Back`

Construido con **.NET 8 Web API** siguiendo una arquitectura en capas:

| Capa | Responsabilidad |
|------|----------------|
| **Datos** | Modelos de entidad y contexto EF Core (SQL Server) |
| **Domain** | ViewModels / DTOs de entrada y salida |
| **Service** | Lógica de negocio e interfaces |
| **WebApi** | Controladores REST y configuración de la aplicación |

### Tecnologías
- .NET 8 / ASP.NET Core Web API
- Entity Framework Core 8 (migraciones code-first)
- SQL Server
- AutoMapper
- JWT Bearer Authentication
- xUnit + EF InMemory (tests unitarios)

### Funcionalidades principales
- CRUD de Equipos, Partidos y Goles
- Registro de resultados con cambio de estado automático (`programado → jugado`)
- Cálculo de tabla de posiciones: Victoria 3pts, Empate 1pt, Derrota 0pts — desempate por DG → GF
- Usuario administrador creado por migración (`admin / Admin2024*`)

### Ejecutar
```bash
cd Prueba.Plataforma.Back
dotnet ef database update --project Prueba.Plataforma.Back.Datos --startup-project Prueba.Plataforma.Back.WebApi
dotnet run --project Prueba.Plataforma.Back.WebApi
```

---

## Frontend — `Prueba.Plataforma.FrontEnd`

Construido con **Angular 20** usando componentes standalone y carga lazy por ruta.

### Tecnologías
- Angular 20 (standalone components)
- Angular Router con lazy loading y AuthGuard
- Reactive Forms
- HttpClient con interceptor JWT
- SCSS

### Pantallas

| Ruta | Pantalla |
|------|----------|
| `/equipo` | Gestión de equipos (CRUD) |
| `/partido` | Gestión de partidos con filtros por equipo, fecha y estado |
| `/resultado` | Ingreso de resultados y registro de goles por equipo |
| `/tabla-posiciones` | Clasificación en tiempo real |
| `/usuario` | Gestión de usuarios |

### Ejecutar
```bash
cd Prueba.Plataforma.FrontEnd
npm install
ng serve
```

La aplicación queda disponible en `http://localhost:4200`.

---

## Base de datos

El script de creación manual se encuentra en `ScriptBaseDeDatos/script.sql`.

---

## Credenciales por defecto

| Usuario | Contraseña |
|---------|-----------|
| `admin` | `Admin2024*` |
