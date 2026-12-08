# Guía de defensa — estudiar y practicar sobre el código real

## Discurso de 90 segundos (adaptar a resultados comprobados)
FieldTracker resuelve la dispersión de reportes durante recorridos industriales cuando no siempre hay internet. El inspector inicia un recorrido con GPS y registra incidencias. El supervisor del área las atiende y resuelve. La interfaz es MAUI XAML con MVVM. Los datos y cambios pendientes se guardan en SQLite, la API ASP.NET Core valida autenticación y permisos y utiliza PostgreSQL en Neon. El servidor se despliega en Render. El plus es la sincronización local-first: escribo primero en SQLite y luego sincronizo, usando GUID por operación y versiones para detectar conflictos y evitar duplicados. [Mostrar pruebas reales y explicar limitaciones.]

## Ubicación del código y preguntas
| Pregunta | Respuesta / archivo a abrir |
|---|---|
| ¿Dónde están las reglas? | Core/Domain.cs, Rules.Apply, CanEdit, CanDelete, CanTransition. Cambiar regla requiere revisar UI y pruebas; servidor la valida también. |
| ¿Qué es MVVM? | Views/*.xaml muestra bindings; ViewModels/*.cs expone propiedades observables y RelayCommand; SyncService encapsula red/local. |
| ¿Dónde está el CRUD? | IncidentViewModel: Save/Delete/Open; Core: create/edit/delete; API Program.cs: rutas y Mutate; Data.cs: EF. |
| ¿Qué hace JWT? | Firma y valida identidad/expiración. Login verifica BCrypt, emite JWT. API extrae sub y consulta rol/área actuales en BD. Token en SecureStorage. |
| ¿Por qué 401 y 404? | Sin token/expirado 401. SnapshotFor filtra registros propios/área, así un registro ajeno se trata como inexistente. 403 si acción prohibida sobre registro permitido. |
| ¿Qué es una migración? | Inicial crea esquema reproducible, EF registra migración aplicada; seed separado e idempotente. |
| ¿Dónde están secretos? | Render env ConnectionStrings__Default y Jwt__Key; nunca Git. |
| ¿Por qué GUID? | Crear identificadores localmente sin esperar servidor; OperationId distinto asegura idempotencia. |
| ¿Dónde está SQLite? | SyncService.Save, CacheRow y LocalState. Guardado atómico de snapshot y cola en una fila por cuenta. |
| ¿Qué pasa si se pierde respuesta después de guardar en servidor? | Se reenvía el mismo OperationId; Receipt devuelve versión sin duplicar. |
| ¿Qué pasa si ambos editan offline? | BaseVersion vs Version servidor; 409, conserva operación y requiere resolución explícita. No confía en relojes. |
| ¿Qué dispara sync? | Guardado, aparición/reanudación, ConnectivityChanged, botón. |
| ¿Qué ocurre si se cierra app? | SQLite persiste y se reabre sesión; no hay ejecución con app terminada. |
| ¿Cuál es el costo del diseño? | Snapshot completo, cola bloqueada por conflicto, descarte global explícito, SQLite JSON sin normalizar y sin cifrado extra. |
| ¿Qué IA usaste? | Responder con declaración real y demostrar lo que entiendes. |

## Ejercicios de modificación en vivo
1. Cambia texto del saludo en `HomeViewModel.Refresh`, compila y muestra.
2. Añade una prioridad en Rules.Priorities y actualiza prueba de validación. Explica cómo Picker toma la lista y API rechaza inválidas.
3. Cambia longitud de título en Rules.ValidateFields y XAML MaxLength; agrega test. Explica por qué no basta con XAML.
4. Modifica criterio de búsqueda (por ejemplo incluir prioridad) en HomeViewModel.Refresh.
5. Localiza y explica `CanTransition`, crea un test que intente saltar estado, ejecuta dotnet test.
6. Explica paso a paso el bucle de SyncSafe y su orden de escrituras. No cambies la estrategia en producción durante la defensa sin probar.

No memorices únicamente estas respuestas. Abre el código, localiza las líneas y practica los cambios en una copia. Lleva una lista honesta de pruebas completadas y limitaciones.

Para facilitar la lectura, abre los archivos `.cs` en Visual Studio y usa Formatear documento (Ctrl+K, Ctrl+D). No confundas formatear con cambiar la lógica; guarda y comprueba que el proyecto sigue compilando.
