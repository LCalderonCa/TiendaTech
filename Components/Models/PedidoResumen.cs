namespace TiendaTech.Components.Models;

public record PedidoResumen(
    long Id, string NroPedido, string Estado, string TipoEntrega, DateTimeOffset FechaPedido,
    DateTimeOffset FechaExpiracion, decimal Total, long Items);
