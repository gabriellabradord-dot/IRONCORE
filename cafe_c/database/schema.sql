-- ============================================================================
-- CAFÉCORE · Esquema SQLite Consolidado (Cafetería Virtual - 3 Secciones)
-- Archivo SQLite listo para DBeaver Community: database/cafeteria.sqlite
-- ============================================================================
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

CREATE TABLE IF NOT EXISTS Repartidores (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    Codigo     TEXT    NOT NULL,
    Nombre     TEXT    NOT NULL,
    Telefono   TEXT    NOT NULL,
    Vehiculo   TEXT    NOT NULL,
    Disponible INTEGER NOT NULL DEFAULT 1 CHECK (Disponible IN (0, 1))
);
CREATE UNIQUE INDEX IF NOT EXISTS IX_Repartidores_Codigo_Unico ON Repartidores (Codigo);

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
