# CAFÉCORE (`cafe_c`) · Cafetería Virtual

Backend y tienda virtual de cafetería colombiana con precios en **COP**, validación de peticiones por **Token**, control de **Gastos Mensuales**, **Stock de marcas de café en minúsculas y sin caracteres especiales**, y despacho con **10 deliveries + comprobante PDF**.

## 1. Carpeta `database/` (Separada de C# y lista para DBeaver Community)

Archivo SQLite 3 directo para abrir en **DBeaver Community**:
`/home/gabriel/Proyectos/IRONCORE/cafe_c/database/cafeteria.sqlite`

```text
cafe_c/database/
├── cafeteria.sqlite                              # Base de datos SQLite 3 lista para DBeaver Community
├── schema.sql                                    # Esquema consolidado de las 9 tablas
├── migrate.sh                                    # Script Linux (./database/migrate.sh --fresh)
├── migrations/
│   ├── 001_create_categorias_table.sql
│   ├── 002_create_productos_table.sql            # Items en minúsculas y sin caracteres especiales
│   ├── 003_create_usuarios_y_tokens_table.sql    # Usuarios y TokensAcceso
│   ├── 004_create_stock_marcas_cafe_table.sql    # Marcas de café en minúsculas y sin especiales
│   ├── 005_create_gastos_mensuales_table.sql     # Gastos mensuales operativos en COP
│   ├── 006_create_repartidores_table.sql         # Flota de 10 deliveries (DEL-01 a DEL-10)
│   ├── 007_create_pedidos_table.sql              # Flujo Pendiente -> Confirmada -> Enviado
│   └── 008_create_detalles_pedido_table.sql      # Nombres de items en minúsculas y sin especiales
└── seeders/
    ├── 001_categorias_seeder.sql
    ├── 002_productos_seeder.sql
    ├── 003_usuarios_y_tokens_seeder.sql
    ├── 004_stock_marcas_cafe_seeder.sql
    ├── 005_gastos_mensuales_seeder.sql
    ├── 006_repartidores_seeder.sql
    └── 007_pedidos_seeder.sql
```

## 2. Validación por Token de Admin

Cada petición es validada por `TokenAccesoMiddleware` contra la tabla `TokensAcceso` (vía header `Authorization: Bearer <token>`, `X-Auth-Token`, query `?token=...` o cookie `CafeCore.Token`).

- **Token Admin inicial:** `tok_admin_cafecore_2026` (usuario `admin` / `12345`)
- **Token Cliente inicial:** `tok_cliente_camila_2026` (usuario `camila` / `12345`)

Si el token pertenece a **Administrador**, habilita acceso a:
1. **Centro de Órdenes (`/Admin/Pedidos` y `/api/admin/ordenes-pendientes`):**
   - **Órdenes pendientes:** número de orden, precio COP, pago confirmado, items en minúsculas sin caracteres especiales y cuadro de petición especial (ej. *alergico a las nueces*).
   - **Próximos a entrega:** asignación de uno de los **10 deliveries**, generando el **comprobante PDF** con el diseño de la página (`¡GRACIAS POR SU COMPRA!` + orden + dirección + tlf repartidor si está paga, o `PAGO CONTRA-ENTREGA , PENDIENTE $ **** COP` si no está paga).
   - **Órdenes a entregar:** orden confirmada con opción de **anexar el comprobante PDF** y **enviar pedido** mostrando el mensaje de *Pedido enviado*.
2. **Gastos Mensuales (`/Admin/Gastos` y `/api/admin/gastos-mensuales`)**
3. **Stock de Marcas de Café (`/Admin/StockCafe` y `/api/admin/stock-cafe`)**

## 3. Experiencia separada: comprador vs administrador

- **Administrador:** al iniciar sesión entra directo a su propio layout y dashboard (`/Admin/Index`); no ve la tienda del comprador. En `/Admin/Pedidos` ve el `Id` y el `NumeroLlegada` de cada orden.
- **Comprador:** portada con carrusel de anuncios y menú hamburguesa de **3 secciones**:
  1. **Panadería** (`/Panaderia`): carrusel de 5 especiales/combos y formulario por item con sabores, cantidad, comentario (máx. 120) y, solo en panes, **caliente / ambiente**.
  2. **Bebidas** (`/Bebidas`): tamaño a escala (8/12/16 oz), tipo de leche, azúcar, vainilla y comentario.
  3. **Café-Grano** (`/CafeGrano`): bolsa de 250 g / 500 g / 1 kg con icono a escala y molienda.
- Cada formulario tiene **Comprar ya** y **Añadir a la orden**. **La Orden** (`/Orden`) agrupa los items por sección con subtotal, impuesto del 8% y total; el pago en **efectivo** se registra como `pago-contra-entrega` y el pago con **tarjeta** (formulario ficticio con botón *Generar ejemplo*) como `pago`.

## 4. Ejecución y Pruebas

```bash
cd /home/gabriel/Proyectos/IRONCORE/cafe_c
dotnet run
dotnet test CafeC.slnx
```
