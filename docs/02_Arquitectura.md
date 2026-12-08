# Arquitectura

```mermaid
flowchart LR
  V[Views XAML] --> VM[ViewModels MVVM]
  VM --> S[SyncService]
  S <--> L[(SQLite por cuenta y origen)]
  S <-->|HTTPS JWT JSON| A[ASP.NET Core REST API]
  A <--> P[(PostgreSQL Neon)]
  VM --> R[Core: Rules y contratos]
  S --> R
  A --> R
```

Views: LoginPage, HomePage, IncidentPage. El code-behind solamente conecta BindingContext, ciclo de vida y navegación. ViewModels: ObservableProperty y RelayCommand de CommunityToolkit.Mvvm; búsquedas y permisos visibles, commands y mensajes. SyncService: autenticación, persistencia, GPS, red y ciclo push/pull; ningún ViewModel llama a HTTP directamente. App.Store es una instancia de SyncService compartida, no una tabla. La concentración de autenticación, caché y sincronización en una clase simplifica esta entrega individual; en producción se separaría en interfaces, repositorios y servicios pequeños con DI.

Core es una biblioteca net10.0, sin dependencia de móvil ni servidor. Rules.Apply valida una operación y muta el Snapshot entregado. Las mismas reglas de dominio sirven para validar localmente y en servidor. Los permisos de servidor se aplican nuevamente sobre un snapshot filtrado por identidad del token, obtenida de PostgreSQL. No se confía en rol/propietario enviado por cliente. EF Core carga y escribe las tablas, ejecuta migración SQL inicial y maneja transacción serializable más concurrencia por Version.

## Decisiones de ingeniería
- SQL inicial empaquetado como migración EF con identificador y historial, no EnsureCreated. No hay snapshot generado por EF; la revisión del esquema y migraciones posteriores es manual en esta versión.
- Persistencia local: una fila SQLite por cuenta, documento JSON con Snapshot (catálogos/recorridos/incidencias) + Outbox ordenado + conflicto, guardados atómicamente. Es una decisión deliberada para mantener la cola y los datos en una sola escritura. No es un esquema SQLite normalizado; para volúmenes grandes convendrían tablas e índices por entidad. Contrasta con el ejemplo del profesor, que utiliza una tabla local por entidad.
- Operación local-first y estrategia de conflicto por versión optimista. No se usa last-write-wins por relojes de dispositivo; se conserva el cambio local rechazado y se requiere intervención explícita. UTC se conserva para trazabilidad y orden temporal; se convierte a hora local solo al mostrar.
- API Minimal APIs en lugar de controllers por reducir infraestructura; los endpoints siguen REST. OpenAPI JSON en `/openapi/v1.json`, sin Swagger UI.
- API expone las cinco tablas del dominio mediante DTOs filtrados, no la tabla interna de recibos ni el hash.
