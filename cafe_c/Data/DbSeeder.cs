using CafeC.Models;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Data;

/// <summary>
/// Datos iniciales para el catálogo en COP, categorías y el taller de equipos.
/// </summary>
public static class DbSeeder
{
    private const string ImgEspresso = "https://images.unsplash.com/photo-1517701604599-bb29b565090c?auto=format&fit=crop&w=900&q=80";
    private const string ImgGrinder = "https://images.unsplash.com/photo-1514432324607-a09d9b4aefdd?auto=format&fit=crop&w=900&q=80";
    private const string ImgBrewer = "https://images.unsplash.com/photo-1495474472287-4d71bcdd2085?auto=format&fit=crop&w=900&q=80";
    private const string ImgFridge = "https://images.unsplash.com/photo-1461023058943-07fcbe16d735?auto=format&fit=crop&w=900&q=80";
    private const string ImgBlender = "https://images.unsplash.com/photo-1509042239860-f550ce710b93?auto=format&fit=crop&w=900&q=80";
    private const string ImgOven = "https://images.unsplash.com/photo-1554118811-1e0d58224f24?auto=format&fit=crop&w=900&q=80";
    private const string ImgPOS = "https://images.unsplash.com/photo-1442512595331-e89e73853f31?auto=format&fit=crop&w=900&q=80";
    private const string ImgWater = "https://images.unsplash.com/photo-1453614512568-c4024d13c247?auto=format&fit=crop&w=900&q=80";

    private const string ImgCappuccino = "https://images.unsplash.com/photo-1572442388796-11668a67e53d?auto=format&fit=crop&w=900&q=80";
    private const string ImgLatte = "https://images.unsplash.com/photo-1534778101976-62847782c213?auto=format&fit=crop&w=900&q=80";
    private const string ImgV60 = "https://images.unsplash.com/photo-1544787219-7f47ccb76574?auto=format&fit=crop&w=900&q=80";
    private const string ImgColdBrew = "https://images.unsplash.com/photo-1517701550927-30cf4ba1dba5?auto=format&fit=crop&w=900&q=80";
    private const string ImgCroissant = "https://images.unsplash.com/photo-1555507036-ab1f4038808a?auto=format&fit=crop&w=900&q=80";
    private const string ImgPandebono = "https://images.unsplash.com/photo-1509440159596-0249088772ff?auto=format&fit=crop&w=900&q=80";
    private const string ImgCheesecake = "https://images.unsplash.com/photo-1533134242443-d4fd215305ad?auto=format&fit=crop&w=900&q=80";
    private const string ImgGrano = "https://images.unsplash.com/photo-1447933601403-0c6688de566e?auto=format&fit=crop&w=900&q=80";

    public static async Task SeedAsync(CafeDbContext db)
    {
        await SeedEquiposYMantenimientosAsync(db);
        await SeedTiendaAsync(db);
    }

