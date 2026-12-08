using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace TiendaTech.Components.Security;

/// <summary>
/// Estado de autenticacion de Blazor a partir del JWT de JHipster.
/// Es la fuente unica de "quien esta conectado": la usan RouteGuard, AuthorizeView, NavMenu y ApiClient.
/// La sesion se guarda cifrada en el navegador para mantenerse al recargar la pagina (F5)
/// y vence tras Settings.SessionTimeoutSeconds sin actividad.
/// </summary>
public class JwtAuthenticationStateProvider(ProtectedLocalStorage storage, NavigationManager navigation) : AuthenticationStateProvider
{
    private const string Clave = "tiendatech.sesion";
    private static readonly ClaimsPrincipal Anonimo = new(new ClaimsIdentity());

    private ClaimsPrincipal _currentUser = Anonimo;
    private DateTimeOffset? _sessionExpiresAt;
    private bool _cargada;

    /// <summary>Token JWT para llamar a la API (null sin sesion).</summary>
    public string? Token { get; private set; }

    /// <summary>Unidades activas en el carrito (para el contador del menu).</summary>
    public int ItemsCarrito { get; private set; }

    /// <summary>Se dispara cuando cambia el contador del carrito.</summary>
    public event Action? CarritoCambio;

    public bool Autenticado => _currentUser.Identity?.IsAuthenticated == true;

    public string? Nombre => _currentUser.FindFirst(ClaimTypes.GivenName)?.Value ?? _currentUser.Identity?.Name;

    /// <summary>Cliente que compra (ROLE_USER).</summary>
    public bool EsCliente => _currentUser.IsInRole(Roles.Cliente);

    /// <summary>Personal de la tienda (OPERADOR, SUPERVISOR o ADMIN): gestiona pedidos y no compra.</summary>
    public bool EsPersonal => Roles.Personal.Split(',').Any(_currentUser.IsInRole);

    /// <summary>SUPERVISOR o ADMIN: anula, rechaza y ve reportes.</summary>
    public bool EsSupervisor => Roles.Supervision.Split(',').Any(_currentUser.IsInRole);

    /// <summary>Momento en que el backend emitio el token actual (claim iat).</summary>
    public DateTimeOffset? TokenEmitido { get; private set; }

    /// <summary>Evita refrescos simultaneos del token cuando varias llamadas a la API coinciden.</summary>
    public SemaphoreSlim RefrescoLock { get; } = new(1, 1);

    public bool IsSessionExpired =>
        Autenticado && _sessionExpiresAt.HasValue && DateTimeOffset.UtcNow >= _sessionExpiresAt.Value;

    /// <summary>Tiempo restante de la sesion; null cuando no hay sesion activa.</summary>
    public TimeSpan? RemainingSessionTime
    {
        get
        {
            if (!Autenticado || !_sessionExpiresAt.HasValue) return null;
            var restante = _sessionExpiresAt.Value - DateTimeOffset.UtcNow;
            return restante > TimeSpan.Zero ? restante : TimeSpan.Zero;
        }
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (!_cargada) await CargarAsync();
        return new AuthenticationState(_currentUser);
    }

