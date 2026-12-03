using CafeC.Models;
using CafeC.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Session;
using Xunit;

namespace CafeC.Tests;

public class CarritoServiceTests
{
    private sealed class FakeSession : ISession
    {
        private readonly Dictionary<string, byte[]> _store = new();
        public string Id => "test-session";
        public bool IsAvailable => true;
        public IEnumerable<string> Keys => _store.Keys;
        public void Clear() => _store.Clear();
        public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public void Remove(string key) => _store.Remove(key);
        public void Set(string key, byte[] value) => _store[key] = value;
        public bool TryGetValue(string key, out byte[] value) => _store.TryGetValue(key, out value!);
    }

    private static CarritoService CrearServicio()
    {
        var context = new DefaultHttpContext();
        context.Features.Set<ISessionFeature>(new SessionFeature { Session = new FakeSession() });
        var accessor = new HttpContextAccessor { HttpContext = context };
        return new CarritoService(accessor);
    }

    [Fact]
    public void AgregarYCalcularTotalCop_RespetaStockYAcumula()
    {
        var servicio = CrearServicio();
        var espresso = new Producto
        {
            Id = 1,
            Nombre = "Espresso Doble",
            PrecioCop = 6500m,
            Stock = 3,
            Disponible = true,
            Categoria = new Categoria { Nombre = "Cafés de Origen" }
        };

        var (ok1, _) = servicio.Agregar(espresso, 2);
        var (ok2, _) = servicio.Agregar(espresso, 5); // Se debe limitar al stock de 3

        Assert.True(ok1);
        Assert.True(ok2);
        Assert.Equal(3, servicio.ContarUnidades());
        Assert.Equal(19500m, servicio.CalcularTotalCop());
    }

    [Fact]
    public void ActualizarEliminarYVaciar_ModificanElCarritoCorrectamente()
    {
        var servicio = CrearServicio();
        var pandebono = new Producto
        {
            Id = 2,
            Nombre = "Pandebono Valluno",
            PrecioCop = 4800m,
            Stock = 20,
            Disponible = true
        };

        servicio.Agregar(pandebono, 2);
        servicio.ActualizarCantidad(2, 4);
        Assert.Equal(19200m, servicio.CalcularTotalCop());

        servicio.Eliminar(2);
        Assert.Empty(servicio.ObtenerItems());

        servicio.Agregar(pandebono, 1);
        servicio.Vaciar();
        Assert.Equal(0, servicio.ContarUnidades());
    }
}
