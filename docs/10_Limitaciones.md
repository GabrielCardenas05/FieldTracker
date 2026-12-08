# Estado real, limitaciones y decisiones de esta versión

Fecha de versión: 7 de diciembre de 2026 (planeación). Estado: código fuente inicial, no compilado ni desplegado en el entorno de generación. Sin APK, URL de servicio, evidencias ni resultados reales. La instalación y ejecución en Windows son bloqueos pendientes. Las dependencias NuGet se han seleccionado para .NET 10; su restauración debe verificarse. La revisión estática no equivale a una compilación.

- No hay fotos, mapas, administración de cuentas, recuperación de contraseña, notificaciones ni web administrativa, de acuerdo con alcance.
- UI tres páginas, Home reúne lista/indicadores/recorridos; no todas las pantallas conceptuales se materializaron separadamente. Detalle de recorridos se muestra como historial simple.
- Se eligieron Minimal APIs, OpenAPI JSON (sin Swagger UI) y SQLite con documento JSON atómico (no tablas locales normalizadas). Las cinco tablas remotas sí están separadas. El CRUD de dominio evaluado se limita a incidencias; recorridos se inician/terminan, catálogos/usuarios de solo lectura.
- Migración EF escrita manualmente con SQL; no se incluye model snapshot generado ni diseñador, se desactiva comprobación de cambios pendientes de modelo para esta versión. Antes de crear nuevas migraciones, generar snapshot y validar DDL contra modelo. No afirmar que se generó con dotnet ef.
- Política de conflicto: control optimista en lugar de último en modificar gana del ejercicio; rechazo conserva cambio, requiere descarte explícito de todos los pendientes. Sin fusión automática ni rebase selectivo. Red y cambios locales serializados; puede haber espera si red lenta. Sync solo con app viva o al reabrir.
- Seguridad: cuentas y contraseña conocidas solo para demo; no hay rate limiting ni rotación/refresh automático de JWT, cifrado adicional SQLite ni política avanzada de revocación offline. El servidor valida permisos en cada solicitud. Evitar datos reales, cerrar servicio después de la evaluación o cambiar credenciales.
- GPS obligatorio para iniciar y terminar; incidencia opcional. Si falta GPS, no se inventa. Precisión de lecturas depende del dispositivo.
- No hay validación empírica del caso industrial ficticio. El alumno puede añadir observación anonimizada real o fuente verificable y explicar por qué es un problema.
- El manual compacto de Actividad 11 excluye deliberadamente partes del manual completo, no disponible en el material revisado. Se implementa el patrón general y se documenta la adaptación; no se garantiza cobertura de requisitos desconocidos del extraordinario.

## Completar antes de entregar
- Compilación y restauración: [pendiente]
- Pruebas unitarias: [pendiente]
- Despliegue y pruebas de API: [pendiente]
- APK y pruebas reales Android: [pendiente]
- Evidencias de modo avión y conflicto: [pendiente]
- Fallos no resueltos / cambios hechos personalmente: [pendiente]
- Hora de última verificación: [pendiente]
