# Instalación y despliegue — Windows 11

## 1. Entorno
Se eligió SDK .NET 10, Android únicamente. El reporte del equipo muestra SDK 10.0.400 y ninguna carga registrada. En PowerShell administrador:

```powershell
dotnet --list-sdks
dotnet workload install maui-android
dotnet workload list
```

Verifica que aparezca maui-android. Si prefieres Visual Studio, usa una versión compatible con SDK .NET 10; Visual Studio 2022 puede no abrir/compilar este target. CLI no depende de la versión del IDE.

En raíz del proyecto:
```powershell
dotnet test .\FieldTracker.Tests\FieldTracker.Tests.csproj
dotnet build .\FieldTracker.API\FieldTracker.API.csproj
```
Si faltan SDK Android/JDK o licencias, utiliza las herramientas que instaló Visual Studio o instala los componentes desde el target de MAUI. Ejemplo desde PowerShell administrador (ajusta rutas si ya tienes instalaciones):
```powershell
dotnet build .\FieldTracker.Mobile\FieldTracker.Mobile.csproj -t:InstallAndroidDependencies -f net10.0-android -p:AndroidSdkDirectory="C:\Android\Sdk" -p:JavaSdkDirectory="C:\Android\Jdk" -p:AcceptAndroidSDKLicenses=True
```
Si usaste rutas personalizadas, agrega los mismos dos parámetros `-p:AndroidSdkDirectory=... -p:JavaSdkDirectory=...` a la compilación Android. Referencia oficial: https://learn.microsoft.com/dotnet/maui/get-started/installation?view=net-maui-10.0 . Instala solo dependencias faltantes. No hace falta iOS.

## 2. GitHub
Si creaste el repo vacío (sin README), en la raíz:
```powershell
git init -b main
git add .
git status
git commit -m "FieldTracker: proyecto inicial"
git remote add origin https://github.com/GabrielCardenas05/FieldTracker.git
git push -u origin main
```
Si el repo remoto ya tiene commits, clónalo primero, copia los archivos del ZIP dentro de esa carpeta (sin sobrescribir .git), luego add/commit/push. No uses force push. El repositorio no contiene contraseñas de Neon, JWT ni APK; `.gitignore` excluye salidas de build. El seed contiene una contraseña DEMO conocida y hashes BCrypt, no una credencial personal.

## 3. Neon
En tu proyecto Neon existente, selecciona la base y rol correctos en Connect. Usa preferentemente endpoint directo (no pooled) para migraciones. Copia los datos en la cadena Npgsql:
`Host=<host>;Port=5432;Database=<database>;Username=<role>;Password=<password>;SSL Mode=Require;`
Si Neon entrega URL `postgresql://...`, no la pegues tal cual: selecciona .NET si aparece o usa el formato anterior con los valores correctos. Respeta caracteres especiales del password (si tiene punto y coma, usa comillas en el valor). No envíes la cadena por chat ni la pegues en código. No hace falta crear tablas: la API migra al arrancar.

## 4. Render
Dashboard → New → Web Service → conecta GitHub y selecciona FieldTracker. Branch main, runtime Docker, plan gratuito si disponible, Dockerfile raíz. Configura:

| Variable | Valor |
|---|---|
| ConnectionStrings__Default | cadena Npgsql de Neon |
| Jwt__Key | clave aleatoria de al menos 32 bytes; generar en Render o local |
| SeedDemo | true (solo entorno ficticio de evaluación) |

Para generar una clave en PowerShell 5.1:
```powershell
$b=New-Object byte[] 48
$r=[System.Security.Cryptography.RandomNumberGenerator]::Create()
$r.GetBytes($b); [Convert]::ToBase64String($b); $r.Dispose()
```
Pega el resultado solo en Render. Docker escucha 10000; health check `/health`. Inicia deploy y examina Logs. La API ejecuta migración y seed idempotente al arrancar. Si ya existen tablas de otra app no reutilices esa base, crea una exclusiva. Si la migración falla revisa permisos/credenciales y errores concretos; no elimines la base sin confirmar. Render puede suspender servicio gratuito en inactividad; primer request puede tardar y requerir reintento. No se afirma disponibilidad ni límites del plan sin revisar tu dashboard.

Abre `https://<tu-servicio>.onrender.com/health` y verifica `{"status":"ok"}`. Abre `/api/incidents` sin token: 401 esperado. `/openapi/v1.json` para contrato. Ejecuta `scripts/Test-API.ps1` con URL real, únicamente sobre base ficticia. No pegues tokens en capturas.

## 5. Compilación e instalación APK
Desde raíz:
```powershell
dotnet build .\FieldTracker.Mobile\FieldTracker.Mobile.csproj -f net10.0-android -c Debug
Get-ChildItem .\FieldTracker.Mobile\bin\Debug -Recurse -Filter *.apk | Select-Object FullName,Length
```
Usa el APK firmado de depuración (`*-Signed.apk` si existe). Con teléfono conectado/depuración USB autorizada, abre PowerShell en carpeta de platform-tools o agrega ADB al PATH:
```powershell
adb devices
adb install -r "RUTA-AL-APK-FIRMADO.apk"
```
Si ADB no aparece, localiza `adb.exe` en `<AndroidSdkDirectory>\platform-tools`. Android puede pedir autorización RSA/instalación USB. También puedes instalar el APK manualmente en el teléfono de prueba. En FieldTracker introduce la URL de Render, correo y contraseña de demo. Acepta permiso de ubicación al solicitarlo.

## 6. Antes de entregar
Completa `docs/07_Pruebas.md` con evidencia real y `docs/10_Limitaciones.md`. Incluye ZIP de código fuente y documentación, y APK si se genera y comprueba (fuera de Git o en una carpeta Entrega). Incluye URL de API, credenciales ficticias y las instrucciones, nunca secretos. Haz una copia del ZIP final antes de enviar. Evita incluir bin/obj, caches y llaves privadas.
