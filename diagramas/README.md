# Diagramas CAFÉCORE

Diagramas del sistema real de la cafetería **CAFÉCORE**, generados desde el esquema, las rutas y el código de `cafe_c`.

> **Nota importante sobre MySQL:** la aplicación de este repositorio usa **SQLite** (`database/cafeteria.sqlite`) con Entity Framework Core. Los diagramas 1 y 2 representan el modelo real con sus tipos SQLite. El diagrama 9 es la versión equivalente para **MySQL 8**, útil si el informe o la exposición lo exigen. La aplicación no cambia de motor.

## Índice

| # | Diagrama | Archivo editable | Imagen |
|---|----------|------------------|--------|
| 1 | Modelo entidad-relación completo | [`01_modelo_er_completo.mmd`](01_modelo_er_completo.mmd) | [SVG](svg/01_modelo_er_completo.svg) · [PNG](png/01_modelo_er_completo.png) |
| 2 | Modelo entidad-relación resumido | [`02_modelo_er_resumido.mmd`](02_modelo_er_resumido.mmd) | [SVG](svg/02_modelo_er_resumido.svg) · [PNG](png/02_modelo_er_resumido.png) |
| 3 | Mapa de páginas y navegación | [`03_mapa_paginas.mmd`](03_mapa_paginas.mmd) | [SVG](svg/03_mapa_paginas.svg) · [PNG](png/03_mapa_paginas.png) |
| 4 | Flujo completo del comprador | [`04_flujo_comprador.mmd`](04_flujo_comprador.mmd) | [SVG](svg/04_flujo_comprador.svg) · [PNG](png/04_flujo_comprador.png) |
| 5 | Login del administrador y token | [`05_login_token_admin.mmd`](05_login_token_admin.mmd) | [SVG](svg/05_login_token_admin.svg) · [PNG](png/05_login_token_admin.png) |
| 6 | Flujo del pedido en el panel admin | [`06_flujo_pedido_admin.mmd`](06_flujo_pedido_admin.mmd) | [SVG](svg/06_flujo_pedido_admin.svg) · [PNG](png/06_flujo_pedido_admin.png) |
| 7 | Estados de la orden y del pedido | [`07_estados_pedido.mmd`](07_estados_pedido.mmd) | [SVG](svg/07_estados_pedido.svg) · [PNG](png/07_estados_pedido.png) |
| 8 | Arquitectura general y persistencia | [`08_arquitectura_general.mmd`](08_arquitectura_general.mmd) | [SVG](svg/08_arquitectura_general.svg) · [PNG](png/08_arquitectura_general.png) |
| 9 | Modelo ER equivalente en MySQL 8 | [`09_modelo_er_mysql.mmd`](09_modelo_er_mysql.mmd) | [SVG](svg/09_modelo_er_mysql.svg) · [PNG](png/09_modelo_er_mysql.png) |

Abre [`index.html`](index.html) para ver todos los diagramas en una sola página.

## Credenciales y token del administrador

| Dato | Valor |
|------|-------|
| Correo del administrador | `admindelcofe@gmail.com` |
| Contraseña | `3103042504@g` |
| Token maestro del administrador | `adm_shield_cafecore_master_2026` |
| Tipo de credencial | `ADMIN_PRIVILEGIADO` |
| Clave de firma | `ADM-SEAL-CAFECORE-2026` |
| Permisos | `PANEL_ADMIN`, `ORDENES_PENDIENTES`, `ACEPTAR_CONFIRMAR_ENVIAR`, `GASTOS_MENSUALES`, `STOCK_CAFE` |
| Cookie de sesión | `CafeCore.Auth` (8 horas) |
| Cookie del token | `CafeCore.Token` (8 horas) |
| Cookie del carrito | `CafeCore.Carrito` (6 horas) |

> El token `adm_shield_cafecore_master_2026` lo crea el seeder `003_usuarios_y_tokens_seeder.sql`. Si el administrador inicia sesión y no tuviera un token activo, el sistema genera uno nuevo con el prefijo `adm_shield_`.

Token de cliente para demostrar el rechazo `403`:

| Dato | Valor |
|------|-------|
| Token | `cli_tienda_camila_demo_2026` |
| Tipo de credencial | `CLIENTE_TIENDA` |
| Clave de firma | `NULL` |
| Permisos | `ARMAR_ORDEN`, `PROCESO_PEDIDO`, `DESCARGAR_COMPROBANTE` |

### Leyenda de cardinalidades del ER

| Símbolo Mermaid | Significado |
|-----------------|-------------|
| `||--||` | uno a uno obligatorio |
| `||--o{` | uno a muchos |
| `o|--o{` | cero o uno a muchos (FK opcional) |
| `||--|{` | uno a uno o más |

### Cómo se envía el token

El `TokenAccesoMiddleware` acepta el token en cualquiera de estas formas:

```http
Authorization: Bearer adm_shield_cafecore_master_2026
X-Auth-Token: adm_shield_cafecore_master_2026
GET /Admin/Pedidos?token=adm_shield_cafecore_master_2026
Cookie: CafeCore.Token=adm_shield_cafecore_master_2026
```

### Respuestas de `/api/admin/*`