    private static async Task SeedEquiposYMantenimientosAsync(CafeDbContext db)
    {
        if (await db.Equipos.AnyAsync())
        {
            return;
        }

        var tecnicos = new List<Tecnico>
        {
            new() { Nombre = "Roberto Vargas", Especialidad = "Máquinas de espresso y bombas" },
            new() { Nombre = "Laura Jiménez", Especialidad = "Molinos y calibración de molienda" },
            new() { Nombre = "Andrés Torres", Especialidad = "Electrónica y sistemas POS" },
            new() { Nombre = "Valentina Ríos", Especialidad = "Refrigeración y cadenas de frío" },
            new() { Nombre = "Diego Salazar", Especialidad = "Estructuras y equipamiento de cocina" },
            new() { Nombre = "Mariana Cárdenas", Especialidad = "Calibración y control de calidad" }
        };

        var equipos = new List<Equipo>
        {
            new()
            {
                Nombre = "Máquina de Espresso La Marzocco", Marca = "La Marzocco",
                Estado = EstadoEquipo.EnMantenimiento,
                FechaAdquisicion = new DateTime(2022, 3, 14), ImagenUrl = ImgEspresso
            },
            new()
            {
                Nombre = "Molino de Café Mahlkönig EK43", Marca = "Mahlkönig",
                Estado = EstadoEquipo.Operativo,
                FechaAdquisicion = new DateTime(2021, 8, 2), ImagenUrl = ImgGrinder
            },
            new()
            {
                Nombre = "Cafetera de Goteo Batch Brew", Marca = "Fetco",
                Estado = EstadoEquipo.Operativo,
                FechaAdquisicion = new DateTime(2023, 1, 20), ImagenUrl = ImgBrewer
            },
            new()
            {
                Nombre = "Refrigerador de Leches y Bebidas", Marca = "True",
                Estado = EstadoEquipo.Operativo,
                FechaAdquisicion = new DateTime(2020, 11, 5), ImagenUrl = ImgFridge
            },
            new()
            {
                Nombre = "Licuadora Industrial Blendtec", Marca = "Blendtec",
                Estado = EstadoEquipo.EnMantenimiento,
                FechaAdquisicion = new DateTime(2022, 6, 18), ImagenUrl = ImgBlender
            },
            new()
            {
                Nombre = "Horno de Panadería Convección", Marca = "Rational",
                Estado = EstadoEquipo.FueraDeServicio,
                FechaAdquisicion = new DateTime(2023, 9, 12), ImagenUrl = ImgOven
            },
            new()
            {
                Nombre = "Sistema POS y Terminal de Pago", Marca = "Square",
                Estado = EstadoEquipo.EnMantenimiento,
                FechaAdquisicion = new DateTime(2019, 4, 30), ImagenUrl = ImgPOS
            },
            new()
            {
                Nombre = "Filtro de Agua y Purificador", Marca = "BWT",
                Estado = EstadoEquipo.Operativo,
                FechaAdquisicion = new DateTime(2024, 2, 8), ImagenUrl = ImgWater
            }
        };

        db.Tecnicos.AddRange(tecnicos);
        db.Equipos.AddRange(equipos);
        await db.SaveChangesAsync();

        var hoy = DateTime.Today;

        var mantenimientos = new List<Mantenimiento>
        {
            new()
            {
                EquipoId = equipos[0].Id, TecnicoId = tecnicos[0].Id,
                Fecha = hoy.AddDays(-12), Tipo = TipoMantenimiento.Preventivo,
                Descripcion = "Limpieza de grupos, reemplazo de juntas y verificación de presión de caldera."
            },
            new()
            {
                EquipoId = equipos[0].Id, TecnicoId = tecnicos[5].Id,
                Fecha = hoy.AddDays(5), Tipo = TipoMantenimiento.Calibracion,
                Descripcion = "Calibración de temperatura de extracción y presión de bomba."
            },
            new()
            {
                EquipoId = equipos[6].Id, TecnicoId = tecnicos[2].Id,
                Fecha = hoy.AddDays(-2), Tipo = TipoMantenimiento.Correctivo,
                Descripcion = "Diagnóstico de terminal de pago; equipo a la espera de repuesto importado."
            },
            new()
            {
                EquipoId = equipos[6].Id, TecnicoId = tecnicos[2].Id,
                Fecha = hoy.AddDays(9), Tipo = TipoMantenimiento.Preventivo,
                Descripcion = "Actualización de software POS y revisión de conectividad de red."
            },
            new()
            {
                EquipoId = equipos[2].Id, TecnicoId = tecnicos[4].Id,
                Fecha = hoy.AddDays(-30), Tipo = TipoMantenimiento.Inspeccion,
                Descripcion = "Verificación de elementos calefactores, válvulas y estado general de la cafetera."
            },
            new()
            {
                EquipoId = equipos[3].Id, TecnicoId = tecnicos[3].Id,
                Fecha = hoy.AddDays(-60), Tipo = TipoMantenimiento.Preventivo,
                Descripcion = "Limpieza de condensador, revisión de sellos de puerta y control de temperatura."
            },
            new()
            {
                EquipoId = equipos[4].Id, TecnicoId = tecnicos[1].Id,
                Fecha = hoy.AddDays(-1), Tipo = TipoMantenimiento.Correctivo,
                Descripcion = "Reemplazo de cuchillas y ajuste del acople del motor de la licuadora."
            },
            new()
            {
                EquipoId = equipos[5].Id, TecnicoId = tecnicos[4].Id,
                Fecha = hoy.AddDays(-20), Tipo = TipoMantenimiento.Inspeccion,
                Descripcion = "Inspección de resistencias, ventiladores y sistema de control del horno."
            },
            new()
            {
                EquipoId = equipos[5].Id, TecnicoId = tecnicos[4].Id,
                Fecha = hoy.AddDays(-8), Tipo = TipoMantenimiento.Correctivo,
                Descripcion = "Diagnóstico de placa de control; equipo fuera de servicio a la espera de repuesto."
            },
            new()
            {
                EquipoId = equipos[7].Id, TecnicoId = tecnicos[5].Id,
                Fecha = hoy.AddDays(-45), Tipo = TipoMantenimiento.Inspeccion,
                Descripcion = "Medición de dureza del agua y verificación de estado de filtros."
            },
            new()
            {
                EquipoId = equipos[1].Id, TecnicoId = tecnicos[1].Id,
                Fecha = hoy.AddDays(-70), Tipo = TipoMantenimiento.Calibracion,
                Descripcion = "Calibración de muelas y verificación de uniformidad de molienda."
            }
        };

        db.Mantenimientos.AddRange(mantenimientos);
        await db.SaveChangesAsync();
    }

