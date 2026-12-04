-- Migración 010: Tabla NotificacionesPedido (avisos al cliente cuando el Admin acepta, confirma y envía su orden)
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS NotificacionesPedido (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    PedidoId      INTEGER NOT NULL,
    UsuarioId     INTEGER NULL,
    CodigoPedido  TEXT    NOT NULL,
    Etapa         TEXT    NOT NULL CHECK (Etapa IN ('Aceptada', 'Confirmada', 'Enviada')),
    Titulo        TEXT    NOT NULL,
    Mensaje       TEXT    NOT NULL,
    Leida         INTEGER NOT NULL DEFAULT 0 CHECK (Leida IN (0, 1)),
    FechaCreacion TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
    CONSTRAINT FK_NotificacionesPedido_Pedidos
        FOREIGN KEY (PedidoId) REFERENCES Pedidos (Id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT FK_NotificacionesPedido_Usuarios
        FOREIGN KEY (UsuarioId) REFERENCES Usuarios (Id)
        ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_NotificacionesPedido_Pedido  ON NotificacionesPedido (PedidoId, FechaCreacion DESC);
CREATE INDEX IF NOT EXISTS IX_NotificacionesPedido_Usuario ON NotificacionesPedido (UsuarioId, Leida, FechaCreacion DESC);
