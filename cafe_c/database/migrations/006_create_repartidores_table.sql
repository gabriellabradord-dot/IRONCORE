-- Migración 006: Tabla Repartidores (los 10 deliveries disponibles para entregas)
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Repartidores (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    Codigo     TEXT    NOT NULL,
    Nombre     TEXT    NOT NULL,
    Telefono   TEXT    NOT NULL,
    Vehiculo   TEXT    NOT NULL,
    Disponible INTEGER NOT NULL DEFAULT 1 CHECK (Disponible IN (0, 1))
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Repartidores_Codigo_Unico ON Repartidores (Codigo);