    /// <summary>Inicia la sesion con el token devuelto por /api/authenticate.</summary>
    public async Task MarkUserAsAuthenticatedAsync(string token, string login, string nombre)
    {
        Establecer(token, login, nombre, DateTimeOffset.UtcNow.AddSeconds(Math.Max(1, Settings.SessionTimeoutSeconds)));
        await GuardarAsync();
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    /// <summary>Renueva el plazo de la sesion (se llama tras cada operacion exitosa con la API).</summary>
    public async Task RenovarSesionAsync()
    {
        if (!Autenticado) return;
        _sessionExpiresAt = DateTimeOffset.UtcNow.AddSeconds(Math.Max(1, Settings.SessionTimeoutSeconds));
        await GuardarAsync();
    }

    /// <summary>Reemplaza el token por uno refrescado (mismo usuario y vencimiento de sesion).</summary>
    public async Task ActualizarTokenAsync(string token)
    {
        if (!Autenticado) return;
        Establecer(token, _currentUser.Identity!.Name!, Nombre ?? "", _sessionExpiresAt ?? DateTimeOffset.UtcNow);
        await GuardarAsync();
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    /// <summary>Cierre de sesion voluntario.</summary>
    public async Task MarkUserAsLoggedOutAsync()
    {
        await LimpiarAsync();
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    /// <summary>Sesion vencida (tiempo agotado o token rechazado por la API): vuelve al login con aviso.</summary>
    public async Task ExpireSessionAsync()
    {
        if (!Autenticado) return;
        await LimpiarAsync();
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        navigation.NavigateTo("/login?expired=true");
    }

    public void ActualizarCarrito(int items)
    {
        ItemsCarrito = items;
        CarritoCambio?.Invoke();
    }

    /* ------------------------------ privados ------------------------------ */

    private void Establecer(string token, string login, string nombre, DateTimeOffset expira)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, login),
            new(ClaimTypes.GivenName, nombre)
        };
        var payload = LeerPayload(token);
        claims.AddRange(RolesDelToken(payload).Select(r => new Claim(ClaimTypes.Role, r)));
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(claims, authenticationType: "JWT"));
        Token = token;
        TokenEmitido = payload?.TryGetProperty("iat", out var iat) == true && iat.TryGetInt64(out var segundos)
            ? DateTimeOffset.FromUnixTimeSeconds(segundos)
            : DateTimeOffset.UtcNow;
        _sessionExpiresAt = expira;
    }

    private async Task CargarAsync()
    {
        try
        {
            var r = await storage.GetAsync<DatosSesion>(Clave);
            if (r.Success && r.Value is not null && r.Value.ExpiraEn > DateTimeOffset.UtcNow)
            {
                Establecer(r.Value.Token, r.Value.Login, r.Value.Nombre, r.Value.ExpiraEn);
            }
            else if (r.Success)
            {
                await storage.DeleteAsync(Clave);   // sesion guardada pero vencida
            }
            _cargada = true;
        }
        catch (InvalidOperationException)
        {
            // Aun no hay JavaScript disponible: se reintenta en la siguiente consulta.
        }
        catch
        {
            _cargada = true;   // almacenamiento ilegible: se inicia sin sesion
        }
    }

    private async Task GuardarAsync()
    {
        try
        {
            await storage.SetAsync(Clave, new DatosSesion(Token!, _currentUser.Identity!.Name!, Nombre ?? "", _sessionExpiresAt!.Value));
        }
        catch
        {
            // circuito cerrandose: la sesion sigue en memoria
        }
    }

    private async Task LimpiarAsync()
    {
        _currentUser = Anonimo;
        Token = null;
        TokenEmitido = null;
        _sessionExpiresAt = null;
        ItemsCarrito = 0;
        CarritoCambio?.Invoke();
        try { await storage.DeleteAsync(Clave); } catch { /* circuito cerrandose */ }
    }

    /// <summary>Decodifica el payload del JWT (la firma la valida el backend).</summary>
    private static JsonElement? LeerPayload(string token)
    {
        try
        {
            var payload = token.Split('.')[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
            using var json = JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(payload)));
            return json.RootElement.Clone();
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Roles del claim "auth" de JHipster, separados por espacio (ej. "ROLE_ADMIN ROLE_USER").</summary>
    private static IEnumerable<string> RolesDelToken(JsonElement? payload) =>
        payload?.TryGetProperty("auth", out var auth) == true && auth.ValueKind == JsonValueKind.String
            ? auth.GetString()!.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries)
            : [];

    public record DatosSesion(string Token, string Login, string Nombre, DateTimeOffset ExpiraEn);
}
