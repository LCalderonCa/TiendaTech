using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using TiendaTech.Components.Security;
using TiendaTech.Components.Models;

namespace TiendaTech.Components.Services;

/// <summary>Cliente de la API del backend (JHipster). Una funcion por endpoint.</summary>
public class ApiClient(HttpClient http, JwtAuthenticationStateProvider autenticacion)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    /* ------------------------------ registro ------------------------------ */

    public Task<Perfil> RegistrarAsync(RegistroForm f) =>
        Enviar<Perfil>(HttpMethod.Post, "api/tienda/publico/registro", new
        {
            email = f.Email.Trim(),
            password = f.Password,
            nombres = f.Nombres.Trim(),
            apellidos = f.Apellidos.Trim(),
            tipoDocumento = f.TipoDocumento,
            numeroDocumento = f.NumeroDocumento.Trim(),
            celular = f.Celular.Trim(),
            aceptaPublicidad = f.AceptaPublicidad
        }, auth: false);

    /* ------------------------------ catalogo (publico) ------------------------------ */

    public Task<List<CategoriaNodo>> CategoriasAsync() => Get<List<CategoriaNodo>>("api/tienda/publico/categorias", false);

    public Task<List<MarcaItem>> MarcasAsync() => Get<List<MarcaItem>>("api/tienda/publico/marcas", false);

    public Task<Pagina<ProductoCard>> ProductosAsync(string? categoria, long? marca, string? q, bool ofertas, string? orden, int page, int size = 12)
    {
        var qs = new List<string> { $"page={page}", $"size={size}", $"ofertas={ofertas.ToString().ToLowerInvariant()}" };
        if (!string.IsNullOrWhiteSpace(categoria)) qs.Add("categoria=" + Uri.EscapeDataString(categoria));
        if (marca is not null) qs.Add("marca=" + marca);
        if (!string.IsNullOrWhiteSpace(q)) qs.Add("q=" + Uri.EscapeDataString(q));
        if (!string.IsNullOrWhiteSpace(orden)) qs.Add("orden=" + Uri.EscapeDataString(orden));
        return Get<Pagina<ProductoCard>>("api/tienda/publico/productos?" + string.Join("&", qs), false);
    }

    public Task<ProductoDetalle> ProductoAsync(string slug) => Get<ProductoDetalle>("api/tienda/publico/productos/" + Uri.EscapeDataString(slug), false);

    public Task<List<TiendaItem>> TiendasAsync() => Get<List<TiendaItem>>("api/tienda/publico/tiendas", false);

    public Task<List<UbigeoItem>> UbigeosAsync() => Get<List<UbigeoItem>>("api/tienda/publico/ubigeos", false);

    /* ------------------------------ cuenta ------------------------------ */

    public Task<Perfil> PerfilAsync() => Get<Perfil>("api/tienda/perfil");

    public Task<List<DireccionItem>> DireccionesAsync() => Get<List<DireccionItem>>("api/tienda/direcciones");

    public Task<DireccionItem> AgregarDireccionAsync(DireccionForm f) => Enviar<DireccionItem>(HttpMethod.Post, "api/tienda/direcciones", f);

    public Task<List<FacturacionItem>> FacturacionAsync() => Get<List<FacturacionItem>>("api/tienda/facturacion");

    public Task<FacturacionItem> AgregarFacturacionAsync(FacturacionForm f) => Enviar<FacturacionItem>(HttpMethod.Post, "api/tienda/facturacion", f);

    public Task<DireccionItem> EditarDireccionAsync(long id, DireccionForm f) => Enviar<DireccionItem>(HttpMethod.Put, $"api/tienda/direcciones/{id}", f);

    public Task EliminarDireccionAsync(long id) => Enviar<Vacio>(HttpMethod.Delete, $"api/tienda/direcciones/{id}", null);

    public Task<FacturacionItem> EditarFacturacionAsync(long id, FacturacionForm f) => Enviar<FacturacionItem>(HttpMethod.Put, $"api/tienda/facturacion/{id}", f);

    public Task EliminarFacturacionAsync(long id) => Enviar<Vacio>(HttpMethod.Delete, $"api/tienda/facturacion/{id}", null);

    /// <summary>Cambio de contrasena de JHipster (cualquier usuario con sesion).</summary>
    public Task CambiarClaveAsync(CambioClaveForm f) =>
        Enviar<Vacio>(HttpMethod.Post, "api/account/change-password", new { currentPassword = f.Actual, newPassword = f.Nueva });

    /* ------------------------------ carrito ------------------------------ */

    public Task<CarritoDto> CarritoAsync() => Get<CarritoDto>("api/tienda/carrito");

    public Task<CarritoDto> AgregarAlCarritoAsync(long productoId, int cantidad) =>
        ConCarrito(Enviar<CarritoDto>(HttpMethod.Post, "api/tienda/carrito/items", new { productoId, cantidad }));

    public Task<CarritoDto> ActualizarItemAsync(long id, int? cantidad = null, bool? seleccionado = null, string? estado = null) =>
        ConCarrito(Enviar<CarritoDto>(HttpMethod.Put, $"api/tienda/carrito/items/{id}", new { cantidad, seleccionado, estado }));

    public Task<CarritoDto> EliminarItemAsync(long id) => ConCarrito(Enviar<CarritoDto>(HttpMethod.Delete, $"api/tienda/carrito/items/{id}", null));

    private async Task<CarritoDto> ConCarrito(Task<CarritoDto> t)
    {
        var c = await t;
        autenticacion.ActualizarCarrito(c.CantidadActiva);
        return c;
    }

    /* ------------------------------ checkout y pedidos ------------------------------ */

    public Task<ResumenCheckout> ResumenAsync(CheckoutForm f) => Enviar<ResumenCheckout>(HttpMethod.Post, "api/tienda/checkout/resumen", f);

    public async Task<PedidoDetalle> ConfirmarPedidoAsync(CheckoutForm f)
    {
        var p = await Enviar<PedidoDetalle>(HttpMethod.Post, "api/tienda/checkout", f);
        var c = await CarritoAsync();
        autenticacion.ActualizarCarrito(c.CantidadActiva);
        return p;
    }

    public Task<PedidoDetalle> PagarAsync(long pedidoId, PagoRequest r) => Enviar<PedidoDetalle>(HttpMethod.Post, $"api/tienda/pedidos/{pedidoId}/pago", r);

    public Task<List<PedidoResumen>> PedidosAsync() => Get<List<PedidoResumen>>("api/tienda/pedidos");

    public Task<PedidoDetalle> PedidoAsync(long id) => Get<PedidoDetalle>($"api/tienda/pedidos/{id}");

    public async Task<PedidoDetalle> CancelarPedidoAsync(long id)
    {
        var p = await Enviar<PedidoDetalle>(HttpMethod.Post, $"api/tienda/pedidos/{id}/cancelar", null);
        autenticacion.ActualizarCarrito((await CarritoAsync()).CantidadActiva);   // los productos vuelven al carrito
        return p;
    }

    public Task<ResenaItem> CalificarAsync(long productoId, ResenaForm f) =>
        Enviar<ResenaItem>(HttpMethod.Post, "api/tienda/resenas", new { productoId, calificacion = f.Calificacion, comentario = f.Comentario });

    /* ------------------------------ gestion (personal) ------------------------------ */

    public Task<List<PedidoGestion>> GestionPedidosAsync(string? estado, string? q)
    {
        var qs = new List<string>();
        if (!string.IsNullOrWhiteSpace(estado)) qs.Add("estado=" + Uri.EscapeDataString(estado));
        if (!string.IsNullOrWhiteSpace(q)) qs.Add("q=" + Uri.EscapeDataString(q));
        return Get<List<PedidoGestion>>("api/tienda/gestion/pedidos" + (qs.Count > 0 ? "?" + string.Join("&", qs) : ""));
    }

    public Task<PedidoGestionDetalle> GestionPedidoAsync(long id) => Get<PedidoGestionDetalle>($"api/tienda/gestion/pedidos/{id}");

    public Task<PedidoGestionDetalle> AvanzarPedidoAsync(long id, AvanzarRequest r) =>
        Enviar<PedidoGestionDetalle>(HttpMethod.Post, $"api/tienda/gestion/pedidos/{id}/avanzar", r);

    public Task<PedidoGestionDetalle> AnularPedidoAsync(long id, string motivo) =>
        Enviar<PedidoGestionDetalle>(HttpMethod.Post, $"api/tienda/gestion/pedidos/{id}/anular", new MotivoRequest(motivo));

    public Task<PedidoGestionDetalle> RechazarPedidoAsync(long id, string motivo) =>
        Enviar<PedidoGestionDetalle>(HttpMethod.Post, $"api/tienda/gestion/pedidos/{id}/rechazar", new MotivoRequest(motivo));

    public Task<ReporteVentas> ReporteVentasAsync() => Get<ReporteVentas>("api/tienda/gestion/reportes/ventas");

    /* ------------------------------ sesion (refresco y revocacion del token) ------------------------------ */

    /// <summary>Revoca el token en el backend al cerrar sesion. Si falla no importa: el front descarta el token igual.</summary>
    public async Task CerrarSesionAsync()
    {
        if (autenticacion.Token is null) return;
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, "api/tienda/sesion/cerrar");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", autenticacion.Token);
            using var _ = await http.SendAsync(req);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            // backend caido: la sesion se cierra solo en el front
        }
    }

    private bool refrescando;

    /// <summary>
    /// Refresco sencillo: si el token tiene mas de Settings.RefrescarTokenMinutos, se pide uno nuevo
    /// (el backend revoca el anterior). Se hace antes de una llamada autenticada, es decir, solo con actividad.
    /// </summary>
    private async Task RefrescarSiCorrespondeAsync()
    {
        if (refrescando || !TokenAntiguo()) return;
        await autenticacion.RefrescoLock.WaitAsync();
        refrescando = true;
        try
        {
            if (!TokenAntiguo()) return;   // otra llamada ya lo refresco mientras esperabamos
            var r = await Enviar<LoginResponse>(HttpMethod.Post, "api/tienda/sesion/refrescar", null);
            await autenticacion.ActualizarTokenAsync(r.IdToken);
        }
        catch (ApiException)
        {
            // si el refresco falla, la llamada siguiente decide (un 401 cierra la sesion)
        }
        finally
        {
            refrescando = false;
            autenticacion.RefrescoLock.Release();
        }
    }

    private bool TokenAntiguo() =>
        autenticacion.TokenEmitido is { } emitido && DateTimeOffset.UtcNow - emitido >= TimeSpan.FromMinutes(Settings.RefrescarTokenMinutos);

    /* ------------------------------ infraestructura ------------------------------ */

    private Task<T> Get<T>(string url, bool auth = true) => Enviar<T>(HttpMethod.Get, url, null, auth);

    private async Task<T> Enviar<T>(HttpMethod metodo, string url, object? cuerpo, bool auth = true)
    {
        using var req = new HttpRequestMessage(metodo, url);
        if (cuerpo is not null) req.Content = JsonContent.Create(cuerpo, cuerpo.GetType(), options: Json);
        if (auth)
        {
            await RefrescarSiCorrespondeAsync();
            if (autenticacion.Token is null) throw new ApiException("Debes iniciar sesión", 401);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", autenticacion.Token);
        }

        HttpResponseMessage resp;
        try
        {
            resp = await http.SendAsync(req);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            throw new ApiException("No se pudo conectar con el backend (" + http.BaseAddress + "). ¿Está levantado?", 0);
        }

        using (resp)
        {
            if (resp.IsSuccessStatusCode)
            {
                if (auth) await autenticacion.RenovarSesionAsync();   // actividad: renueva los 30 minutos
                if (typeof(T) == typeof(Vacio)) return default!;      // respuestas sin cuerpo (204 / 200 vacio)
                return (await resp.Content.ReadFromJsonAsync<T>(Json))!;
            }
            var mensaje = await LeerError(resp);
            if (resp.StatusCode == HttpStatusCode.Forbidden && mensaje.StartsWith("Error 403"))
            {
                mensaje = "Tu rol no tiene permiso para realizar esta acción.";
            }
            if (resp.StatusCode == HttpStatusCode.Unauthorized)
            {
                if (auth)
                {
                    await autenticacion.ExpireSessionAsync();   // token rechazado: mismo cierre que el tiempo agotado
                    mensaje = "Tu sesión expiró. Vuelve a iniciar sesión.";
                }
            }
            throw new ApiException(mensaje, (int)resp.StatusCode);
        }
    }

    /// <summary>Marcador para llamadas sin cuerpo de respuesta.</summary>
    private sealed record Vacio;

    private static async Task<string> LeerError(HttpResponseMessage resp)
    {
        try
        {
            var doc = await resp.Content.ReadFromJsonAsync<JsonElement>(Json);
            if (doc.ValueKind == JsonValueKind.Object)
            {
                if (doc.TryGetProperty("fieldErrors", out var fe) && fe.ValueKind == JsonValueKind.Array && fe.GetArrayLength() > 0)
                {
                    return "Revisa los datos: " + string.Join(", ", fe.EnumerateArray().Select(e => $"{e.GetProperty("field").GetString()} ({e.GetProperty("message").GetString()})"));
                }
                foreach (var clave in new[] { "mensaje", "detail", "title" })
                {
                    if (doc.TryGetProperty(clave, out var v) && v.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(v.GetString()))
                        return v.GetString()!;
                }
            }
        }
        catch
        {
            // cuerpo vacio o no JSON
        }
        return $"Error {(int)resp.StatusCode} del servidor";
    }
}
