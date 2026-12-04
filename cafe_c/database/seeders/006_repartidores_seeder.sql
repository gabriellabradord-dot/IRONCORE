-- Seeder 006: Los 10 repartidores (deliveries) disponibles para asignar a pedidos
PRAGMA foreign_keys = ON;

INSERT OR IGNORE INTO Repartidores (Id, Codigo, Nombre, Telefono, Vehiculo, Disponible) VALUES
(1,  'DEL-01', 'Sebastián Morales',  '3004128891', 'Moto Yamaha FZ 150',       1),
(2,  'DEL-02', 'Valentina Castaño',  '3105239942', 'Scooter Eléctrica Niu',    1),
(3,  'DEL-03', 'Andrés Felipe Ruiz', '3156341053', 'Moto Honda CB 125F',       1),
(4,  'DEL-04', 'Natalia Ospina',     '3207452164', 'Moto Suzuki Gixxer 150',   1),
(5,  'DEL-05', 'Julián Esteban Gil', '3018563275', 'Moto Bajaj Pulsar NS125',  1),
(6,  'DEL-06', 'Daniela Pineda',     '3119674386', 'Bicicleta Eléctrica Cargo',1),
(7,  'DEL-07', 'Santiago Herrera',   '3162785497', 'Moto AKT NKD 125',         1),
(8,  'DEL-08', 'Paula Andrea Mejía', '3213896508', 'Scooter Kymco Twist',      1),
(9,  'DEL-09', 'Nicolás Vargas',     '3044907619', 'Moto Victory Bomber 150',  1),
(10, 'DEL-10', 'Gabriela Quintero',  '3185018720', 'Moto Hero Hunk 160R',      1);
