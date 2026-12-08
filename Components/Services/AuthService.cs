using System.Net.Http.Json;
using System.Text.Json;
using TiendaTech.Components.Security;
using TiendaTech.Components.Models;

namespace TiendaTech.Components.Services;

/// <summary>
/// Inicio y cierre de sesion contra JHipster (/api/authenticate y /api/account).
/// Al autenticarse actualiza JwtAuthenticationStateProvider, que avisa a toda la aplicacion.
/// </summary>
public class AuthService(HttpClient http, JwtAuthenticationStateProvider auth, ApiClient api)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task LoginAsync(LoginForm form)
    {
        HttpResponseMessage resp;
        try
        {
            resp = await http.PostAsJsonAsync("api/authenticate", form, Json);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            throw new ApiException("No se pudo conectar con el backend (" + http.BaseAddress + "). ¿Está levantado?", 0);
        }
        if (!resp.IsSuccessStatusCode) throw new ApiException("Correo o contraseña incorrectos", (int)resp.StatusCode);

        var token = (await resp.Content.ReadFromJsonAsync<LoginResponse>(Json))?.IdToken;
        if (string.IsNullOrWhiteSpace(token)) throw new ApiException("El servidor no devolvió un token", 500);

        using var req = new HttpRequestMessage(HttpMethod.Get, "api/account");
        req.Headers.Authorization = new("Bearer", token);
        var cuenta = await (await http.SendAsync(req)).Content.ReadFromJsonAsync<Cuenta>(Json)
                     ?? throw new ApiException("No se pudo leer la cuenta", 500);

        await auth.MarkUserAsAuthenticatedAsync(token, cuenta.Login, cuenta.FirstName ?? cuenta.Login);
        if (auth.EsCliente)
        {
            try
            {
                auth.ActualizarCarrito((await api.CarritoAsync()).CantidadActiva);
            }
            catch (ApiException)
            {
                // sin carrito todavia
            }
        }
    }

    /// <summary>Revoca el token en el backend y limpia la sesion del navegador.</summary>
    public async Task LogoutAsync()
    {
        await api.CerrarSesionAsync();
        await auth.MarkUserAsLoggedOutAsync();
    }
}
