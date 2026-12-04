-- Migración 007: Tabla OrdenesCliente y DetallesOrdenCliente
-- Guarda la orden del cliente mientras la arma; solo al confirmarla se enlaza con Pedidos (pedidos pendientes).
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS OrdenesCliente (
    Id                   INTEGER PRIMARY KEY AUTOINCREMENT,
    ClaveSesion          TEXT    NOT NULL,
    UsuarioId            INTEGER NULL,
    EstadoOrden          TEXT    NOT NULL DEFAULT 'EnArmado' CHECK (EstadoOrden IN ('EnArmado', 'Confirmada')),
    SubtotalPanaderiaCop NUMERIC NOT NULL DEFAULT 0 CHECK (SubtotalPanaderiaCop >= 0),
    SubtotalBebidasCop   NUMERIC NOT NULL DEFAULT 0 CHECK (SubtotalBebidasCop >= 0),
    SubtotalCafeGranoCop NUMERIC NOT NULL DEFAULT 0 CHECK (SubtotalCafeGranoCop >= 0),
    ImpuestoCop          NUMERIC NOT NULL DEFAULT 0 CHECK (ImpuestoCop >= 0),
    TotalCop             NUMERIC NOT NULL DEFAULT 0 CHECK (TotalCop >= 0),
    FechaActualizacion   TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
    FechaConfirmacion    TEXT    NULL,
    CONSTRAINT FK_OrdenesCliente_Usuarios
        FOREIGN KEY (UsuarioId) REFERENCES Usuarios (Id)
        ON DELETE SET NULL ON UPDATE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_OrdenesCliente_Sesion  ON OrdenesCliente (ClaveSesion, EstadoOrden);
CREATE INDEX IF NOT EXISTS IX_OrdenesCliente_Usuario ON OrdenesCliente (UsuarioId, EstadoOrden);

CREATE TABLE IF NOT EXISTS DetallesOrdenCliente (
    Id                INTEGER PRIMARY KEY AUTOINCREMENT,
    OrdenClienteId    INTEGER NOT NULL,
    ProductoId        INTEGER NULL,
    Seccion           TEXT    NOT NULL DEFAULT 'bebidas' CHECK (Seccion IN ('panaderia', 'bebidas', 'cafe-grano')),
    NombreProducto    TEXT    NOT NULL CHECK (length(trim(NombreProducto)) >= 2 AND NombreProducto NOT GLOB '*[^a-z0-9 ]*'),
    Configuracion     TEXT    NULL,
    ComentarioItem    TEXT    NULL CHECK (ComentarioItem IS NULL OR length(ComentarioItem) <= 120),
    PrecioUnitarioCop NUMERIC NOT NULL CHECK (PrecioUnitarioCop >= 0),
    Cantidad          INTEGER NOT NULL CHECK (Cantidad > 0),
    CONSTRAINT FK_DetallesOrdenCliente_Orden
        FOREIGN KEY (OrdenClienteId) REFERENCES OrdenesCliente (Id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT FK_DetallesOrdenCliente_Producto
        FOREIGN KEY (ProductoId) REFERENCES Productos (Id)
        ON DELETE SET NULL ON UPDATE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_DetallesOrdenCliente_Orden ON DetallesOrdenCliente (OrdenClienteId);
