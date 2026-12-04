-- Migración 005: Tabla GastosMensuales (control de gastos operativos mensuales en COP)
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS GastosMensuales (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    Anio           INTEGER NOT NULL CHECK (Anio >= 2020 AND Anio <= 2100),
    Mes            INTEGER NOT NULL CHECK (Mes >= 1 AND Mes <= 12),
    Concepto       TEXT    NOT NULL,
    CategoriaGasto TEXT    NOT NULL CHECK (CategoriaGasto IN ('MateriaPrima', 'Empaques', 'LogisticaDelivery', 'Servicios', 'Nomina', 'Marketing', 'Otros')),
    Proveedor      TEXT    NULL,
    MontoCop       NUMERIC NOT NULL CHECK (MontoCop > 0),
    Pagado         INTEGER NOT NULL DEFAULT 1 CHECK (Pagado IN (0, 1)),
    FechaGasto     TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d', 'now', 'localtime')),
    Observaciones  TEXT    NULL
);

CREATE INDEX IF NOT EXISTS IX_GastosMensuales_Periodo ON GastosMensuales (Anio DESC, Mes DESC);