| Caso | Código |
|------|--------|
| Sin token, token inactivo o vencido | `401 Unauthorized` |
| Token de cliente (`CLIENTE_TIENDA`) o credencial incoherente | `403 Forbidden` |
| Token `ADMIN_PRIVILEGIADO` con `ClaveFirma` válida | `200 OK` |

El login con rol `Administrador` redirige directamente a `/Admin/Index`; el administrador no entra a `/Index`, `/Panaderia`, `/Bebidas` ni `/CafeGrano`.

### Prueba rápida del token

Con la aplicación corriendo en `http://localhost:5188`:

```bash
# 401: sin token
curl -i http://localhost:5188/api/admin/ordenes-pendientes

# 403: token de cliente
curl -i -H "Authorization: Bearer cli_tienda_camila_demo_2026" \
  http://localhost:5188/api/admin/ordenes-pendientes

# 200: token del administrador
curl -i -H "Authorization: Bearer adm_shield_cafecore_master_2026" \
  http://localhost:5188/api/admin/ordenes-pendientes
```

También puede abrirse el panel directamente con:

```text
http://localhost:5188/Admin/Pedidos?token=adm_shield_cafecore_master_2026
```

## Flujo resumido del comprador

1. El cliente entra a `/Index` y elige **Panadería**, **Bebidas** o **Café-Grano**.
2. Abre el modal del producto, elige opciones, cantidad y comentario (máximo 120 caracteres).
3. `OpcionesSeccion` recalcula en el servidor el precio según tamaño, leche, sabor, bolsa o extras.
4. `CarritoService` guarda el carrito en sesión y valida stock.
5. En `/Orden` se muestran los subtotales de las tres secciones, el IVA del **8 %** y el total.
6. Pago en efectivo → `pago-contra-entrega`; pago con tarjeta ficticia → `pago`.
7. Al confirmar se crea `OrdenesCliente` + `Pedidos`, se descuenta stock y se calcula `NumeroLlegada` y el código `CF-AAAAMMDD-####`.
8. La confirmación del comprador muestra solo código, estado y total. **Nunca** muestra el `Id` ni el `NumeroLlegada`.
9. El administrador ve `ID # · Llegada #` únicamente en `/Admin/Pedidos`.

## Base de datos

- 12 tablas: `Categorias`, `Productos`, `Usuarios`, `TokensAcceso`, `StockMarcasCafe`, `GastosMensuales`, `Repartidores`, `OrdenesCliente`, `DetallesOrdenCliente`, `Pedidos`, `DetallesPedido`, `NotificacionesPedido`.
- 10 migraciones y 7 seeders en `cafe_c/database/`.
- Claves foráneas principales: productos → categorías; tokens → usuarios; detalles → orden/pedido y producto; pedidos → orden, usuario y repartidor; notificaciones → pedido y usuario.
- Restricciones importantes: `Pedidos.OrdenClienteId`, `Pedidos.Codigo` y `Pedidos.NumeroLlegada` son únicos; el comentario está limitado a 120 caracteres; los estados y métodos de pago usan `CHECK`.

### Equivalencia para MySQL 8

El diagrama **9** muestra el mismo modelo con tipos MySQL. Esta es la equivalencia aplicada:

| SQLite (real) | MySQL 8 sugerido |
|---------------|------------------|
| `INTEGER PRIMARY KEY AUTOINCREMENT` | `INT AUTO_INCREMENT PRIMARY KEY` |
| `INTEGER` | `INT` |
| `INTEGER` booleano (`0/1`) | `TINYINT(1)` |
| `TEXT` | `VARCHAR(n)` o `TEXT` |
| `NUMERIC` para precios | `DECIMAL(12,2)` |
| `TEXT` con fecha `YYYY-MM-DD HH:MM:SS` | `DATETIME` |
| `strftime('%Y-%m-%d %H:%M:%S','now','localtime')` | `CURRENT_TIMESTAMP` |
| `CHECK (...)` | `CHECK (...)` (MySQL 8.0.16+) |

> Si necesitas el script `CREATE TABLE` completo para MySQL, se puede generar una versión aparte sin cambiar la aplicación, que seguiría usando SQLite.

## Regenerar los diagramas

Los `.mmd` son la fuente editable. Para volver a generar SVG y PNG:

```bash
cd /home/gabriel/Proyectos/IRONCORE/diagramas
python3 render.py
```

El script usa la API pública de [Kroki](https://kroki.io/) y requiere conexión a Internet. También puedes abrir los `.mmd` en VS Code con la extensión **Markdown Preview Mermaid Support** o en [mermaid.live](https://mermaid.live/).

## Sugerencias de figuras para el informe

- **Figura 1.** Modelo entidad-relación completo de CAFÉCORE.
- **Figura 2.** Modelo relacional resumido por módulos.
- **Figura 3.** Mapa de navegación entre la tienda del comprador y el panel administrativo.
- **Figura 4.** Flujo de compra y personalización de productos.
- **Figura 5.** Autenticación del administrador y validación del token.
- **Figura 6.** Flujo operativo del pedido en el panel administrativo.
- **Figura 7.** Máquina de estados de la orden y del pedido.
- **Figura 8.** Arquitectura general, servicios y persistencia.
- **Figura 9.** Modelo equivalente en MySQL 8 (si se exige ese motor).
