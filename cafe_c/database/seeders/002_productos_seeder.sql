-- Seeder 002: Catálogo completo de las 3 secciones (nombres en minúsculas y sin caracteres especiales)
PRAGMA foreign_keys = ON;

INSERT OR IGNORE INTO Productos (
    Id, CategoriaId, Seccion, Subtipo, Nombre, Descripcion, SaboresDisponibles,
    PrecioCop, Stock, Disponible, Destacado, EsComboEspecial, ImagenUrl, FechaCreacion
) VALUES
-- ========================= SECCIÓN 1: PANADERÍA (Panes, Pasteles y Postres) =========================
(1,  1, 'panaderia', 'pan',    'pandebono valluno especial',
    'Clásico pandebono dorado de almidón de yuca y queso costeño fundido en el centro.',
    'queso costeno tradicional|queso con bocadillo|doble queso campesino',
    4800,  80, 1, 1, 1, 'https://images.unsplash.com/photo-1509440159596-0249088772ff?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(2,  1, 'panaderia', 'pan',    'croissant frances artesanal',
    'Hojaldre laminado de 48 horas con mantequilla pura de campo y corteza crujiente.',
    'mantequilla clasica|almendras tostadas|chocolate belga|jamon y queso maduro',
    8900,  45, 1, 1, 1, 'https://images.unsplash.com/photo-1555507036-ab1f4038808a?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(3,  1, 'panaderia', 'pan',    'almojabana boyacense horneada',
    'Esponjosa almojábana artesanal preparada con cuajada fresca y maíz molido.',
    'cuajada fresca|cuajada con arequipe',
    5200,  65, 1, 0, 0, 'https://images.unsplash.com/photo-1586444248902-2f64eddc13df?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(4,  1, 'panaderia', 'pan',    'pan masa madre semillas',
    'Rebanadas generosas de hogaza rústica fermentada naturalmente con chía, girasol y avena.',
    'semillas andinas|aceitunas y romero|nueces y miel',
    9500,  35, 1, 0, 1, 'https://images.unsplash.com/photo-1549931319-a545dcf3bc73?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(5,  2, 'panaderia', 'pastel', 'torta humeda chocolate y cafe',
    'Bizcocho tres capas con cacao colombiano al 70%, almíbar de espresso y ganache brillante.',
    'cacao 70 con espresso|chocolate con avellana|chocolate con frutos rojos',
    14000, 30, 1, 1, 1, 'https://images.unsplash.com/photo-1578985545062-69928b1d9587?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(6,  2, 'panaderia', 'postre', 'cheesecake cremoso artesanal',
    'Base crocante de galleta con crema horneada suave y reducción natural de fruta colombiana.',
    'maracuya silvestre|mora de castilla|arequipe con cafe|agraz andino',
    13200, 28, 1, 1, 1, 'https://images.unsplash.com/photo-1533134242443-d4fd215305ad?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(7,  2, 'panaderia', 'pastel', 'pastel zanahoria y nuez',
    'Torta especiada con canela, zanahoria orgánica, trozos suaves y frosting de queso crema.',
    'frosting queso crema|glaseado vainilla|caramelo salado',
    12500, 26, 1, 0, 0, 'https://images.unsplash.com/photo-1621303837174-89787a7d4729?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(8,  2, 'panaderia', 'postre', 'tiramisu clasico espresso',
    'Capas de soletilla bañadas en espresso doble del Huila con crema mascarpone y cacao puro.',
    'espresso tradicional|amaretto suave|cacao oscuro',
    14800, 22, 1, 0, 0, 'https://images.unsplash.com/photo-1571877227200-a0d98ea607e9?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

-- ========================= SECCIÓN 2: BEBIDAS (Cafés Calientes y Fríos) =========================
(9,  3, 'bebidas', 'caliente', 'espresso doble origen huila',
    'Extracción doble intensa con notas a panela, caramelo tostado y chocolate negro.',
    NULL, 6500,  70, 1, 1, 1, 'https://images.unsplash.com/photo-1517701604599-bb29b565090c?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(10, 3, 'bebidas', 'caliente', 'cappuccino cremoso artesanal',
    'Balance perfecto entre doble espresso y microespuma sedosa espolvoreada con cacao.',
    NULL, 9500,  60, 1, 1, 1, 'https://images.unsplash.com/photo-1572442388796-11668a67e53d?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(11, 3, 'bebidas', 'caliente', 'latte cremoso de la casa',
    'Leche vaporizada a temperatura exacta sobre carga de espresso aromático de altura.',
    NULL, 10200, 55, 1, 1, 1, 'https://images.unsplash.com/photo-1534778101976-62847782c213?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(12, 3, 'bebidas', 'caliente', 'filtrado v60 geisha narino',
    'Método manual vertido lento con perfil floral a jazmín, bergamota y miel de caña.',
    NULL, 13800, 35, 1, 0, 0, 'https://images.unsplash.com/photo-1544787219-7f47ccb76574?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(13, 3, 'bebidas', 'caliente', 'mocaccino cacao colombiano',
    'Fusión cálida de espresso recién extraído, chocolate artesanal fundido y leche cremosa.',
    NULL, 11500, 42, 1, 0, 0, 'https://images.unsplash.com/photo-1578314675249-a6910f80cc4e?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(14, 4, 'bebidas', 'fria',     'cold brew naranja y panela',
    'Infusión en frío durante 18 horas servida con hielo cristalino y cítricos naturales.',
    NULL, 12000, 48, 1, 1, 1, 'https://images.unsplash.com/photo-1517701550927-30cf4ba1dba5?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(15, 4, 'bebidas', 'fria',     'frappe mocha intenso',
    'Granizado cremoso de café de origen con salsa de cacao oscuro y toque frío.',
    NULL, 13500, 40, 1, 1, 1, 'https://images.unsplash.com/photo-1461023058943-07fcbe16d735?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(16, 4, 'bebidas', 'fria',     'iced latte caramelo artesanal',
    'Espresso doble vertido sobre leche fría y hielo con hilos de caramelo de panela.',
    NULL, 11800, 45, 1, 0, 0, 'https://images.unsplash.com/photo-1517701604599-bb29b565090c?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

-- ========================= SECCIÓN 3: CAFÉ-GRANO (Bolsas de Grano Tostado) =========================
(17, 5, 'cafe-grano', 'grano', 'bolsa huila reserva especial',
    'Grano entero lavado a 1850 msnm con notas dulces a miel, frutos rojos y caramelo.',
    NULL, 34000, 40, 1, 1, 1, 'https://images.unsplash.com/photo-1559056199-641a0ac8b55e?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(18, 5, 'cafe-grano', 'grano', 'bolsa narino geisha altura',
    'Microlote exótico cultivado en faldas volcánicas con aroma floral y acidez brillante.',
    NULL, 46000, 25, 1, 1, 1, 'https://images.unsplash.com/photo-1447933601403-0c6688de566e?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(19, 5, 'cafe-grano', 'grano', 'bolsa quindio tueste medio',
    'Café balanceado del paisaje cafetero con cuerpo sedoso y notas a nuez y cacao.',
    NULL, 32000, 50, 1, 1, 1, 'https://images.unsplash.com/photo-1611854779393-1b2da9d400fe?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(20, 5, 'cafe-grano', 'grano', 'bolsa sierra nevada organico',
    'Cultivo sostenible bajo sombra con tueste medio oscuro y notas intensas a chocolate.',
    NULL, 36500, 34, 1, 0, 1, 'https://images.unsplash.com/photo-1514432324607-a09d9b4aefdd?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(21, 5, 'cafe-grano', 'grano', 'bolsa santander mesa santos',
    'Grano tradicional suave de baja acidez con notas herbales, avellana y caña dulce.',
    NULL, 35000, 30, 1, 0, 1, 'https://images.unsplash.com/photo-1497935586351-b67a49e012bf?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

(22, 5, 'cafe-grano', 'grano', 'bolsa antioquia blend espresso',
    'Mezcla de la casa diseñada especialmente para máquinas espresso y moka italiana.',
    NULL, 31000, 44, 1, 0, 0, 'https://images.unsplash.com/photo-1587734195503-904fca47e0e9?auto=format&fit=crop&w=1000&q=80', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime'));
