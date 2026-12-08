namespace TiendaTech.Components.Models;

public record LineaPedido(
    string Sku, string Nombre, string Slug, string? Imagen, int Cantidad, string TipoPrecio,
    decimal PrecioUnitario, decimal Descuento, decimal Subtotal, long ProductoId, bool Calificado);
