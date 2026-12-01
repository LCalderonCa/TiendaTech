namespace TiendaTech.Components.Models;

public record CarritoLinea(
    long Id, long ProductoId, string Sku, string Nombre, string Slug, string? Imagen,
    decimal PrecioLista, decimal? PrecioOferta, decimal Precio, int Cantidad, bool Seleccionado,
    string Estado, int StockDisponible, decimal Subtotal);
