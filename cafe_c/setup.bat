@echo off
setlocal enabledelayedexpansion
cd /d "%~dp0"

echo.
echo =============================================
echo   CAFÉCORE / CAFECORE - SETUP AUTOMATICO
echo =============================================
echo.

echo [1/4] Restaurando dependencias...
dotnet restore
if errorlevel 1 goto :error

echo [2/4] Verificando herramienta dotnet-ef...
dotnet ef --version >nul 2>&1
if errorlevel 1 (
  echo Instalando dotnet-ef...
  dotnet tool install --global dotnet-ef
  if errorlevel 1 goto :error
  set "PATH=%PATH%;%USERPROFILE%\.dotnet\tools"
)

echo [3/4] Aplicando migraciones y creando/actualizando SQLite...
dotnet ef database update
if errorlevel 1 goto :error

echo [4/4] Compilando proyecto...
dotnet build
if errorlevel 1 goto :error

echo.
echo =============================================
echo   SETUP COMPLETADO - PAGINA LISTA PARA USARSE
echo =============================================
echo.
echo Ejecuta la app con: dotnet run
echo URL: http://localhost:5188
echo Usuario: admin  ^|  Contraseña: 12345
echo.
goto :eof

:error
echo.
echo [ERROR] El setup fallo. Revisa los mensajes anteriores.
exit /b 1
