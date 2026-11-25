# CafeCore · Mantenimiento Preventivo para Cafeterías

Aplicación web completa desarrollada con **ASP.NET Core Razor Pages + Entity Framework Core + SQLite** para la gestión del mantenimiento preventivo de equipos de cafetería.

Proyecto formativo **SENA** · Base de datos local **sin contraseña** (SQLite).

---

## 1. Tecnologías utilizadas

| Capa | Tecnología |
|---|---|
| Framework | .NET 10 (LTS) · ASP.NET Core Razor Pages |
| Base de datos | SQLite 3 (archivo local, sin credenciales) |
| ORM | Entity Framework Core 10 (Code-First + Migraciones) |
| UI | Bootstrap 5.3, CSS personalizado, Google Fonts (Poppins + Inter), Font Awesome 6 |
| Imágenes | Unsplash (fotos de stock reales) |
| Validación | Data Annotations + jQuery Validation Unobtrusive + validación remota de fechas |
| JavaScript | Vanilla JS (preview de imágenes, validación de fecha, contadores, confirmaciones) |

> La solución fue creada con el SDK **.NET 10.0.114**, la versión LTS más reciente instalada en el equipo. Si usas .NET 8, cambia `<TargetFramework>net10.0</TargetFramework>` por `net8.0` y ajusta los paquetes EF Core a la versión 8.x.

---

## 2. Estructura del proyecto

```
cafe_c/
├── CafeC.slnx                        # Solución
├── CafeC.csproj                      # Proyecto web (net10.0)
├── Program.cs                       # Arranque, EF Core, seed, endpoint de validación
├── appsettings.json                 # Cadena de conexión SQLite
├── cafecore.db                       # Base de datos generada por las migraciones
├── Data/
│   ├── CafeDbContext.cs              # DbContext + reglas e índices
│   └── DbSeeder.cs                  # Datos de demostración
├── Migrations/
│   ├── 20261125115532_InitialCreate.cs
│   ├── ...Designer.cs
│   └── CafeDbContextModelSnapshot.cs
├── Models/
│   ├── Equipo.cs                    # Entidad + validaciones
│   ├── Mantenimiento.cs             # Entidad + validaciones
│   ├── Tecnico.cs                   # Entidad + validaciones
│   └── Enums.cs                     # EstadoEquipo, TipoMantenimiento y helpers
├── Pages/
│   ├── Index.cshtml(.cs)            # Dashboard con tarjetas de resumen
│   ├── Error.cshtml(.cs)            # Página de error personalizada (404/500/403)
│   ├── Equipos/
│   │   ├── Index · Crear · Editar · Detalles · Eliminar
│   │   └── _EquipoForm.cshtml       # Formulario compartido con preview de imagen
│   ├── Mantenimientos/
│   │   └── Index · Crear · Editar · Detalles · Eliminar
│   ├── Tecnicos/
│   │   └── Index · Crear · Editar · Eliminar
│   └── Shared/
│       ├── _Layout.cshtml           # Sidebar + topbar + alertas
│       └── _ValidationScriptsPartial.cshtml
└── wwwroot/
    ├── css/site.css                 # Tema oscuro premium (naranja + verde neón)
    ├── js/site.js                   # Interacciones y validaciones de cliente
    └── lib/                         # Bootstrap, jQuery y jQuery Validation
```

---

## 3. Cómo ejecutar el proyecto

### Requisitos previos

- .NET SDK 10 (o superior): `dotnet --version`
- Herramienta EF Core (solo si vas a crear migraciones nuevas):

```bash
dotnet tool install --global dotnet-ef --version 10.0.15
export PATH="$PATH:$HOME/.dotnet/tools"
```

### Ejecución

```bash
cd "/home/gabriel/Proyectos/c#/cafe_c"

dotnet restore
dotnet build
dotnet run
```

Abre en el navegador:

```
http://localhost:5188
```

**No hay login ni credenciales.** La base de datos se crea/actualiza y se llena con datos de demostración automáticamente al iniciar (`Database.MigrateAsync()` + `DbSeeder`).

> Nota: la carpeta real es `Proyectos/c#/cafe_c` (con `P` mayúscula, respetando la carpeta existente del usuario). En Linux la ruta es sensible a mayúsculas.

### Comandos de base de datos (ya ejecutados)

