# Modelo de datos

```mermaid
erDiagram
  Areas ||--o{ Users : asigna
  Areas ||--o{ Inspections : localiza
  Users ||--o{ Inspections : realiza
  Inspections ||--o{ Incidents : contiene
  Categories ||--o{ Incidents : clasifica
```

| Tabla | Campos |
|---|---|
| Areas | Id UUID PK, Name, Description, IsActive |
| Users | Id UUID PK, AreaId FK, FullName, Email UNIQUE, PasswordHash, Role Inspector/Supervisor, IsActive |
| Categories | Id UUID PK, Name, Description, IsActive |
| Inspections | Id UUID PK, UserId FK, AreaId FK, StartedAt/EndedAt nullable timestamptz, Start/End GPS JSONB, Version bigint, UpdatedAt timestamptz |
| Incidents | Id UUID PK, InspectionId FK, CategoryId FK, Title, Description, Priority, Status, Location GPS JSONB nullable, ResolutionNotes, CreatedAt/UpdatedAt timestamptz, Version bigint, IsDeleted |
| Receipts (infraestructura) | PK compuesta UserId + OperationId, Version y Payload original para idempotencia |

Position: Latitude [-90,90], Longitude [-180,180], Accuracy nullable en metros. Fecha UTC. Una sola inspección abierta por usuario (índice parcial `OneActiveInspection`). Estado de recorrido derivado de EndedAt: Activo o Finalizado. Version empieza en 1 y aumenta por cambio. Un tombstone IsDeleted=true no se muestra en consultas de incidencias y sí puede viajar en snapshot de sincronización para reconciliar.

SQLite: `CacheRow(Id integer PK, Json text)`. Un archivo `.db3` por SHA256(URL API + UserId), ubicado en sandbox de la app. JSON incluye Data (Snapshot), Pending (lista Change), Conflict (mensaje). El token y perfil se guardan en SecureStorage, no en el SQLite. Los datos locales no tienen cifrado adicional; dependen del sandbox/cifrado del dispositivo. Desinstalar/borrar datos elimina pendientes locales.

Fuente de verdad de DDL: `FieldTracker.API/Migrations/Initial.cs`. Seed: `database/seed.sql`. La base Neon no se comparte mediante credenciales en Git.
