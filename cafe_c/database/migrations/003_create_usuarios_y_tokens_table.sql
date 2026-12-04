-- Migración 003: Tablas Usuarios y TokensAcceso (validación de peticiones por token admin/cliente)
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Usuarios (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    NombreCompleto TEXT    NOT NULL,
    Usuario        TEXT    NOT NULL,
    Email          TEXT    NULL,
    Contrasena     TEXT    NOT NULL,
    Rol            TEXT    NOT NULL DEFAULT 'Cliente' CHECK (Rol IN ('Administrador', 'Cliente')),
    Activo         INTEGER NOT NULL DEFAULT 1 CHECK (Activo IN (0, 1)),
    FechaRegistro  TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime'))
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Usuarios_Usuario_Unico ON Usuarios (Usuario);
CREATE UNIQUE INDEX IF NOT EXISTS IX_Usuarios_Email_Unico   ON Usuarios (Email) WHERE Email IS NOT NULL;

CREATE TABLE IF NOT EXISTS TokensAcceso (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
    Token           TEXT    NOT NULL,
    UsuarioId       INTEGER NOT NULL,
    Rol             TEXT    NOT NULL CHECK (Rol IN ('Administrador', 'Cliente')),
    Descripcion     TEXT    NULL,
    Activo          INTEGER NOT NULL DEFAULT 1 CHECK (Activo IN (0, 1)),
    FechaCreacion   TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
    FechaExpiracion TEXT    NULL,
    CONSTRAINT FK_TokensAcceso_Usuarios
        FOREIGN KEY (UsuarioId) REFERENCES Usuarios (Id)
        ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_TokensAcceso_Token_Unico ON TokensAcceso (Token);
CREATE INDEX IF NOT EXISTS IX_TokensAcceso_UsuarioId          ON TokensAcceso (UsuarioId);
