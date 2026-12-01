namespace TiendaTech.Components.Models;

public record ProductoCard(
    long Id, string Sku, string Nombre, string Slug, string Marca, string Categoria,
    decimal PrecioLista, decimal? PrecioOferta, string? Imagen, double? Rating, long Resenas);
