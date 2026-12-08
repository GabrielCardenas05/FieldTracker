# FieldTracker — Extraordinario de Desarrollo de Apps Móviles

**Versión 0.1 (código fuente inicial, no compilado en el entorno de generación).** Aplicación Android para registrar y dar seguimiento a incidencias industriales durante recorridos, incluso sin conexión. Caso ficticio: Industrias Atlas. No usa datos de ninguna empresa real.

## Inicio rápido (Windows 11 / .NET 10)

1. Abre PowerShell como administrador. Ejecuta `dotnet workload install maui-android` y confirma con `dotnet workload list`. Si la carga ya existe, no la reinstales. En caso de error de Android SDK/JDK, consulta `docs/06_Instalacion.md`.
2. Extrae este ZIP en una carpeta de trabajo (por ejemplo, `C:\Dev\FieldTracker`). Abre PowerShell en la carpeta que contiene `FieldTracker.slnx`.
3. Ejecuta `dotnet test .\FieldTracker.Tests\FieldTracker.Tests.csproj` y `dotnet build .\FieldTracker.API\FieldTracker.API.csproj`. Corrige cualquier error antes del despliegue.
4. Sube los archivos al repositorio privado FieldTracker. Sigue `docs/06_Instalacion.md` para desplegar el Dockerfile en Render con Neon. Configura `ConnectionStrings__Default`, `Jwt__Key`, `SeedDemo=true`. **Nunca publiques secretos reales.** Comprueba `/health`.
5. Compila Android: `dotnet build .\FieldTracker.Mobile\FieldTracker.Mobile.csproj -f net10.0-android -c Debug`. Instala el APK de depuración en tu teléfono o emulador. Consulta los pasos exactos en la guía de instalación.
6. Abre FieldTracker, pega la URL HTTPS del servicio Render (sin `/api`), inicia sesión con una cuenta de demostración y ejecuta las pruebas de modo avión de `docs/07_Pruebas.md`.
7. Ejecuta el script de API: `powershell -ExecutionPolicy Bypass -File .\scripts\Test-API.ps1 -BaseUrl 'https://TU-SERVICIO.onrender.com'`. El script modifica datos ficticios; ejecútalo exclusivamente sobre una BD de evaluación.

## Cuentas de demostración

Todas usan la contraseña de demostración **`FieldDemo2026!`** (no es un secreto real y se incluye expresamente para evaluación). Las cuentas no se crean si `SeedDemo` es falso y el seed no se ejecuta manualmente.

| Correo | Rol | Área |
|---|---|---|
| inspector1@fieldtracker.test | Inspector | Ensamble |
| inspector2@fieldtracker.test | Inspector | Ensamble |
| inspector3@fieldtracker.test | Inspector | Almacén |
| supervisor1@fieldtracker.test | Supervisor | Ensamble |
| supervisor2@fieldtracker.test | Supervisor | Almacén |

No utilizar estas credenciales con datos reales. Deshabilitar el servicio o cambiar las cuentas al terminar la evaluación; desactivar `SeedDemo` no elimina los usuarios ya creados.

## Componentes

- Core: DTOs, estados y reglas compartidas.
- API: ASP.NET Core, JWT, BCrypt, EF Core, PostgreSQL, migración inicial y recibos idempotentes.
- Mobile: MAUI XAML, CommunityToolkit.Mvvm, SQLite, GPS, SecureStorage y SyncService.
- Tests: 10 pruebas de reglas de negocio. `scripts/Test-API.ps1` comprueba la integración con el servicio real.
- `database/seed.sql`: datos sintéticos reproducibles e idempotentes.
- `docs`: especificaciones, guía de instalación, pruebas, declaración IA, defensa y limitaciones.

## Estado honesto

Código generado y revisión estática de estructura, XML y seed. No se ha ejecutado `dotnet build`, `dotnet test`, Docker, PostgreSQL ni Android en este entorno, porque no dispone de .NET ni de Android SDK. No se ha desplegado Render, ni se ha escrito en tu repositorio GitHub. Las pruebas y evidencias deben completarse en Windows antes de declarar que el proyecto funciona. La guía de instalación permite continuar sin asistencia externa. La arquitectura y los límites de esta versión se explican en `docs/10_Limitaciones.md`.
