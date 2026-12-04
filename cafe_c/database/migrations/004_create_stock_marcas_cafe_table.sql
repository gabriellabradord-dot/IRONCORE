-- Migración 004: Tabla StockMarcasCafe (stock de marcas de café en minúsculas y sin caracteres especiales)
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS StockMarcasCafe (
    Id                INTEGER PRIMARY KEY AUTOINCREMENT,
    Marca             TEXT    NOT NULL CHECK (length(trim(Marca)) >= 2 AND Marca NOT GLOB '*[^a-z0-9 ]*'),
    Origen            TEXT    NOT NULL CHECK (length(trim(Origen)) >= 2 AND Origen NOT GLOB '*[^a-z0-9 ]*'),
    TipoTostion       TEXT    NOT NULL DEFAULT 'media' CHECK (TipoTostion IN ('clara', 'media', 'media oscura', 'oscura')),
    StockKilos        NUMERIC NOT NULL DEFAULT 0 CHECK (StockKilos >= 0),
    BolsasDisponibles INTEGER NOT NULL DEFAULT 0 CHECK (BolsasDisponibles >= 0),
    CostoKiloCop      NUMERIC NOT NULL CHECK (CostoKiloCop >= 0),
    Disponible        INTEGER NOT NULL DEFAULT 1 CHECK (Disponible IN (0, 1)),
    UltimaReposicion  TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime'))
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_StockMarcasCafe_Marca_Unico ON StockMarcasCafe (Marca);
