-- Migración 001: Tabla Categorias (agrupadas en las 3 secciones principales: panaderia, bebidas, cafe-grano)
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Categorias (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre      TEXT    NOT NULL,
    Slug        TEXT    NOT NULL,
    Seccion     TEXT    NOT NULL DEFAULT 'bebidas' CHECK (Seccion IN ('panaderia', 'bebidas', 'cafe-grano')),
    Descripcion TEXT    NULL,
    Icono       TEXT    NOT NULL DEFAULT 'fa-solid fa-mug-hot',
    Activa      INTEGER NOT NULL DEFAULT 1 CHECK (Activa IN (0, 1))
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Categorias_Nombre_Unico ON Categorias (Nombre);
CREATE UNIQUE INDEX IF NOT EXISTS IX_Categorias_Slug_Unico   ON Categorias (Slug);
CREATE INDEX IF NOT EXISTS IX_Categorias_Seccion             ON Categorias (Seccion);
