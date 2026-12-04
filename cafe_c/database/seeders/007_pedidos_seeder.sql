-- Seeder 007: Órdenes de cliente confirmadas y enlazadas a Pedidos + Notificaciones de seguimiento
PRAGMA foreign_keys = ON;

-- 1. OrdenesCliente confirmadas (que originaron los pedidos) + 1 orden aún EnArmado (sin pasar todavía a Pedidos)
INSERT OR IGNORE INTO OrdenesCliente (
    Id, ClaveSesion, UsuarioId, EstadoOrden,
    SubtotalPanaderiaCop, SubtotalBebidasCop, SubtotalCafeGranoCop, ImpuestoCop, TotalCop,
    FechaActualizacion, FechaConfirmacion
) VALUES
(1, 'seed-sesion-camila-01', 2, 'Confirmada', 9600, 11500, 0,     1688, 22788, strftime('%Y-%m-%d %H:%M:%S', 'now', '-30 minutes', 'localtime'), strftime('%Y-%m-%d %H:%M:%S', 'now', '-25 minutes', 'localtime')),
(2, 'seed-sesion-mateo-01',  3, 'Confirmada', 0,    14000, 34000, 3840, 51840, strftime('%Y-%m-%d %H:%M:%S', 'now', '-20 minutes', 'localtime'), strftime('%Y-%m-%d %H:%M:%S', 'now', '-15 minutes', 'localtime')),
(3, 'seed-sesion-sofia-01',  NULL, 'Confirmada', 8900, 6500, 0,   1232, 16632, strftime('%Y-%m-%d %H:%M:%S', 'now', '-45 minutes', 'localtime'), strftime('%Y-%m-%d %H:%M:%S', 'now', '-40 minutes', 'localtime')),
(4, 'seed-borrador-activo',  2, 'EnArmado',   4800, 0,     0,     384,  5184,  strftime('%Y-%m-%d %H:%M:%S', 'now', '-2 minutes',  'localtime'), NULL);

INSERT OR IGNORE INTO DetallesOrdenCliente (
    Id, OrdenClienteId, ProductoId, Seccion, NombreProducto, Configuracion, ComentarioItem, PrecioUnitarioCop, Cantidad
) VALUES
(1, 1, 10, 'bebidas',    'cappuccino cremoso artesanal', 'tamano: mediano · 12 oz | leche: leche descremada | azucar: no | vainilla: si', 'bien espumoso', 11500, 1),
(2, 1, 1,  'panaderia',  'pandebono valluno especial',   'temperatura: caliente | sabor: queso costeno tradicional', NULL, 4800, 2),
(3, 2, 17, 'cafe-grano', 'bolsa huila reserva especial', 'bolsa: bolsa 500 g | molienda: grano entero', NULL, 34000, 1),
(4, 2, 14, 'bebidas',    'cold brew naranja y panela',   'tamano: mediano · 12 oz | leche: sin leche | azucar: no', 'poco hielo por favor', 14000, 1),
(5, 3, 9,  'bebidas',    'espresso doble origen huila',  'tamano: pequeno · 8 oz | leche: sin leche | azucar: si', NULL, 6500, 1),
(6, 3, 2,  'panaderia',  'croissant frances artesanal',  'temperatura: caliente | sabor: mantequilla clasica', 'bien doradito', 8900, 1),
(7, 4, 1,  'panaderia',  'pandebono valluno especial',   'temperatura: caliente | sabor: queso costeno tradicional', NULL, 4800, 1);

-- 2. Pedidos conectados mediante OrdenClienteId únicamente para las órdenes ya confirmadas por el cliente
INSERT OR IGNORE INTO Pedidos (
    Id, OrdenClienteId, NumeroLlegada, Codigo, UsuarioId, RepartidorId, NombreCliente, TelefonoContacto,
    ModalidadEntrega, MesaODireccion, MetodoPago, EstadoPago, PagoConfirmado,
    PeticionEspecial, Estado,
    SubtotalPanaderiaCop, SubtotalBebidasCop, SubtotalCafeGranoCop, ImpuestoCop, TotalCop,
    ComprobanteGeneradoRuta, ComprobanteAnexadoRuta,
    FechaCreacion, FechaAceptacion, FechaConfirmacion, FechaEnvio
) VALUES
(1, 1, 1, 'CF-20261204-1001', 2, NULL, 'Camila Andrea Gómez', '3004567890',
    'Domicilio', 'Cra 15 # 85-20 Apto 402', 'Tarjeta', 'pago', 1,
    'alergico a las nueces y almendras usar jarra limpia', 'Pendiente',
    9600, 11500, 0, 1688, 22788, NULL, NULL,
    strftime('%Y-%m-%d %H:%M:%S', 'now', '-25 minutes', 'localtime'), NULL, NULL, NULL),

