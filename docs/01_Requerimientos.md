# Requerimientos y alcance

## Caso de negocio
Industrias Atlas es una instalación industrial ficticia. En recorridos de inspección se detectan anomalías (sensores, obstáculos, iluminación, infraestructura). Si se anotan en papel o se envían por chat, el seguimiento y el estado pueden dispersarse. La conexión intermitente impide registrar inmediatamente en una herramienta exclusivamente online. FieldTracker concentra captura, seguimiento, responsabilidad y ubicación. La aplicación está pensada como prototipo académico, no como sistema certificado de seguridad industrial ni sustituto de procedimientos de emergencia. No se presenta el caso ficticio como evidencia empírica: para verificar la problemática, se recomienda documentar una observación real anonimizada o una fuente que el alumno pueda defender.

## Actores
Inspector: inicia/finaliza recorrido, registra incidencias, consulta sus propios registros y edita/elimina propios reportados. Supervisor: consulta su área, atiende, resuelve, reabre con justificación, elimina únicamente reportadas de su área. No hay rol de administrador ni registro abierto de cuentas.

## Reglas de negocio (Core/Domain.cs)
- RN01: solo un recorrido activo por inspector; índice único parcial en PostgreSQL.
- RN02: una incidencia nueva necesita un recorrido activo del inspector.
- RN03: título (1–120), descripción (1–2000), categoría activa y prioridad válida.
- RN04: inicia Reportada; RN05–06: Supervisor de área atiende y resuelve de forma secuencial, nunca salta estado. RN07: reapertura Resuelta→En atención con justificación; resolución con notas.
- RN08: edición propia y eliminación propia solo si Reportada; supervisor elimina solo Reportada dentro del área.
- RN09: borrado lógico, para sincronizar tombstones.
- RN10: recorrido terminado no recibe reportes nuevos. RN11: puede terminar con incidencias abiertas.
- RN12: GUID, UTC y Version; RN13: cambios primero en SQLite.
- RN14: acceso a registros por propietario/área, confirmado en API; UI no sustituye autorización.
- RN15: GPS requerido para iniciar/finalizar; opcional en reporte. Si falla se informa, sin fabricar ubicación. Las coordenadas de datos precargados son nulas por ser sintéticos.

## Requisitos no funcionales
Android, interfaz español, código/API inglés, HTTPS, JWT 12 horas, BCrypt, secretos fuera de Git, datos locales separados por usuario y URL. Aplicación offline después de un primer login y una descarga de catálogos exitosa. Sin fotos, mapas, notificaciones, administración, recuperación de contraseña, sincronización en segundo plano del sistema operativo ni plataforma iOS.

## Rúbrica
| Criterio | Puntos ordinarios | Evidencia prevista |
|---|---:|---|
| Documentación/arquitectura | 8 | docs 01–10; contrato; secretos; limitaciones |
| Realismo | 8 | caso y demostración; alumno debe justificar evidencia de problema real |
| Defensa + IA | 15 | docs 08–09; comprender y modificar código |
| JWT/roles/401/404 | 5 | Program.cs, pruebas API |
| API/PostgreSQL | 5 | Dockerfile, migración, seed.sql, despliegue por comprobar |
| UI/MVVM/SQLite | 3 | tres páginas XAML, ViewModels, cache durable |
| CRUD | 2 | incidentes crear/leer/editar/eliminar |
| Reglas | 2 | Rules.Apply y Can*, botones IsEnabled |
| Estados/error/red | 1 | indicador, EmptyView, mensajes y reintento |
| Búsqueda/identidad | 1 | búsqueda, filtro, icono, splash, saludo |
| Actividad 11 | +5 bonus ordinario | offline, cola, prueba modo avión, conflicto |

Los rubros anteriores describen objetivos y evidencia prevista, no puntos obtenidos. Extraordinario: ordinario + plus; se adopta la actividad 11 según indicación del estudiante, pendiente confirmar ponderación escrita.