```bash
cd "/home/gabriel/Proyectos/c#/cafe_c"
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Reiniciar la base de datos desde cero

```bash
# Detén la aplicación (Ctrl + C) y luego:
rm cafecore.db
dotnet run
# La migración y el seed se aplican nuevamente al arrancar.
```

---

## 4. Conexión a DBeaver Community (sin contraseña)

El archivo de base de datos está en:

```
/home/gabriel/Proyectos/c#/cafe_c/cafecore.db
```

### Paso a paso

1. Abre **DBeaver Community**.
2. Ve a **Base de datos → Nueva conexión de base de datos** (o `Ctrl + Shift + N`).
3. Selecciona **SQLite** y pulsa **Siguiente**.
4. En **Path to Database / Ruta de la base de datos**, pulsa **Browse / Examinar** y elige el archivo:
   `.../cafe_c/cafecore.db`
5. Deja **Usuario** y **Contraseña** vacíos. SQLite no usa credenciales.
6. Si DBeaver solicita descargar el driver, acepta (**Download**).
7. Pulsa **Test Connection / Probar conexión**. Debe mostrar *Connected*.
8. Pulsa **Finish / Finalizar**.
9. En el panel izquierdo despliega la conexión → **main** → **Tables**.
   Verás las tablas:
   - `Equipos`
   - `Mantenimientos`
   - `Tecnicos`
   - `__EFMigrationsHistory`
10. Haz doble clic en una tabla y abre la pestaña **Data** para ver los registros.
    También puedes abrir un **SQL Editor** (`F3`) y ejecutar, por ejemplo:

```sql
SELECT * FROM Equipos ORDER BY Nombre;
SELECT m.Id, e.Nombre AS Equipo, m.Fecha, m.Tipo, t.Nombre AS Tecnico
FROM Mantenimientos m
JOIN Equipos e ON e.Id = m.EquipoId
JOIN Tecnicos t ON t.Id = m.TecnicoId
ORDER BY m.Fecha DESC;
```

### Si aparece «database is locked»

SQLite permite **varias lecturas simultáneas**, pero bloquea la escritura mientras la app está corriendo. Para editar datos desde DBeaver:

- Detén la aplicación (`Ctrl + C` en la terminal) y vuelve a conectar, **o**
- En DBeaver, edita las propiedades de la conexión y activa el modo **Read-only** para consultar sin bloquear.

No necesitas instalar servidores, usuarios ni otorgar permisos.

---

## 5. Funcionalidades

### Dashboard
- Tarjetas de resumen: **Total de equipos**, **Equipos operativos**, **Equipos en mantenimiento** y **Mantenimientos pendientes**.
- Actividad reciente con los últimos servicios.
- Distribución del estado de los equipos con barras de progreso.
- Equipos que requieren atención y accesos rápidos.

### CRUD de Equipos
- Crear, listar, filtrar por estado, buscar por nombre/marca, editar, ver ficha y eliminar.
- Imagen mediante URL con **vista previa en vivo** e imágenes sugeridas.
- Eliminación en cascada de su historial (con advertencia previa).

### CRUD de Mantenimientos
- Registro con equipo, fecha, tipo, técnico y descripción.
- Filtro por texto y por tipo.
- Historial por equipo y ficha detallada del servicio.
- Al eliminar el último mantenimiento, el equipo vuelve a **Operativo**.

### CRUD de Técnicos
- Listado con especialidad, servicios asignados y último servicio.
- Validación de nombre único.
- No permite eliminar técnicos con mantenimientos asignados (integridad referencial).

### Reglas de negocio implementadas

| Regla | Implementación |
|---|---|
| Un equipo no puede tener dos mantenimientos en la misma fecha | Validación de cliente (fetch al endpoint), validación de servidor y **índice único** `(EquipoId, Fecha)` en SQLite |
| El equipo pasa a «En Mantenimiento» al registrar un servicio | Se actualiza la entidad `Equipo` en la misma transacción del `SaveChanges` |
| Al eliminar un mantenimiento, el equipo se reactiva | Si no quedan mantenimientos, el estado vuelve a `Operativo` (salvo `Fuera de Servicio`) |
| Fechas de adquisición válidas | `IValidatableObject`: no futuras, no anteriores a 1980 |
| Nombre de técnico único | Comprobación en servidor + índice único |
| Técnico con historial no se elimina | `DeleteBehavior.Restrict` + validación amigable |

### Validaciones estrictas
- `[Required]`, `[StringLength]`, `[Range]`, `[Url]`, `[DataType]` e `IValidatableObject`.
- Mensajes en español y validación del lado del cliente con jQuery Unobtrusive.
- Resumen de errores y errores por campo con estilo propio.
- Manejo de errores global con página personalizada (`/Error`) y códigos 404/403/400/500.

---

## 6. Diseño UI/UX

- Tema oscuro premium inspirado en cafeterías de especialidad.
- Paleta: fondo `#120d09`, superficie `#1b140f`, acento café `#8b5e34` y dorado `#d4a017`.
- Tipografías **Poppins** (títulos) e **Inter** (texto).
- Iconografía **Font Awesome 6**.
- Fotografías reales de **Unsplash** para el hero y las fichas de equipos.
- Sidebar fijo en escritorio y menú **offcanvas** en móvil.
- Grid responsive (mobile-first), tablas con scroll horizontal, tarjetas adaptables.
- Animaciones suaves, contadores animados y respeto por `prefers-reduced-motion`.

---

## 7. Modelo de datos

```
Tecnico (1) ───< Mantenimiento >─── (1) Equipo
```

| Entidad | Campos |
|---|---|
| **Equipo** | Id, Nombre, Marca, Estado, FechaAdquisicion, ImagenUrl |
| **Mantenimiento** | Id, EquipoId, Fecha, Tipo, Descripcion, TecnicoId |
| **Tecnico** | Id, Nombre, Especialidad |

- `EstadoEquipo`: Operativo, En Mantenimiento, Fuera de Servicio (se guarda como texto legible en SQLite).
- `TipoMantenimiento`: Preventivo, Correctivo, Inspección, Calibración.
- `Mantenimiento.TecnicoId` es la clave foránea al técnico responsable (relación 1:N).

---

## 8. Datos de demostración

Al primer arranque se cargan:

- 6 técnicos especializados.
- 8 equipos con imágenes reales.
- 11 mantenimientos (pasados y programados) para que el dashboard y las reglas se puedan probar de inmediato.

Para empezar de cero: elimina `cafecore.db` y ejecuta `dotnet run` nuevamente.
