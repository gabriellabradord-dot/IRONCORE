-- Seeder 003: Usuarios iniciales y sus tokens de acceso (Admin y Clientes)
PRAGMA foreign_keys = ON;

INSERT OR IGNORE INTO Usuarios (Id, NombreCompleto, Usuario, Email, Contrasena, Rol, Activo, FechaRegistro) VALUES
(1, 'Administrador Cafetería', 'admin',   'admin@cafecore.co',   '12345', 'Administrador', 1, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
(2, 'Camila Andrea Gómez',     'camila',  'camila@ejemplo.co',   '12345', 'Cliente',       1, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
(3, 'Mateo Restrepo',          'mateo',   'mateo@ejemplo.co',    '12345', 'Cliente',       1, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime'));

INSERT OR IGNORE INTO TokensAcceso (Id, Token, UsuarioId, Rol, Descripcion, Activo, FechaCreacion, FechaExpiracion) VALUES
(1, 'tok_admin_cafecore_2026',   1, 'Administrador', 'Token maestro de administración de la cafetería virtual', 1, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime'), NULL),
(2, 'tok_cliente_camila_2026',   2, 'Cliente',       'Token de cliente Camila Gómez',                            1, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime'), NULL),
(3, 'tok_cliente_mateo_2026',    3, 'Cliente',       'Token de cliente Mateo Restrepo',                          1, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime'), NULL);
