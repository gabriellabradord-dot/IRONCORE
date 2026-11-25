# setup.ps1 - Prepara CafeCore en Windows/PowerShell
$ErrorActionPreference = "Stop"
Set-Location -Path $PSScriptRoot

Write-Host ""
Write-Host "=============================================" -ForegroundColor DarkYellow
Write-Host "  CAFÉCORE / CAFECORE - SETUP AUTOMATICO" -ForegroundColor Red
Write-Host "=============================================" -ForegroundColor DarkYellow
Write-Host ""

# 1) Restaurar dependencias
Write-Host "[1/4] Restaurando dependencias..." -ForegroundColor Cyan
dotnet restore
if ($LASTEXITCODE -ne 0) { throw "Falló dotnet restore." }

# 2) Asegurar dotnet-ef
Write-Host "[2/4] Verificando herramienta dotnet-ef..." -ForegroundColor Cyan
dotnet tool restore 2>$null
$ef = dotnet ef --version 2>$null
if ($LASTEXITCODE -ne 0) {
    Write-Host "Instalando dotnet-ef..." -ForegroundColor Yellow
    dotnet tool install --global dotnet-ef
    if ($LASTEXITCODE -ne 0) { throw "No se pudo instalar dotnet-ef. Instálalo manualmente: dotnet tool install --global dotnet-ef" }
    $env:PATH += ";$env:USERPROFILE\.dotnet\tools"
}

# 3) Migraciones / Base de datos (no borra DB existente)
Write-Host "[3/4] Aplicando migraciones y creando/actualizando SQLite..." -ForegroundColor Cyan
dotnet ef database update
if ($LASTEXITCODE -ne 0) { throw "Falló dotnet ef database update." }

# 4) Compilar
Write-Host "[4/4] Compilando proyecto..." -ForegroundColor Cyan
dotnet build
if ($LASTEXITCODE -ne 0) { throw "Falló dotnet build." }

Write-Host ""
Write-Host "=============================================" -ForegroundColor Green
Write-Host "  SETUP COMPLETADO - PAGINA LISTA PARA USARSE" -ForegroundColor Green
Write-Host "=============================================" -ForegroundColor Green
Write-Host ""
Write-Host "Ejecuta la app con: dotnet run" -ForegroundColor White
Write-Host "URL: http://localhost:5188" -ForegroundColor White
Write-Host "Usuario: admin  |  Contraseña: 12345" -ForegroundColor Yellow
Write-Host ""
