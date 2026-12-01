namespace TiendaTech.Components.Models;

public record ResumenCheckout(
    List<LineaResumen> Lineas, decimal Subtotal, decimal Descuento, string? Cupon, string? MensajeCupon,
    decimal CostoEnvio, decimal Igv, decimal Total);
