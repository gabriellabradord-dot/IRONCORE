using GymC.Models;
using Microsoft.EntityFrameworkCore;

namespace GymC.Data;

/// <summary>
/// Datos de demostración para que el dashboard y los CRUD se vean completos
/// desde la primera ejecución.
/// </summary>
public static class DbSeeder
{
    private const string ImgCinta = "https://images.unsplash.com/photo-1593079831268-3381b0db4a77?auto=format&fit=crop&w=900&q=80";
    private const string ImgBarra = "https://images.unsplash.com/photo-1517963879433-6ad2b056d712?auto=format&fit=crop&w=900&q=80";
    private const string ImgPress = "https://images.unsplash.com/photo-1581009146145-b5ef050c2e1e?auto=format&fit=crop&w=900&q=80";
    private const string ImgCuerdas = "https://images.unsplash.com/photo-1534258936925-c58bed479fcb?auto=format&fit=crop&w=900&q=80";
    private const string ImgColchoneta = "https://images.unsplash.com/photo-1571019613454-1cb2f99b2d8b?auto=format&fit=crop&w=900&q=80";
    private const string ImgRack = "https://images.unsplash.com/photo-1526506118085-60ce8714f8c5?auto=format&fit=crop&w=900&q=80";
    private const string ImgMultigimnasio = "https://images.unsplash.com/photo-1540497077202-7c8a3999166f?auto=format&fit=crop&w=900&q=80";
    private const string ImgMancuernas = "https://images.unsplash.com/photo-1583454110551-21f2fa2afe61?auto=format&fit=crop&w=900&q=80";

