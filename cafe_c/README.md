# CAFÉCORE (`cafe_c`) · Cafetería Virtual

Aplicación web de cafetería virtual colombiana con precios en **COP**, base de datos **SQLite 3 desacoplada en `database/`** lista para **DBeaver Community**, contraseñas protegidas con **PBKDF2-SHA256**, tokens diferenciados entre Administrador y Cliente, y seguimiento con notificaciones y descarga de comprobante en PDF.

## 1. Base de Datos (`database/cafeteria.sqlite`)

Archivo directo para **DBeaver Community**:
`/home/gabriel/Proyectos/IRONCORE/cafe_c/database/cafeteria.sqlite`

### Tablas principales
- `Usuarios`: cuentas con correo único y contraseña hasheada (`PBKDF2-SHA256`).
- `TokensAcceso`: diferencia estructuralmente al Administrador (`TipoCredencial = 'ADMIN_PRIVILEGIADO'` y `ClaveFirma` obligatoria) frente al Cliente (`TipoCredencial = 'CLIENTE_TIENDA'` y `ClaveFirma = NULL`).
- `OrdenesCliente` y `DetallesOrdenCliente`: guardan la orden del cliente en estado `EnArmado` mientras selecciona items de **Panadería**, **Bebidas** y **Café-Grano**.
- `Pedidos` y `DetallesPedido`: se conectan con `OrdenesCliente` (`OrdenClienteId`) **únicamente cuando el cliente confirma la orden** para iniciar el pedido.
- `NotificacionesPedido`: almacena las notificaciones enviadas al cliente cuando el administrador **acepta**, **confirma** y **envía** la orden.
- `Repartidores` (10 deliveries), `StockMarcasCafe` (en minúsculas sin caracteres especiales), `GastosMensuales`, `Categorias` y `Productos`.

Reconstruir desde cero si se desea:
```bash
./database/migrate.sh --fresh
```

## 2. Acceso y Flujo

- **Administrador:** `admindelcofe@gmail.com` · contraseña `3103042504@g` (entra directo a `/Admin`, nunca a la tienda pública).
- **Clientes:** sección **Crear usuario** (`/Account/Register`), **Panadería**, **Bebidas**, **Café-Grano**, **La Orden** (`/Orden`) y **Proceso del Pedido** (`/ProcesoPedido`, donde llegan las notificaciones de orden aceptada, confirmada y enviada, habilitando la descarga del comprobante PDF al enviarse).

## 3. Ejecutar y Probar

```bash
cd /home/gabriel/Proyectos/IRONCORE/cafe_c
dotnet run
dotnet test CafeC.slnx
```
