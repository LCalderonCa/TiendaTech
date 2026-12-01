namespace TiendaTech.Components.Security;

/// <summary>
/// Marca una pagina que requiere sesion de cliente; la revisa RouteGuard.
/// Se usa en lugar de [Authorize] porque [Authorize] en una pagina tambien activa la autorizacion
/// del servidor en la carga inicial (F5), y este front no usa autenticacion por cookies de ASP.NET Core:
/// la sesion la maneja JwtAuthenticationStateProvider con el JWT de JHipster.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class RequiereSesionAttribute : Attribute { }
