namespace TiendaTech.Components.Security;

/// <summary>
/// Roles del backend (JHipster) y grupos usados en el front.
/// Los grupos van separados por coma, como los espera AuthorizeView Roles="..." y [RequiereSesion(Roles = ...)].
/// </summary>
public static class Roles
{
    public const string Admin = "ROLE_ADMIN";
    public const string Supervisor = "ROLE_SUPERVISOR";
    public const string Operador = "ROLE_OPERADOR";
    public const string Cliente = "ROLE_USER";

    /// <summary>Personal que gestiona pedidos.</summary>
    public const string Personal = Operador + "," + Supervisor + "," + Admin;

    /// <summary>Personal que puede anular, rechazar y ver reportes.</summary>
    public const string Supervision = Supervisor + "," + Admin;
}
