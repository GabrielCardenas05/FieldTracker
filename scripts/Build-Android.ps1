$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
dotnet workload list
dotnet build .\FieldTracker.Mobile\FieldTracker.Mobile.csproj -f net10.0-android -c Debug
if ($LASTEXITCODE -ne 0) { throw 'Fallo de compilación Android. Revisa el primer error.' }
Get-ChildItem .\FieldTracker.Mobile\bin\Debug -Recurse -Filter '*.apk' | Select-Object FullName,Length
