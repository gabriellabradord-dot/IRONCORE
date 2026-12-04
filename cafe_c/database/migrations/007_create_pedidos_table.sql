-- Migración 007: Tabla Pedidos (incluye NumeroLlegada solo visible para Admin, subtotales de las 3 secciones, impuesto y EstadoPago)
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Pedidos (
    Id                      INTEGER PRIMARY KEY AUTOINCREMENT,
    NumeroLlegada           INTEGER NOT NULL,
    Codigo                  TEXT    NOT NULL,
    UsuarioId               INTEGER NULL,
    RepartidorId            INTEGER NULL,
    NombreCliente           TEXT    NOT NULL,
    TelefonoContacto        TEXT    NULL,
    ModalidadEntrega        TEXT    NOT NULL DEFAULT 'Domicilio' CHECK (ModalidadEntrega IN ('EnMesa', 'ParaLlevar', 'Domicilio')),
    MesaODireccion          TEXT    NOT NULL,
    MetodoPago              TEXT    NOT NULL CHECK (MetodoPago IN ('Efectivo', 'Tarjeta', 'NequiDaviplata')),
    EstadoPago              TEXT    NOT NULL DEFAULT 'pago-contra-entrega' CHECK (EstadoPago IN ('pago', 'pago-contra-entrega')),
    PagoConfirmado          INTEGER NOT NULL DEFAULT 0 CHECK (PagoConfirmado IN (0, 1)),
    PeticionEspecial        TEXT    NULL CHECK (PeticionEspecial IS NULL OR length(PeticionEspecial) <= 120),
    Estado                  TEXT    NOT NULL DEFAULT 'Pendiente' CHECK (Estado IN ('Pendiente', 'Confirmada', 'Enviado', 'Entregado', 'Cancelado')),
    SubtotalPanaderiaCop    NUMERIC NOT NULL DEFAULT 0 CHECK (SubtotalPanaderiaCop >= 0),
    SubtotalBebidasCop      NUMERIC NOT NULL DEFAULT 0 CHECK (SubtotalBebidasCop >= 0),
    SubtotalCafeGranoCop    NUMERIC NOT NULL DEFAULT 0 CHECK (SubtotalCafeGranoCop >= 0),
    ImpuestoCop             NUMERIC NOT NULL DEFAULT 0 CHECK (ImpuestoCop >= 0),
    TotalCop                NUMERIC NOT NULL CHECK (TotalCop >= 0),
    ComprobanteGeneradoRuta TEXT    NULL,
    ComprobanteAnexadoRuta  TEXT    NULL,
    FechaCreacion           TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
    FechaConfirmacion       TEXT    NULL,
    FechaEnvio              TEXT    NULL,
    CONSTRAINT FK_Pedidos_Usuarios
        FOREIGN KEY (UsuarioId) REFERENCES Usuarios (Id)
        ON DELETE SET NULL ON UPDATE CASCADE,
    CONSTRAINT FK_Pedidos_Repartidores
        FOREIGN KEY (RepartidorId) REFERENCES Repartidores (Id)
        ON DELETE SET NULL ON UPDATE CASCADE
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Pedidos_Codigo_Unico        ON Pedidos (Codigo);
CREATE UNIQUE INDEX IF NOT EXISTS IX_Pedidos_NumeroLlegada_Unico ON Pedidos (NumeroLlegada);
CREATE INDEX IF NOT EXISTS IX_Pedidos_UsuarioId                  ON Pedidos (UsuarioId);
CREATE INDEX IF NOT EXISTS IX_Pedidos_RepartidorId               ON Pedidos (RepartidorId);
CREATE INDEX IF NOT EXISTS IX_Pedidos_Estado_Llegada             ON Pedidos (Estado, NumeroLlegada ASC);
