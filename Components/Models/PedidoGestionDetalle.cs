namespace TiendaTech.Components.Models;

/// <summary>Detalle del pedido para el personal; Acciones = AVANZAR, ANULAR, RECHAZAR segun estado y rol.</summary>
public record PedidoGestionDetalle(
    PedidoDetalle Pedido, string Cliente, string? Email, string? Celular, string? AtendidoPor, List<string> Acciones);
