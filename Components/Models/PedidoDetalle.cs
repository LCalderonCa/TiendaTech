namespace TiendaTech.Components.Models;

public record PedidoDetalle(
    long Id, string NroPedido, string Estado, string TipoEntrega, string TipoComprobante,
    DateTimeOffset FechaPedido, DateTimeOffset FechaExpiracion,
    decimal Subtotal, decimal Descuento, decimal CostoEnvio, decimal Igv, decimal Total,
    string? Cupon, string? TiendaRecojo, string? Observaciones,
    List<LineaPedido> Lineas, List<EstadoItem> Historial, List<PagoItem> Pagos,
    List<ComprobanteItem> Comprobantes, EnvioItem? Envio);
