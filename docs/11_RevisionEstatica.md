# Revisión estática inicial

- Se verificó que los 13 archivos XML (proyectos, solución SLNX, XAML, manifest e íconos SVG) pueden analizarse con un parser XML. Esto verifica XML bien formado, no la semántica XAML ni la compilación MAUI.
- Se verificaron los cinco hashes BCrypt del seed usando una implementación de crypt compatible con bcrypt. Todos corresponden a la contraseña ficticia documentada.
- Se comprobó la presencia de los cuatro proyectos, migración inicial, seed, Dockerfile, manifiesto Render y scripts de prueba.
- Se revisó manualmente la secuencia de sincronización y validación de permisos, sin ejecutar el código C#.
- El entorno de generación no dispone de `dotnet`, compilador C#, Docker, Android SDK ni resolución DNS para descargar SDK. No se ejecutaron restauraciones de NuGet, pruebas unitarias ni despliegue.
- Las pruebas pendientes y el procedimiento para ejecutarlas están en `07_Pruebas.md`. La versión de entrega solo debe declararse funcional después de comprobarla en el equipo real.
