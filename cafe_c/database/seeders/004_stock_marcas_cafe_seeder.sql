-- Seeder 004: Stock de marcas de café en minúsculas y sin caracteres especiales
PRAGMA foreign_keys = ON;

INSERT OR IGNORE INTO StockMarcasCafe (Id, Marca, Origen, TipoTostion, StockKilos, BolsasDisponibles, CostoKiloCop, Disponible, UltimaReposicion) VALUES
(1,  'juan valdez',         'huila',        'media',        45.5, 90, 58000, 1, strftime('%Y-%m-%d %H:%M:%S', 'now', '-3 days', 'localtime')),
(2,  'cafe quindio',        'quindio',      'media oscura', 32.0, 64, 54000, 1, strftime('%Y-%m-%d %H:%M:%S', 'now', '-5 days', 'localtime')),
(3,  'amor perfecto',       'narino',       'clara',        24.0, 48, 72000, 1, strftime('%Y-%m-%d %H:%M:%S', 'now', '-2 days', 'localtime')),
(4,  'san alberto',         'quindio',      'media',        18.5, 37, 86000, 1, strftime('%Y-%m-%d %H:%M:%S', 'now', '-6 days', 'localtime')),
(5,  'devocion',            'cundinamarca', 'media',        22.0, 44, 78000, 1, strftime('%Y-%m-%d %H:%M:%S', 'now', '-1 day',  'localtime')),
(6,  'oma seleccion',       'antioquia',    'oscura',       38.0, 76, 46000, 1, strftime('%Y-%m-%d %H:%M:%S', 'now', '-4 days', 'localtime')),
(7,  'mesa de los santos',  'santander',    'media',        29.0, 58, 64000, 1, strftime('%Y-%m-%d %H:%M:%S', 'now', '-7 days', 'localtime')),
(8,  'matiz escarlata',     'caldas',       'oscura',       30.0, 60, 49000, 1, strftime('%Y-%m-%d %H:%M:%S', 'now', '-8 days', 'localtime')),
(9,  'colcafe origen',      'tolima',       'media',        40.0, 80, 42000, 1, strftime('%Y-%m-%d %H:%M:%S', 'now', '-9 days', 'localtime')),
(10, 'la bastilla reserva', 'risaralda',    'clara',        15.0, 30, 69000, 1, strftime('%Y-%m-%d %H:%M:%S', 'now', '-2 days', 'localtime'));
