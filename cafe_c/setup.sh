#!/usr/bin/env bash
# setup.sh - Prepara CAFÉCORE (C# / ASP.NET Core + PostgreSQL 16 + Docker Compose)
set -euo pipefail
cd "$(dirname "$0")"

echo ""
echo "============================================="
echo "  CAFÉCORE - SETUP LOCAL CON DOCKER COMPOSE"
echo "============================================="
echo ""

if [ ! -f .env ]; then
  echo "[1/3] Creando archivo .env desde .env.example..."
  cp .env.example .env
else
  echo "[1/3] Archivo .env ya existe."
fi

echo "[2/4] Compilando publicación local (.NET 10)..."
dotnet publish CafeC.csproj -c Release -o publish /p:UseAppHost=false

echo "[3/4] Construyendo y levantando contenedores (cafeteria_sql + cafeteria_web)..."
docker compose up -d --build

echo "[4/4] Verificando estado de los servicios..."
docker compose ps

HOST_IP_ACTUAL="$(grep -E '^HOST_IP=' .env | cut -d'=' -f2 || echo '127.0.0.1')"
WEB_PORT_ACTUAL="$(grep -E '^WEB_PORT=' .env | cut -d'=' -f2 || echo '5188')"

echo ""
echo "============================================="
echo "  CAFÉCORE LISTO PARA USARSE"
echo "============================================="
echo ""
echo "Tienda pública: http://${HOST_IP_ACTUAL}:${WEB_PORT_ACTUAL}/Tienda"
echo "Acceso Admin:   http://${HOST_IP_ACTUAL}:${WEB_PORT_ACTUAL}/Account/Login"
echo "Usuario: admin  |  Contraseña: 12345"
echo ""
