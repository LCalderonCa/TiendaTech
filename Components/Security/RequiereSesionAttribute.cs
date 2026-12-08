namespace TiendaTech.Components.Security;

/// <summary>
/// Marca una pagina que exige sesion iniciada. Lo evalua RouteGuard.
/// Roles (opcional): la pagina solo se muestra si el usuario tiene alguno de ellos, ej. [RequiereSesion(Roles = Roles.Personal)].
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class RequiereSesionAttribute : Attribute
{
    public string? Roles { get; set; }
}
