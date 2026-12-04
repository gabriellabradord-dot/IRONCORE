-- Seeder 003: Cuentas con contraseñas hasheadas (PBKDF2-SHA256) y tokens diferenciados Admin vs Cliente
-- Admin: admindelcofe@gmail.com (contraseña hasheada de 3103042504@g)
-- Camila: correo falso camila.falso@correo-demo.test (sin usar 12345)
PRAGMA foreign_keys = ON;

INSERT OR IGNORE INTO Usuarios (Id, NombreCompleto, Usuario, Email, Contrasena, Rol, Activo, FechaRegistro) VALUES
(1, 'Administrador General', 'admindelcofe@gmail.com', 'admindelcofe@gmail.com',        'pbkdf2$sha256$100000$Q2FmZUNvcmVBZG1TYWx0MQ==$JOAV4kpObm3/fIHtDW3xUK+EuAd597s7xqNJneIFa6Y=', 'Administrador', 1, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
(2, 'Camila Andrea Gómez',   'camila',                 'camila.falso@correo-demo.test', 'pbkdf2$sha256$100000$Q2FmZUNvcmVDYW1TYWx0Mg==$QzBCNqfWk5irp++/RpNOvwHYfKOn9f1wY3V/Dsv1V70=', 'Cliente',       1, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
(3, 'Mateo Restrepo',        'mateo',                  'mateo.falso@correo-demo.test',  'pbkdf2$sha256$100000$Q2FmZUNvcmVNYXRTYWx0Mw==$Q/CzKvBJ56YjFK901eKgMpWIwHMWZ5AiRWRBgj+/BD0=', 'Cliente',       1, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime'));

INSERT OR IGNORE INTO TokensAcceso (
    Id, Token, UsuarioId, Rol, TipoCredencial, PermisosAsignados, ClaveFirma, Descripcion, Activo, FechaCreacion, FechaExpiracion
) VALUES
(1, 'adm_shield_cafecore_master_2026', 1, 'Administrador', 'ADMIN_PRIVILEGIADO',
    'PANEL_ADMIN|ORDENES_PENDIENTES|ACEPTAR_CONFIRMAR_ENVIAR|GASTOS_MENSUALES|STOCK_CAFE',
    'ADM-SEAL-CAFECORE-2026',
    'Credencial maestra exclusiva del administrador admindelcofe@gmail.com',
    1, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime'), NULL),

(2, 'cli_tienda_camila_demo_2026', 2, 'Cliente', 'CLIENTE_TIENDA',
    'ARMAR_ORDEN|PROCESO_PEDIDO|DESCARGAR_COMPROBANTE',
    NULL,
    'Token estándar de cliente Camila (correo falso)',
    1, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime'), NULL),

(3, 'cli_tienda_mateo_demo_2026', 3, 'Cliente', 'CLIENTE_TIENDA',
    'ARMAR_ORDEN|PROCESO_PEDIDO|DESCARGAR_COMPROBANTE',
    NULL,
    'Token estándar de cliente Mateo (correo falso)',
    1, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime'), NULL);
