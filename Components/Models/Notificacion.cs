namespace TiendaTech.Components.Models;

/// <summary>Notificacion emergente (toast) que muestra el componente Toasts.</summary>
public sealed record Notificacion(Guid Id, string Mensaje, string Tipo, string? Enlace, string? TextoEnlace);
