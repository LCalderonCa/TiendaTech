namespace TiendaTech.Components.Models;

public record Cuenta(string Login, string? FirstName, string? LastName, string? Email, List<string>? Authorities);
