-- Migración 003: Tablas Usuarios (hash PBKDF2) y TokensAcceso (estructura diferenciada Admin vs Cliente)
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Usuarios (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    NombreCompleto TEXT    NOT NULL,
    Usuario        TEXT    NOT NULL,
    Email          TEXT    NOT NULL,
    Contrasena     TEXT    NOT NULL,
    Rol            TEXT    NOT NULL DEFAULT 'Cliente' CHECK (Rol IN ('Administrador', 'Cliente')),
    Activo         INTEGER NOT NULL DEFAULT 1 CHECK (Activo IN (0, 1)),
    FechaRegistro  TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime'))
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Usuarios_Usuario_Unico ON Usuarios (Usuario);
CREATE UNIQUE INDEX IF NOT EXISTS IX_Usuarios_Email_Unico   ON Usuarios (Email);

CREATE TABLE IF NOT EXISTS TokensAcceso (
    Id                INTEGER PRIMARY KEY AUTOINCREMENT,
    Token             TEXT    NOT NULL,
    UsuarioId         INTEGER NOT NULL,
    Rol               TEXT    NOT NULL CHECK (Rol IN ('Administrador', 'Cliente')),
    TipoCredencial    TEXT    NOT NULL CHECK (
        (Rol = 'Administrador' AND TipoCredencial = 'ADMIN_PRIVILEGIADO') OR
        (Rol = 'Cliente' AND TipoCredencial = 'CLIENTE_TIENDA')
    ),
    PermisosAsignados TEXT    NOT NULL,
    ClaveFirma        TEXT    NULL CHECK (
        (Rol = 'Administrador' AND ClaveFirma IS NOT NULL) OR
        (Rol = 'Cliente' AND ClaveFirma IS NULL)
    ),
    Descripcion       TEXT    NULL,
    Activo            INTEGER NOT NULL DEFAULT 1 CHECK (Activo IN (0, 1)),
    FechaCreacion     TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
    FechaExpiracion   TEXT    NULL,
    CONSTRAINT FK_TokensAcceso_Usuarios
        FOREIGN KEY (UsuarioId) REFERENCES Usuarios (Id)
        ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_TokensAcceso_Token_Unico ON TokensAcceso (Token);
CREATE INDEX IF NOT EXISTS IX_TokensAcceso_UsuarioId          ON TokensAcceso (UsuarioId);
