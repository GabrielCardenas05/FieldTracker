# Contrato de la API

Base URL HTTPS del servicio Render. JSON camelCase. Todas las rutas `/api/*` requieren `Authorization: Bearer <token>` excepto login. `/health` y `/openapi/v1.json` son públicos; no devuelven datos privados. Un 200 es éxito en las mutaciones de esta versión (devuelve recibo, incluso para borrado); no se usan 201/204 para no perder el acuse de sincronización.

| Método y ruta | Respuesta / autorización |
|---|---|
| GET /health | {status:"ok"} o 503 |
| POST /api/auth/login | {email,password} → {token,user}; 401 incorrecto |
| GET /api/users/me | Profile propio |
| GET /api/users | Inspector propio, Supervisor usuarios de área; sin hash |
| GET /api/areas | Área asignada |
| GET /api/categories | Catálogo |
| GET /api/inspections | Recorridos propios/área |
| GET /api/inspections/{id} | Recorrido permitido o 404 |
| POST /api/inspections | Change start |
| PATCH /api/inspections/{id}/finish | Change finish |
| GET /api/incidents | Incidencias no eliminadas propias/área |
| GET /api/incidents/{id} | Incidencia permitida o 404 |
| POST /api/incidents | Change create |
| PUT /api/incidents/{id} | Change edit |
| DELETE /api/incidents/{id} | Change delete (JSON body con operación/version) |
| PATCH /api/incidents/{id}/status | Change status |
| POST /api/sync/push | Una Change → {operationId,version} |
| GET /api/sync/pull | Snapshot con areas, categories, inspections, incidents (incluye eliminadas autorizadas) |

La aplicación usa push/pull para que la ruta online y offline sea la misma. Los endpoints individuales delegan al mismo Mutate y fuerzan kind e id de URL cuando corresponde. Reintentar con exactamente el mismo OperationId y payload devuelve el recibo previo. Reusar OperationId para otro payload se rechaza.

## Ejemplo de inicio
```json
{
  "operationId":"b7173ee2-8660-4d6e-9e95-01bcaffba999",
  "kind":"start",
  "id":"bf9f4b17-c3bb-48bb-baad-ab0c6d683999",
  "baseVersion":0,
  "at":"2026-12-08T00:00:00Z",
  "location":{"latitude":25.0,"longitude":-100.0,"accuracy":10.0}
}
```
Datos ilustrativos; en app se generan GUID nuevos y se obtiene GPS real. Crear: inspectionId, categoryId, title, description, priority, location opcional. Editar: id/version y campos editables. Cambiar estado: status y notes; resolver y reabrir requieren notas. Finalizar: location. Borrar: id/version. Para crear, BaseVersion=0; para cambios, versión observada.

## Errores
400 datos incorrectos, 401 token ausente/vencido o cuenta inválida, 403 rol/permiso prohibido dentro del ámbito, 404 registro ajeno/inexistente, 409 conflicto/estado incompatible, 500 fallo no previsto. El servidor nunca entrega PasswordHash. Las credenciales de conexión y firma JWT se guardan en variables Render y, en local, variables de entorno. Para demo, los usuarios ficticios tienen contraseña documentada; no usar con información real.
