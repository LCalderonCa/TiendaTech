namespace TiendaTech.Components.Models;

/// <summary>Pedido en la bandeja del personal.</summary>
public record PedidoGestion(
    long Id, string NroPedido, string Estado, string TipoEntrega, string Cliente, DateTimeOffset FechaPedido,
    decimal Total, long Items, string? Tienda, string? AtendidoPor);