    private static async Task SeedTiendaAsync(CafeDbContext db)
    {
        if (await db.Categorias.AnyAsync())
        {
            return;
        }

        var categorias = new List<Categoria>
        {
            new()
            {
                Nombre = "Cafés de Origen",
                Slug = "cafes-de-origen",
                Descripcion = "Espressos, filtrados y bebidas calientes de microlotes colombianos.",
                Icono = "fa-solid fa-mug-hot",
                Activa = true
            },
            new()
            {
                Nombre = "Bebidas Frías",
                Slug = "bebidas-frias",
                Descripcion = "Cold brew, tónicos de café y frappés artesanales refrescantes.",
                Icono = "fa-solid fa-glass-water",
                Activa = true
            },
            new()
            {
                Nombre = "Panadería Colombiana",
                Slug = "panaderia-colombiana",
                Descripcion = "Horneados diarios con queso campesino, mantequilla y masa madre.",
                Icono = "fa-solid fa-bread-slice",
                Activa = true
            },
            new()
            {
                Nombre = "Repostería y Postres",
                Slug = "reposteria-y-postres",
                Descripcion = "Tortas artesanales y postres de maracuyá, chocolate y café.",
                Icono = "fa-solid fa-cake-candles",
                Activa = true
            },
            new()
            {
                Nombre = "Café en Grano y Métodos",
                Slug = "cafe-en-grano-y-metodos",
                Descripcion = "Bolsas recién tostadas del Huila y Nariño para preparar en casa.",
                Icono = "fa-solid fa-bag-shopping",
                Activa = true
            }
        };

        db.Categorias.AddRange(categorias);
        await db.SaveChangesAsync();

        var productos = new List<Producto>
        {
            new()
            {
                Nombre = "Espresso Doble Origen Huila",
                Descripcion = "Extracción doble de 18 g con notas a caramelo tostado, panela y chocolate negro del sur del Huila.",
                PrecioCop = 6500m,
                Stock = 60,
                Disponible = true,
                Destacado = true,
                ImagenUrl = ImgEspresso,
                CategoriaId = categorias[0].Id
            },
            new()
            {
                Nombre = "Cappuccino Artesanal",
                Descripcion = "Doble shot de espresso balanceado con microespuma sedosa de leche entera y cacao orgánico.",
                PrecioCop = 9500m,
                Stock = 48,
                Disponible = true,
                Destacado = true,
                ImagenUrl = ImgCappuccino,
                CategoriaId = categorias[0].Id
            },
            new()
            {
                Nombre = "Latte Vainilla de Madagascar",
                Descripcion = "Leche texturizada cremosa combinada con espresso de tueste medio y sirope natural de vainilla.",
                PrecioCop = 10800m,
                Stock = 40,
                Disponible = true,
                Destacado = false,
                ImagenUrl = ImgLatte,
                CategoriaId = categorias[0].Id
            },
            new()
            {
                Nombre = "Filtrado V60 Geisha Nariño",
                Descripcion = "Método manual V60 con perfil floral, jazmín, bergamota y acidez cítrica brillante.",
                PrecioCop = 14500m,
                Stock = 24,
                Disponible = true,
                Destacado = false,
                ImagenUrl = ImgV60,
                CategoriaId = categorias[0].Id
            },
            new()
            {
                Nombre = "Cold Brew Naranja & Panela",
                Descripcion = "Infusión lenta de 18 horas servida sobre hielo cristalino con reducción artesanal de panela y naranja.",
                PrecioCop = 12000m,
                Stock = 35,
                Disponible = true,
                Destacado = true,
                ImagenUrl = ImgColdBrew,
                CategoriaId = categorias[1].Id
            },
            new()
            {
                Nombre = "Frappé Mocha Oscuro",
                Descripcion = "Bebida granizada con espresso doble, chocolate colombiano al 70% y crema batida ligera.",
                PrecioCop = 13500m,
                Stock = 30,
                Disponible = true,
                Destacado = false,
                ImagenUrl = ImgFridge,
                CategoriaId = categorias[1].Id
            },
            new()
            {
                Nombre = "Pandebono Valluno Recién Horneado",
                Descripcion = "Clásico pandebono colombiano crujiente por fuera y suave por dentro con queso costeño y cuajada.",
                PrecioCop = 4800m,
                Stock = 75,
                Disponible = true,
                Destacado = true,
                ImagenUrl = ImgPandebono,
                CategoriaId = categorias[2].Id
            },
            new()
            {
                Nombre = "Croissant de Almendras Tostadas",
                Descripcion = "Hojaldre francés de fermentación lenta relleno con frangipane artesanal y láminas de almendra.",
                PrecioCop = 8900m,
                Stock = 32,
                Disponible = true,
                Destacado = false,
                ImagenUrl = ImgCroissant,
                CategoriaId = categorias[2].Id
            },
            new()
            {
                Nombre = "Cheesecake de Maracuyá",
                Descripcion = "Base crocante de galleta con crema horneada suave y coulis fresco de maracuyá colombiano.",
                PrecioCop = 13200m,
                Stock = 20,
                Disponible = true,
                Destacado = false,
                ImagenUrl = ImgCheesecake,
                CategoriaId = categorias[3].Id
            },
            new()
            {
                Nombre = "Café Especial Huila 340 g",
                Descripcion = "Bolsa de café en grano entero lavado, tueste medio con notas a miel, almendra y frutos rojos.",
                PrecioCop = 38000m,
                Stock = 28,
                Disponible = true,
                Destacado = false,
                ImagenUrl = ImgGrano,
                CategoriaId = categorias[4].Id
            }
        };

        db.Productos.AddRange(productos);
        await db.SaveChangesAsync();
    }
}
