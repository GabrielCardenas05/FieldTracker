# Plan de pruebas y registro

**Estado inicial: todas pendientes de ejecución.** Los archivos se generaron sin SDK .NET en el entorno de creación. No hay capturas ni resultados inventados.

| ID | Prueba | Resultado esperado | Resultado real |
|---|---|---|---|
| P01 | dotnet test FieldTracker.Tests | 10 pruebas pasan | Pendiente |
| P02 | dotnet build API | Compila sin errores | Pendiente |
| P03 | Render health | 200 y status ok | Pendiente |
| P04 | Test-API.ps1 | 401 sin token; 404 ajeno; supervisor de área sí accede; CRUD, 409, idempotencia | Pendiente |
| P05 | APK instalado e inicia | Splash, login, navegación | Pendiente |
| P06 | Login incorrecto/correcto | Mensaje error y saludo/rol | Pendiente |
| P07 | GPS + recorrido | Inicio y fin con UTC y GPS; sin doble recorrido | Pendiente |
| P08 | Crear/editar/eliminar | CRUD visible y persistente | Pendiente |
| P09 | Estado/roles | Botones deshabilitados, Reportada→En atención→Resuelta; reapertura con notas | Pendiente |
| P10 | Búsqueda/lista vacía | Filtra, EmptyView | Pendiente |
| P11 | Modo avión | Guarda cambios localmente, contador > 0 | Pendiente |
| P12 | Cierre forzado offline | Reabre sesión y pendientes conservados | Pendiente |
| P13 | Recuperar red | Cola llega a 0, cambios en servidor sin duplicar | Pendiente |
| P14 | Conflicto | 409; conserva operación; descarte confirmado permite pull | Pendiente |
| P15 | Token vencido/fallo API | Pendientes persistentes, reintento, volver a autenticar | Pendiente |
| P16 | Cambio de cuenta | Datos no mezclados; pendientes vuelven al regresar | Pendiente |

## Demostración de la actividad 11 (prioritaria)
1. Login inspector1 online. Espera catálogos y `0 pendientes`. Inicia recorrido con GPS.
2. Activa modo avión y comprueba que Wi-Fi también está desactivado. En la app crea dos incidencias, edita una, crea y elimina otra. Captura contador.
3. Cierra completamente la app (forzar detención si es necesario), vuelve a abrir aún offline. Verifica los registros y el contador.
4. Restablece internet y abre Inicio. Espera que termine la sincronización automática (si Render estaba suspendido, usa Reintentar). Contador en cero, datos visibles.
5. En otro dispositivo, login supervisor1. Verifica las incidencias del área. El supervisor2 no debe verlas. Comprueba el contenido vía API o Neon SQL Editor: `SELECT "Title","Status","Version","IsDeleted" FROM "Incidents" ORDER BY "UpdatedAt" DESC;` (solo datos ficticios). Captura evidencia sin tokens.
6. Si GPS funciona sin señal, prueba adicional iniciando y finalizando recorrido offline; la cola preserva orden start/create/finish.

## Conflicto reproducible con dos dispositivos
A: inspector1 online crea una incidencia Reportada y confirma sincronización. B: supervisor1 actualiza su lista y ve el registro. A corta red y modifica descripción. B cambia a En atención y sincroniza; A recupera red. API devuelve 409 por versión obsoleta, A muestra conflicto y conserva cola. A puede revisar/copiar su cambio antes de confirmar descartar pendientes, y entonces ver el estado del servidor. No mezclar esta prueba con cambios offline importantes.

## Registro de evidencias
Anota fecha, versión SDK, versión app, URL API pública, dispositivo, resultado y error exacto de cada prueba. Capturas sugeridas: inicio Inspector, Supervisor, incidencia, contador offline, contador después de reconexión, 401/404/409, tabla Neon y consola tests. Las capturas reales se adjuntan al ZIP final, no se generan de forma ficticia.
