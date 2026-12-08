namespace TiendaTech;

/// <summary>
/// Configuracion centralizada del front.
/// </summary>
public static class Settings
{
    /// <summary>
    /// Duracion de la sesion sin actividad, en segundos (1800 = 30 minutos, igual que el plazo de pago).
    /// Cada llamada exitosa a la API renueva el plazo.
    /// </summary>
    public const int SessionTimeoutSeconds = 1800;

    /// <summary>
    /// Antiguedad (minutos) a partir de la cual el token JWT se refresca en la siguiente llamada a la API.
    /// El backend entrega un token nuevo y revoca el anterior.
    /// </summary>
    public const int RefrescarTokenMinutos = 10;
}
