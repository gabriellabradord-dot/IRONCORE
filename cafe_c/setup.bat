@echo off
setlocal enabledelayedexpansion
cd /d "%~dp0"

echo.
echo =============================================
echo   CAFÉCORE - SETUP LOCAL CON DOCKER COMPOSE
echo =============================================
echo.

if not exist .env (
  echo [1/3] Creando archivo .env desde .env.example...
  copy /Y .env.example .env >nul
  if errorlevel 1 goto :error
) else (
  echo [1/3] Archivo .env ya existe.
)

echo [2/4] Compilando publicacion local (.NET 10)...
dotnet publish CafeC.csproj -c Release -o publish /p:UseAppHost=false
if errorlevel 1 goto :error

echo [3/4] Construyendo y levantando contenedores (cafeteria_sql + cafeteria_web)...
docker compose up -d --build
if errorlevel 1 goto :error

echo [4/4] Verificando estado de los servicios...
docker compose ps
if errorlevel 1 goto :error

set "HOST_IP_ACTUAL=127.0.0.1"
set "WEB_PORT_ACTUAL=5188"
for /f "tokens=1,2 delims==" %%A in (.env) do (
  if "%%A"=="HOST_IP" set "HOST_IP_ACTUAL=%%B"
  if "%%A"=="WEB_PORT" set "WEB_PORT_ACTUAL=%%B"
)

echo.
echo =============================================
echo   CAFÉCORE LISTO PARA USARSE
echo =============================================
echo.
echo Tienda publica: http://%HOST_IP_ACTUAL%:%WEB_PORT_ACTUAL%/Tienda
echo Acceso Admin:   http://%HOST_IP_ACTUAL%:%WEB_PORT_ACTUAL%/Account/Login
echo Usuario: admin  ^|  Contrasena: 12345
echo.
goto :eof

:error
echo.
echo [ERROR] El setup fallo. Revisa los mensajes anteriores.
exit /b 1
