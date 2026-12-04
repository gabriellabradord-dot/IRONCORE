#!/usr/bin/env bash






set -euo pipefail

DB_DIR="$(cd "$(dirname "$0")" && pwd)"
DB_FILE="${DB_DIR}/cafeteria.sqlite"

if [[ "${1:-}" == "--fresh" ]]; then
    echo "Eliminando base de datos anterior (${DB_FILE})..."
    rm -f "${DB_FILE}" "${DB_FILE}-shm" "${DB_FILE}-wal"
fi

echo "Aplicando migraciones en ${DB_FILE}..."
for sql in "${DB_DIR}"/migrations/*.sql; do
    echo "  -> $(basename "${sql}")"
    sqlite3 "${DB_FILE}" < "${sql}"
done

echo "Ejecutando seeders..."
for sql in "${DB_DIR}"/seeders/*.sql; do
    echo "  -> $(basename "${sql}")"
    sqlite3 "${DB_FILE}" < "${sql}"
done

echo "Listo. Archivo disponible para DBeaver Community en: ${DB_FILE}"
