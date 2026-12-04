# CAFÉCORE · Cafetería Virtual Colombiana

Aplicación web de **cafetería virtual** con precios en **pesos colombianos (COP)**, construida con **ASP.NET Core 10 (Razor Pages)** y una capa de base de datos desacoplada en **`cafe_c/database/`** sobre **SQLite 3** lista para abrir directamente en **DBeaver Community**.

## Estructura Principal

- `cafe_c/database/` — Definición SQL pura (`migrations/`, `seeders/`, `schema.sql`, `migrate.sh`) y archivo `cafeteria.sqlite`.
- `cafe_c/` — Backend y vistas web de la cafetería virtual (catálogo, carrito, pedidos, seguimiento, usuarios y panel admin).

## Ejecución Rápida (Linux)

```bash
cd cafe_c
dotnet run
```

## Abrir la Base de Datos en DBeaver Community

1. Abre **DBeaver Community** → **Nueva Conexión** → **SQLite**.
2. En **Path**, selecciona:
   `/home/gabriel/Proyectos/IRONCORE/cafe_c/database/cafeteria.sqlite`
3. Haz clic en **Finalizar** para explorar las tablas (`Categorias`, `Productos`, `Usuarios`, `Pedidos`, `DetallesPedido`) y su diagrama ER.
