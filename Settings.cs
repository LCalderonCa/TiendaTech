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
}