(2, 2, 2, 'CF-20261204-1002', 3, NULL, 'Mateo Restrepo', '3159876543',
    'Domicilio', 'Calle 72 # 10-34 Oficina 305', 'Efectivo', 'pago-contra-entrega', 0,
    'leche de soya y sin azucar por intolerancia', 'Aceptada',
    0, 14000, 34000, 3840, 51840, NULL, NULL,
    strftime('%Y-%m-%d %H:%M:%S', 'now', '-15 minutes', 'localtime'),
    strftime('%Y-%m-%d %H:%M:%S', 'now', '-8 minutes', 'localtime'), NULL, NULL),

(3, 3, 3, 'CF-20261204-1003', NULL, NULL, 'Sofía Valderrama', '3201122334',
    'Domicilio', 'Av Poblado # 12-48 Torre B Apto 801', 'Efectivo', 'pago-contra-entrega', 0,
    'entregar en recepcion cuidado con bebidas calientes', 'Confirmada',
    8900, 6500, 0, 1232, 16632, NULL, NULL,
    strftime('%Y-%m-%d %H:%M:%S', 'now', '-40 minutes', 'localtime'),
    strftime('%Y-%m-%d %H:%M:%S', 'now', '-30 minutes', 'localtime'),
    strftime('%Y-%m-%d %H:%M:%S', 'now', '-10 minutes', 'localtime'), NULL);

INSERT OR IGNORE INTO DetallesPedido (
    Id, PedidoId, ProductoId, Seccion, NombreProducto, Configuracion, ComentarioItem, PrecioUnitarioCop, Cantidad
) VALUES
(1, 1, 10, 'bebidas',    'cappuccino cremoso artesanal', 'tamano: mediano · 12 oz | leche: leche descremada | azucar: no | vainilla: si', 'bien espumoso',          11500, 1),
(2, 1, 1,  'panaderia',  'pandebono valluno especial',   'temperatura: caliente | sabor: queso costeno tradicional',                     NULL,                    4800,  2),
(3, 2, 17, 'cafe-grano', 'bolsa huila reserva especial', 'bolsa: bolsa 500 g | molienda: grano entero',                                  NULL,                    34000, 1),
(4, 2, 14, 'bebidas',    'cold brew naranja y panela',   'tamano: mediano · 12 oz | leche: sin leche | azucar: no',                      'poco hielo por favor',  14000, 1),
(5, 3, 9,  'bebidas',    'espresso doble origen huila',  'tamano: pequeno · 8 oz | leche: sin leche | azucar: si',                       NULL,                    6500,  1),
(6, 3, 2,  'panaderia',  'croissant frances artesanal',  'temperatura: caliente | sabor: mantequilla clasica',                           'bien doradito',         8900,  1);

INSERT OR IGNORE INTO NotificacionesPedido (
    Id, PedidoId, UsuarioId, CodigoPedido, Etapa, Titulo, Mensaje, Leida, FechaCreacion
) VALUES
(1, 2, 3, 'CF-20261204-1002', 'Aceptada',   'Orden aceptada por la cafetería', 'El administrador aceptó tu orden y ya está entrando en preparación.', 0, strftime('%Y-%m-%d %H:%M:%S', 'now', '-8 minutes', 'localtime')),
(2, 3, NULL, 'CF-20261204-1003', 'Aceptada',   'Orden aceptada por la cafetería', 'El administrador aceptó tu orden y ya está entrando en preparación.', 1, strftime('%Y-%m-%d %H:%M:%S', 'now', '-30 minutes', 'localtime')),
(3, 3, NULL, 'CF-20261204-1003', 'Confirmada', 'Orden confirmada para despacho',  'Tu orden fue confirmada y pronto se le asignará repartidor.',          0, strftime('%Y-%m-%d %H:%M:%S', 'now', '-10 minutes', 'localtime'));