    public static async Task SeedAsync(GymDbContext db)
    {
        if (await db.Equipos.AnyAsync())
        {
            return;
        }

        var tecnicos = new List<Tecnico>
        {
            new() { Nombre = "Roberto Vargas", Especialidad = "Cardio y cintas de correr" },
            new() { Nombre = "Laura Jiménez", Especialidad = "Fuerza y musculación" },
            new() { Nombre = "Andrés Torres", Especialidad = "Electrónica y software" },
            new() { Nombre = "Valentina Ríos", Especialidad = "Hidráulica y neumática" },
            new() { Nombre = "Diego Salazar", Especialidad = "Estructuras y soldadura" },
            new() { Nombre = "Mariana Cárdenas", Especialidad = "Calibración y metrología" }
        };

        var equipos = new List<Equipo>
        {
            new()
            {
                Nombre = "Cinta de Correr T-900", Marca = "Life Fitness",
                Estado = EstadoEquipo.EnMantenimiento,
                FechaAdquisicion = new DateTime(2022, 3, 14), ImagenUrl = ImgCinta
            },
            new()
            {
                Nombre = "Barra Olímpica Pro 20 kg", Marca = "Eleiko",
                Estado = EstadoEquipo.Operativo,
                FechaAdquisicion = new DateTime(2021, 8, 2), ImagenUrl = ImgBarra
            },
            new()
            {
                Nombre = "Press de Banca Olímpico", Marca = "Hammer Strength",
                Estado = EstadoEquipo.Operativo,
                FechaAdquisicion = new DateTime(2023, 1, 20), ImagenUrl = ImgPress
            },
            new()
            {
                Nombre = "Cuerdas de Batalla Funcional", Marca = "TRX",
                Estado = EstadoEquipo.Operativo,
                FechaAdquisicion = new DateTime(2020, 11, 5), ImagenUrl = ImgCuerdas
            },
            new()
            {
                Nombre = "Colchoneta Funcional Core", Marca = "Reebok",
                Estado = EstadoEquipo.EnMantenimiento,
                FechaAdquisicion = new DateTime(2022, 6, 18), ImagenUrl = ImgColchoneta
            },
            new()
            {
                Nombre = "Rack de Dominadas Pro", Marca = "Rogue Fitness",
                Estado = EstadoEquipo.FueraDeServicio,
                FechaAdquisicion = new DateTime(2023, 9, 12), ImagenUrl = ImgRack
            },
            new()
            {
                Nombre = "Multigimnasio Functional", Marca = "Technogym",
                Estado = EstadoEquipo.EnMantenimiento,
                FechaAdquisicion = new DateTime(2019, 4, 30), ImagenUrl = ImgMultigimnasio
            },
            new()
            {
                Nombre = "Set de Mancuernas Hexagonales", Marca = "Bowflex",
                Estado = EstadoEquipo.Operativo,
                FechaAdquisicion = new DateTime(2024, 2, 8), ImagenUrl = ImgMancuernas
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
                Descripcion = "Lubricación de banda, ajuste de tensión y limpieza interna del motor."
            },
            new()
            {
                EquipoId = equipos[0].Id, TecnicoId = tecnicos[5].Id,
                Fecha = hoy.AddDays(5), Tipo = TipoMantenimiento.Calibracion,
                Descripcion = "Calibración de velocidad e inclinación y verificación del sensor de pulso."
            },
            new()
            {
                EquipoId = equipos[6].Id, TecnicoId = tecnicos[2].Id,
                Fecha = hoy.AddDays(-2), Tipo = TipoMantenimiento.Correctivo,
                Descripcion = "Diagnóstico de poleas y cables; equipo a la espera de repuesto importado."
            },
            new()
            {
                EquipoId = equipos[6].Id, TecnicoId = tecnicos[0].Id,
                Fecha = hoy.AddDays(9), Tipo = TipoMantenimiento.Preventivo,
                Descripcion = "Revisión del sistema de poleas y ajuste de los cables de tracción."
            },
            new()
            {
                EquipoId = equipos[2].Id, TecnicoId = tecnicos[4].Id,
                Fecha = hoy.AddDays(-30), Tipo = TipoMantenimiento.Inspeccion,
                Descripcion = "Verificación de soldaduras, anclaje al piso y estado de los ganchos olímpicos."
            },
            new()
            {
                EquipoId = equipos[3].Id, TecnicoId = tecnicos[5].Id,
                Fecha = hoy.AddDays(-60), Tipo = TipoMantenimiento.Preventivo,
                Descripcion = "Inspección de anclajes, costuras y desgaste de las cuerdas de batalla."
            },
            new()
            {
                EquipoId = equipos[4].Id, TecnicoId = tecnicos[1].Id,
                Fecha = hoy.AddDays(-1), Tipo = TipoMantenimiento.Correctivo,
                Descripcion = "Reparación de costura y cambio de la funda de la colchoneta funcional."
            },
            new()
            {
                EquipoId = equipos[5].Id, TecnicoId = tecnicos[4].Id,
                Fecha = hoy.AddDays(-20), Tipo = TipoMantenimiento.Inspeccion,
                Descripcion = "Inspección estructural del rack, ajuste de pernos y revisión de barras de seguridad."
            },
            new()
            {
                EquipoId = equipos[5].Id, TecnicoId = tecnicos[4].Id,
                Fecha = hoy.AddDays(-8), Tipo = TipoMantenimiento.Correctivo,
                Descripcion = "Diagnóstico estructural; equipo fuera de servicio a la espera de repuesto."
            },
            new()
            {
                EquipoId = equipos[7].Id, TecnicoId = tecnicos[5].Id,
                Fecha = hoy.AddDays(-45), Tipo = TipoMantenimiento.Inspeccion,
                Descripcion = "Pesaje y verificación de tolerancia de cada mancuerna del set."
            },
            new()
            {
                EquipoId = equipos[1].Id, TecnicoId = tecnicos[4].Id,
                Fecha = hoy.AddDays(-70), Tipo = TipoMantenimiento.Inspeccion,
                Descripcion = "Inspección del estriado, roscas y bocinas de la barra olímpica."
            }
        };

        db.Mantenimientos.AddRange(mantenimientos);
        await db.SaveChangesAsync();
    }
}
