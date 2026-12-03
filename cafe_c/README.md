# CAFÉCORE · Tienda de Cafetería y Operación en Local (`cafe_c`)

Aplicación web full-stack en español construida con **ASP.NET Core 10 (Razor Pages)**, **Entity Framework Core 10**, **PostgreSQL 16** y **Docker Compose**, con precios en **pesos colombianos (COP)**.

Incluye tanto la **tienda pública de cafetería** (catálogo, categorías, detalle de producto y carrito/pedidos) como el **panel de administración** (CRUD de productos/categorías, gestión de pedidos y módulos de equipos, mantenimientos y técnicos).

> **Advertencia de seguridad (Desarrollo local únicamente):**  
> El contenedor `cafeteria_sql` usa `POSTGRES_HOST_AUTH_METHOD=trust` (sin contraseña) y los puertos se publican únicamente sobre `${HOST_IP}` (por defecto `127.0.0.1`, nunca `0.0.0.0`). **No usar autenticación `trust` en producción ni exponer este puerto en redes públicas.**

---

## 1. Stack Tecnológico

| Capa | Tecnología |
|---|---|
| Backend & Web | .NET 10 · ASP.NET Core Razor Pages |
| ORM | Entity Framework Core 10 + `Npgsql.EntityFrameworkCore.PostgreSQL` |
| Base de datos | PostgreSQL 16 (`postgres:16-alpine`) en contenedor `cafeteria_sql` |
| Interfaz | Bootstrap 5 + CSS personalizado CAFÉCORE + Font Awesome 6 |
| Moneda | Pesos colombianos (`COP`, formato `$ 9.500 COP`) |
| Contenedores | Docker & Docker Compose |
| Pruebas | xUnit + `Microsoft.AspNetCore.Mvc.Testing` (`CafeC.Tests`) |

---

## 2. Estructura del Proyecto

```text
cafe_c/
├── Data/
│   ├── CafeDbContext.cs            # Contexto EF Core para PostgreSQL 16
│   └── DbSeeder.cs                 # Datos iniciales (categorías, productos COP, equipos)
├── Migrations/                     # Migraciones EF Core para PostgreSQL
├── Models/
│   ├── Categoria.cs                # Categorías del catálogo
│   ├── Producto.cs                 # Productos con precios en COP y stock
│   ├── Pedido.cs / DetallePedido.cs# Pedidos generados desde el carrito
│   ├── Equipo.cs / Mantenimiento.cs / Tecnico.cs
│   ├── Enums.cs
│   └── MonedaExtensions.cs         # Formateador oficial COP ($ X.XXX COP)
├── Pages/
│   ├── Index.cshtml(.cs)           # Portada pública + resumen operativo
│   ├── Tienda/                     # Catálogo público (/Tienda, /productos) y Detalle
│   ├── Carrito/                    # Carrito en sesión, checkout y confirmación
│   ├── Admin/Productos/            # CRUD protegido de productos y creación de categorías
│   ├── Admin/Pedidos/              # Gestión de pedidos y cambio de estado
│   ├── Equipos/ Mantenimientos/ Tecnicos/
│   └── Account/                    # Login, Registro y Logout
├── Services/
│   └── CarritoService.cs           # Manejo de carrito en sesión HTTP
├── tests/
│   └── CafeC.Tests/                # Pruebas unitarias y de integración
├── Dockerfile
├── docker-compose.yml
├── init.sql                        # Esquema idempotente + datos iniciales en PostgreSQL
├── .env / .env.example
└── README.md
```

---

## 3. Variables de Entorno y Seguridad de Puertos

Archivo `.env` (creado a partir de `.env.example`):

```dotenv
# IP del host donde se publican los puertos (NUNCA usar 0.0.0.0)
HOST_IP=127.0.0.1

# Puertos locales publicados sobre HOST_IP
WEB_PORT=5188
DB_PORT=5432

# PostgreSQL 16 sin contraseña (autenticación trust SOLO para desarrollo local)
POSTGRES_USER=cafeteria
POSTGRES_DB=cafeteria_db
POSTGRES_HOST_AUTH_METHOD=trust

ASPNETCORE_ENVIRONMENT=Development
```

---

## 4. Cómo Levantar con Docker Compose

```bash
cd /home/gabriel/Proyectos/IRONCORE/cafe_c
cp -n .env.example .env
dotnet publish CafeC.csproj -c Release -o publish /p:UseAppHost=false
docker compose up -d --build
```

Verifica que los servicios estén activos y enlazados solo a `127.0.0.1`:

```bash
docker compose ps
ss -tuln | grep -E ':(5188|5432)\b'
```

### Rutas principales
- **Portada / Inicio:** `http://127.0.0.1:5188/`
- **Catálogo de productos (público):** `http://127.0.0.1:5188/Tienda` (o `/productos`)
- **Carrito de compras (público):** `http://127.0.0.1:5188/Carrito`
- **Panel Admin de Productos (requiere login):** `http://127.0.0.1:5188/Admin/Productos`
- **Panel Admin de Pedidos (requiere login):** `http://127.0.0.1:5188/Admin/Pedidos`
- **Acceso administrador:** usuario **`admin`** · contraseña **`12345`**

---

## 5. Conexión Directa a PostgreSQL (`cafeteria_sql`) sin Contraseña

Gracias a `POSTGRES_HOST_AUTH_METHOD=trust` (solo local):

```bash
docker exec -it cafeteria_sql psql -U cafeteria -d cafeteria_db
```

O desde tu equipo local (si tienes `psql` instalado):

```bash
psql -h 127.0.0.1 -p 5432 -U cafeteria -d cafeteria_db
```

---

## 6. Ejecutar Pruebas Automatizadas

```bash
cd /home/gabriel/Proyectos/IRONCORE/cafe_c
dotnet test CafeC.slnx --verbosity normal
```
