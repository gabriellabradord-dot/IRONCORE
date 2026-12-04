-- Seeder 007: Órdenes iniciales con NumeroLlegada (exclusivo Admin), subtotales de 3 secciones, impuesto y EstadoPago
PRAGMA foreign_keys = ON;

INSERT OR IGNORE INTO Pedidos (
    Id, NumeroLlegada, Codigo, UsuarioId, RepartidorId, NombreCliente, TelefonoContacto,
    ModalidadEntrega, MesaODireccion, MetodoPago, EstadoPago, PagoConfirmado,
    PeticionEspecial, Estado,
    SubtotalPanaderiaCop, SubtotalBebidasCop, SubtotalCafeGranoCop, ImpuestoCop, TotalCop,
    ComprobanteGeneradoRuta, ComprobanteAnexadoRuta,
    FechaCreacion, FechaConfirmacion, FechaEnvio
) VALUES
(1, 1, 'CF-20261203-1001', 2, NULL, 'Camila Andrea Gómez', '3004567890',
    'Domicilio', 'Cra 15 # 85-20 Apto 402', 'Tarjeta', 'pago', 1,
    'alergico a las nueces y almendras usar jarra limpia', 'Pendiente',
    9600, 11500, 0, 1688, 22788, NULL, NULL,
    strftime('%Y-%m-%d %H:%M:%S', 'now', '-25 minutes', 'localtime'), NULL, NULL),

(2, 2, 'CF-20261203-1002', 3, NULL, 'Mateo Restrepo', '3159876543',
    'Domicilio', 'Calle 72 # 10-34 Oficina 305', 'Efectivo', 'pago-contra-entrega', 0,
    'leche de soya y sin azucar por intolerancia', 'Pendiente',
    0, 14000, 34000, 3840, 51840, NULL, NULL,
    strftime('%Y-%m-%d %H:%M:%S', 'now', '-15 minutes', 'localtime'), NULL, NULL),

(3, 3, 'CF-20261203-1003', NULL, NULL, 'Sofía Valderrama', '3201122334',
    'Domicilio', 'Av Poblado # 12-48 Torre B Apto 801', 'Efectivo', 'pago-contra-entrega', 0,
    'entregar en recepcion cuidado con bebidas calientes', 'Confirmada',
    8900, 6500, 0, 1232, 16632, NULL, NULL,
    strftime('%Y-%m-%d %H:%M:%S', 'now', '-40 minutes', 'localtime'),
    strftime('%Y-%m-%d %H:%M:%S', 'now', '-10 minutes', 'localtime'), NULL);

INSERT OR IGNORE INTO DetallesPedido (
    Id, PedidoId, ProductoId, Seccion, NombreProducto, Configuracion, ComentarioItem, PrecioUnitarioCop, Cantidad
) VALUES
(1, 1, 10, 'bebidas',    'cappuccino cremoso artesanal', 'Tamano: Mediano (12 oz) | Leche: descremada | Vainilla', 'bien espumoso',          11500, 1),
(2, 1, 1,  'panaderia',  'pandebono valluno especial',   'Sabor: queso costeno tradicional | Temperatura: Caliente', NULL,                    4800,  2),
(3, 2, 17, 'cafe-grano', 'bolsa huila reserva especial', 'Bolsa: 250 g | Molienda: grano entero',                   NULL,                    34000, 1),
(4, 2, 14, 'bebidas',    'cold brew naranja y panela',   'Tamano: Mediano (12 oz) | Sin leche | Sin azucar',        'poco hielo por favor',  14000, 1),
(5, 3, 9,  'bebidas',    'espresso doble origen huila',  'Tamano: Pequeno (8 oz) | Sin leche | Azucar morena',      NULL,                    6500,  1),
(6, 3, 2,  'panaderia',  'croissant frances artesanal',  'Sabor: mantequilla clasica | Temperatura: Caliente',      'bien doradito',         8900,  1);
