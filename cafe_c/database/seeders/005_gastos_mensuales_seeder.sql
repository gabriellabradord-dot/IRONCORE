-- Seeder 005: Gastos mensuales operativos en COP
PRAGMA foreign_keys = ON;

INSERT OR IGNORE INTO GastosMensuales (Id, Anio, Mes, Concepto, CategoriaGasto, Proveedor, MontoCop, Pagado, FechaGasto, Observaciones) VALUES
(1, 2026, 12, 'Compra de microlotes de café en grano tostado',      'MateriaPrima',      'Cooperativa Caficultores del Huila', 2450000, 1, '2026-12-01', 'Reposición de 42 kg de grano origen'),
(2, 2026, 12, 'Leche entera, deslactosada y bebidas vegetales',     'MateriaPrima',      'Lácteos de la Sabana',               890000,  1, '2026-12-01', 'Lote refrigerado semanal'),
(3, 2026, 12, 'Vasos térmicos biodegradables, tapas y bolsas kraft','Empaques',          'EcoPack Colombia',                   540000,  1, '2026-12-02', '2.000 unidades impresas con sello'),
(4, 2026, 12, 'Base operativa y rodamiento de flota 10 deliveries', 'LogisticaDelivery', 'Flota Interna CaféCore',             1350000, 1, '2026-12-02', 'Auxilio de combustible para repartidores'),
(5, 2026, 12, 'Energía comercial, acueducto y fibra óptica',        'Servicios',         'Empresas Públicas / FibraNet',       680000,  0, '2026-12-03', 'Factura pendiente de corte el día 10'),
(6, 2026, 12, 'Campaña redes sociales tienda virtual',              'Marketing',         'Agencia Digital Andina',             420000,  1, '2026-12-03', 'Promoción cafés fríos y combos');
