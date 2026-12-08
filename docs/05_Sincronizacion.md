# Actividad 11 — Local-first y sincronización

Fuente curricular: `Ejercicio11_Compacto_M3_DAM.docx` del material de clase. Su patrón central es que la app trabaja localmente mientras la nube espera. Pide UTC, servicio único de sincronización, subir pendientes y bajar remoto, contador visible y prueba modo avión/reapertura. Su ejemplo usa último en modificar gana; se adapta con versionado para evitar descartar silenciosamente los cambios del usuario.

## Secuencia
1. Primer login online, token + perfil persistidos en SecureStorage; pull de catálogos y datos autorizados.
2. ViewModel genera Change con OperationId y EntityId GUID, UTC y BaseVersion. SyncService clona Snapshot, ejecuta Rules.Apply y escribe datos actualizados + cola juntos en SQLite. Si falla la escritura no se cambia el estado visible.
3. El comando de guardado retorna y la interfaz puede mostrar cambios sin esperar a internet. Se solicita sincronización. Si no hay red, se conservan pendientes.
4. Con red, SyncService serializa la cola mediante SemaphoreSlim y envía cada cambio en orden. API abre transacción serializable, verifica recibo, lee los datos autorizados, aplica reglas, escribe entidad y recibo en una transacción, incrementa Version.
5. El cliente quita cada pendiente solo después de recibir acuse con OperationId y versión esperados. Si el servidor confirma y se pierde la respuesta, el mismo identificador permite reintentar sin duplicar.
6. Una vez vacía la cola, GET pull sustituye snapshot local por el remoto autorizado. Borrados lógicos desaparecen de la lista. Se persiste la descarga.

## Disparadores
- Después de guardar cambio local.
- Al aparecer HomePage y al reanudarse la ventana.
- `ConnectivityChanged` cuando vuelve conectividad. También botón sincronizar/reintentar.

El sistema no programa sincronización con app terminada por Android; al reabrir la sesión se conserva la cola y se sincroniza. En modo avión, GPS puede depender de permisos y de que el dispositivo logre un fix GNSS; para probar creación offline sin esperar GPS, inicia recorrido antes de cortar la señal (y prueba adicional con recorrido offline cuando haya fix).

## Conflicto
Ejemplo: versión 1 local, supervisor atiende en servidor y queda versión 2. Inspector envía edición con BaseVersion 1. API responde 409; el cliente conserva Snapshot y operación original, muestra conflicto y pausa la cola para no aplicar cambios dependientes incorrectamente. Puede reintentar si se trató de un fallo transitorio. Si el conflicto es permanente, el usuario decide descartar TODOS los pendientes y descargar snapshot remoto (confirmación explícita). No se intenta rebase ni fusión de campos. Se puede copiar la información antes de descartar. Los cambios previamente confirmados se conservan en servidor. Una versión obsoleta no gana simplemente por reloj adelantado.

401 no borra datos: iniciar sesión online nuevamente con la misma cuenta y URL permite reanudar. Cerrar sesión explícitamente conserva la BD por cuenta pero borra token/perfil seguro. Si se cambia de cuenta/origen se usa otro archivo local.

## Limitaciones deliberadas
Se serializan red y escrituras locales mediante un semáforo; si una llamada de red tarda, un segundo guardado puede esperar hasta su timeout. No hay sincronización incremental; pull obtiene snapshot completo. No hay exportación de cola ni selección individual para descartar. No hay cifrado de base local adicional ni revocación inmediata de sesión offline. La actividad se considera lograda solo al ejecutar pruebas de modo avión, cierre y conflicto.
