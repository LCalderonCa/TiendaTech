namespace TiendaTech.Components.Models;

public record EnvioItem(string? Courier, string? Tracking, string Estado, string Direccion, DateOnly? FechaEstimada);
