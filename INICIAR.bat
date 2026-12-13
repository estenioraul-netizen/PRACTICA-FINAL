@echo off
setlocal
cd /d "%~dp0"
title Sistema de Control de Prestamos de Libros Escolares

echo ======================================================
echo   SISTEMA DE CONTROL DE PRESTAMOS - BIBLIOTECA
echo ======================================================
echo.

where dotnet >nul 2>&1
if errorlevel 1 (
  echo ERROR: No se encontro .NET SDK.
  echo Abre Visual Studio Installer y agrega el SDK de .NET 10
  echo desde la carga de trabajo Desarrollo de ASP.NET y web.
  pause
  exit /b 1
)

dotnet --list-sdks | findstr /b "10." >nul
if errorlevel 1 (
  echo ERROR: Este proyecto requiere .NET 10 SDK.
  echo Abre Visual Studio Installer, selecciona Modificar y agrega .NET 10 SDK.
  pause
  exit /b 1
)

where sqllocaldb >nul 2>&1
if errorlevel 1 (
  echo AVISO: No se detecto SQL Server LocalDB.
  echo Si la API no inicia, instala "SQL Server Express LocalDB" desde
  echo Visual Studio Installer ^> Modificar ^> Componentes individuales.
  echo.
)

echo [1/3] Iniciando API y preparando base de datos...
start "API - Biblioteca Escolar" cmd /k "cd /d ""%~dp0src\SistemaControlPrestamos.Api"" && dotnet run"

powershell -NoProfile -ExecutionPolicy Bypass -Command "$end=(Get-Date).AddSeconds(120); do { try { $r=Invoke-WebRequest -UseBasicParsing 'http://localhost:5260/' -TimeoutSec 2; if ($r.StatusCode -eq 200) { exit 0 } } catch {}; Start-Sleep -Seconds 1 } while ((Get-Date) -lt $end); exit 1"
if errorlevel 1 (
  echo ERROR: La API no respondio en http://localhost:5260
  echo Revisa la ventana "API - Biblioteca Escolar" para ver el error.
  pause
  exit /b 1
)

echo [2/3] Iniciando la interfaz Blazor...
start "Blazor - Biblioteca Escolar" cmd /k "cd /d ""%~dp0src\SistemaControlPrestamos.Client"" && dotnet run"

powershell -NoProfile -ExecutionPolicy Bypass -Command "$end=(Get-Date).AddSeconds(120); do { try { $r=Invoke-WebRequest -UseBasicParsing 'http://localhost:5280/' -TimeoutSec 2; if ($r.StatusCode -eq 200) { exit 0 } } catch {}; Start-Sleep -Seconds 1 } while ((Get-Date) -lt $end); exit 1"
if errorlevel 1 (
  echo ERROR: La interfaz no respondio en http://localhost:5280
  echo Revisa la ventana "Blazor - Biblioteca Escolar" para ver el error.
  pause
  exit /b 1
)

echo [3/3] Abriendo el sistema en el navegador...
start "" "http://localhost:5280"
echo.
echo El sistema esta funcionando. No cierres las ventanas de API ni Blazor.
echo Para detenerlo, cierra ambas ventanas negras.
echo.
pause
