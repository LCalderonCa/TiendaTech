namespace TiendaTech.Components.Models;

public record Perfil(
    long ClienteId, string Codigo, string Nombres, string Apellidos, string Email,
    string? TipoDocumento, string? NumeroDocumento, string? Celular);
