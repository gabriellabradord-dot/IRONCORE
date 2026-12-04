-- Seeder 001: Categorías organizadas en las 3 secciones principales
PRAGMA foreign_keys = ON;

INSERT OR IGNORE INTO Categorias (Id, Nombre, Slug, Seccion, Descripcion, Icono, Activa) VALUES
(1, 'Panes Artesanales',     'panes-artesanales',     'panaderia',  'Panes colombianos y hojaldres recién salidos del horno.',           'fa-solid fa-bread-slice',  1),
(2, 'Pasteles y Postres',    'pasteles-y-postres',    'panaderia',  'Tortas húmedas, cheesecakes y repostería fina de autor.',           'fa-solid fa-cake-candles', 1),
(3, 'Cafés Calientes',       'cafes-calientes',       'bebidas',    'Espressos, lattes, cappuccinos y métodos filtrados de origen.',     'fa-solid fa-mug-hot',      1),
(4, 'Bebidas Frías',         'bebidas-frias',         'bebidas',    'Cold brew, frappés y bebidas refrescantes a base de espresso.',     'fa-solid fa-glass-water',  1),
(5, 'Bolsas Café en Grano',  'bolsas-cafe-en-grano',  'cafe-grano', 'Microlotes colombianos tostados en grano para preparar en casa.',   'fa-solid fa-bag-shopping', 1);
