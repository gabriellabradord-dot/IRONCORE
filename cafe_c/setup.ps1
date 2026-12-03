# setup.ps1 - Prepara CAFÉCORE (C# / ASP.NET Core + PostgreSQL 16 + Docker Compose)
$ErrorActionPreference = "Stop"
Set-Location -Path $PSScriptRoot

Write-Host ""
Write-Host "=============================================" -ForegroundColor DarkYellow
Write-Host "  CAFÉCORE - SETUP LOCAL CON DOCKER COMPOSE" -ForegroundColor Red
Write-Host "=============================================" -ForegroundColor DarkYellow
Write-Host ""

if (-not (Test-Path ".env")) {
    Write-Host "[1/3] Creando archivo .env desde .env.example..." -ForegroundColor Cyan
    Copy-Item ".env.example" ".env"
} else {
    Write-Host "[1/3] Archivo .env ya existe." -ForegroundColor Cyan
}

Write-Host "[2/4] Compilando publicación local (.NET 10)..." -ForegroundColor Cyan
dotnet publish CafeC.csproj -c Release -o publish /p:UseAppHost=false
if ($LASTEXITCODE -ne 0) { throw "Falló dotnet publish." }

Write-Host "[3/4] Construyendo y levantando contenedores (cafeteria_sql + cafeteria_web)..." -ForegroundColor Cyan
docker compose up -d --build
if ($LASTEXITCODE -ne 0) { throw "Falló docker compose up." }

Write-Host "[4/4] Verificando estado de los servicios..." -ForegroundColor Cyan
docker compose ps
if ($LASTEXITCODE -ne 0) { throw "Falló docker compose ps." }

$hostIp = "127.0.0.1"
$webPort = "5188"
Get-Content ".env" | ForEach-Object {
    if ($_ -match "^HOST_IP=(.+)$") { $hostIp = $Matches[1].Trim() }
    if ($_ -match "^WEB_PORT=(.+)$") { $webPort = $Matches[1].Trim() }
}

Write-Host ""
Write-Host "=============================================" -ForegroundColor Green
Write-Host "  CAFÉCORE LISTO PARA USARSE" -ForegroundColor Green
Write-Host "=============================================" -ForegroundColor Green
Write-Host ""
Write-Host "Tienda pública: http://$hostIp`:$webPort/Tienda" -ForegroundColor White
Write-Host "Acceso Admin:   http://$hostIp`:$webPort/Account/Login" -ForegroundColor White
Write-Host "Usuario: admin  |  Contraseña: 12345" -ForegroundColor Yellow
Write-Host ""
