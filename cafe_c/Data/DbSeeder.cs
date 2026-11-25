using CafeC.Models;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Data;

/// <summary>
/// Datos de demostración para que el dashboard y los CRUD se vean completos
/// desde la primera ejecución.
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

    public static async Task SeedAsync(CafeDbContext db)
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
}
