-- Migración 002: Tabla Productos (items en minúsculas sin especiales, clasificados por Seccion y Subtipo)
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Productos (
    Id                 INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoriaId        INTEGER NOT NULL,
    Seccion            TEXT    NOT NULL DEFAULT 'bebidas' CHECK (Seccion IN ('panaderia', 'bebidas', 'cafe-grano')),
    Subtipo            TEXT    NOT NULL DEFAULT 'caliente' CHECK (Subtipo IN ('pan', 'pastel', 'postre', 'caliente', 'fria', 'grano')),
    Nombre             TEXT    NOT NULL CHECK (length(trim(Nombre)) >= 2 AND Nombre NOT GLOB '*[^a-z0-9 ]*'),
    Descripcion        TEXT    NOT NULL,
    SaboresDisponibles TEXT    NULL,
    PrecioCop          NUMERIC NOT NULL CHECK (PrecioCop >= 500),
    Stock              INTEGER NOT NULL DEFAULT 0 CHECK (Stock >= 0),
    Disponible         INTEGER NOT NULL DEFAULT 1 CHECK (Disponible IN (0, 1)),
    Destacado          INTEGER NOT NULL DEFAULT 0 CHECK (Destacado IN (0, 1)),
    EsComboEspecial    INTEGER NOT NULL DEFAULT 0 CHECK (EsComboEspecial IN (0, 1)),
    ImagenUrl          TEXT    NULL,
    FechaCreacion      TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
    CONSTRAINT FK_Productos_Categorias
        FOREIGN KEY (CategoriaId) REFERENCES Categorias (Id)
        ON DELETE RESTRICT ON UPDATE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_Productos_CategoriaId ON Productos (CategoriaId);
CREATE INDEX IF NOT EXISTS IX_Productos_Seccion     ON Productos (Seccion, Disponible);
