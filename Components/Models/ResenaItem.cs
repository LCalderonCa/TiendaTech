namespace TiendaTech.Components.Models;

public record ResenaItem(string Cliente, int Calificacion, string? Comentario, DateTimeOffset Fecha, bool CompraVerificada);
