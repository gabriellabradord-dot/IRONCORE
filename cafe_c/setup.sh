#!/usr/bin/env bash
# setup.sh - Prepara CafeCore en macOS/Linux
set -euo pipefail
cd "$(dirname "$0")"

echo ""
echo "============================================="
echo "  CAFÉCORE / CAFECORE - SETUP AUTOMATICO"
echo "============================================="
echo ""

echo "[1/4] Restaurando dependencias..."
dotnet restore

echo "[2/4] Verificando herramienta dotnet-ef..."
export PATH="$PATH:$HOME/.dotnet/tools"
if ! dotnet ef --version >/dev/null 2>&1; then
  echo "Instalando dotnet-ef..."
  dotnet tool install --global dotnet-ef || dotnet tool update --global dotnet-ef
  export PATH="$PATH:$HOME/.dotnet/tools"
fi

echo "[3/4] Aplicando migraciones y creando/actualizando SQLite..."
dotnet ef database update

echo "[4/4] Compilando proyecto..."
dotnet build

echo ""
echo "============================================="
echo "  SETUP COMPLETADO - PAGINA LISTA PARA USARSE"
echo "============================================="
echo ""
echo "Ejecuta la app con: dotnet run"
echo "URL: http://localhost:5188"
echo "Usuario: admin  |  Contraseña: 12345"
echo ""
