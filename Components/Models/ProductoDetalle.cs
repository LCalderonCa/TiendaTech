namespace TiendaTech.Components.Models;

public record ProductoDetalle(
    long Id, string Sku, string Nombre, string Slug, string? Modelo, string Marca, string Categoria, string CategoriaSlug,
    string? Descripcion, string? Especificaciones, decimal PrecioLista, decimal? PrecioOferta, int? GarantiaMeses,
    List<string> Imagenes, int StockOnline, List<StockTienda> Tiendas, double? Rating, List<ResenaItem> Resenas);
