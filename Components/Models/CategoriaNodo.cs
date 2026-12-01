namespace TiendaTech.Components.Models;

public record CategoriaNodo(long Id, string Nombre, string Slug, List<CategoriaNodo>? Hijas);
