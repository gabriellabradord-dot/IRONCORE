-- Migración 008: Tabla DetallesPedido (items en minúsculas sin especiales, sección, personalización y comentario <= 120 chars)
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS DetallesPedido (
    Id                INTEGER PRIMARY KEY AUTOINCREMENT,
    PedidoId          INTEGER NOT NULL,
    ProductoId        INTEGER NULL,
    Seccion           TEXT    NOT NULL DEFAULT 'bebidas' CHECK (Seccion IN ('panaderia', 'bebidas', 'cafe-grano')),
    NombreProducto    TEXT    NOT NULL CHECK (length(trim(NombreProducto)) >= 2 AND NombreProducto NOT GLOB '*[^a-z0-9 ]*'),
    Configuracion     TEXT    NULL,
    ComentarioItem    TEXT    NULL CHECK (ComentarioItem IS NULL OR length(ComentarioItem) <= 120),
    PrecioUnitarioCop NUMERIC NOT NULL CHECK (PrecioUnitarioCop >= 0),
    Cantidad          INTEGER NOT NULL CHECK (Cantidad > 0),
    CONSTRAINT FK_DetallesPedido_Pedidos
        FOREIGN KEY (PedidoId) REFERENCES Pedidos (Id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT FK_DetallesPedido_Productos
        FOREIGN KEY (ProductoId) REFERENCES Productos (Id)
        ON DELETE SET NULL ON UPDATE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_DetallesPedido_PedidoId   ON DetallesPedido (PedidoId);
CREATE INDEX IF NOT EXISTS IX_DetallesPedido_ProductoId ON DetallesPedido (ProductoId);
